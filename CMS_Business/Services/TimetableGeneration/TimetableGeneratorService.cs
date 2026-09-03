using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CMS_Business.Services.TimetableGeneration;
using CMS_DataAccess.Data;
using CMS_Models;
using CMS_Models.TimetableGeneration;
using Microsoft.EntityFrameworkCore;
using CMS_DataAccess;

namespace CMS_Business.Services.TimetableGeneration
{
    /// <summary>
    /// Greedy weekly-template timetable generator with constraint checks:
    /// - Room overlap
    /// - Lecturer overlap (including optional second lecturer)
    /// - Intake overlap (string key)
    /// 
    /// This generator assumes ClassTimetable represents a week template (day + time-of-day).
    /// </summary>
    public sealed class TimetableGeneratorService : ITimetableGeneratorService
    {
        private readonly ApplicationDbContext _db;

        public TimetableGeneratorService(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task<TimetableGenerateResult> GenerateAsync(TimetableGenerateRequest request, bool commit)
        {
            if (request == null) throw new ArgumentNullException(nameof(request));
            if (request.SemesterId <= 0) throw new ArgumentException("SemesterId is required", nameof(request));

            var result = new TimetableGenerateResult();

            // Load full room data for smart selection (capacity, NotifyRole, IsActive)
            var allRoomData = await _db.Rooms.Where(r => r.IsActive).ToListAsync();
            var rooms = allRoomData.Select(r => r.Id).ToList();

            // Build room info map for capacity-based and role-based prioritization
            var roomInfoMap = allRoomData.ToDictionary(r => r.Id, r => new RoomInfo
            {
                Id = r.Id,
                MaxCapacity = r.MaxCapacity ?? 0,
                NotifyRole = r.NotifyRole ?? string.Empty,
                IsActive = r.IsActive
            });

// Existing timetable for conflicts (same semester)
            var existing = await _db.ClassTimetables
                .Join(_db.Classes,
                    tt => tt.ClassId,
                    cl => cl.Id,
                    (tt, cl) => new ExistingSlot
                    {
                        Day = tt.Day,
                        Start = tt.TimeStart.TimeOfDay,
                        End = tt.TimeEnd.TimeOfDay,
                        RoomId = tt.RoomId,
                        LecturerId = cl.LecturerId,
                        SecondLecturerId = cl.SecondLecturerId,
                        IntakeIds = ParseIntakeIds(cl.Intake),
                        SemesterId = cl.SemesterId
                    })
                .Where(x => x.SemesterId == request.SemesterId)
                .ToListAsync();

            // Approved room bookings block rooms on that weekday
            var roomBookings = await _db.RoomBookings
                .Where(b => b.Status == "Approved")
                .Select(b => new RoomBookingSlot
                {
                    RoomId = b.RoomId,
                    Day = ToDayLabel(b.DateUse),
                    Start = b.TimeStart.HasValue ? b.TimeStart.Value.TimeOfDay : (TimeSpan?)null,
                    End = b.TimeEnd.HasValue ? b.TimeEnd.Value.TimeOfDay : (TimeSpan?)null,
                    IsWholeDay = b.IsWholeDay
                })
                .ToListAsync();

            var occupied = new OccupancyIndex(existing);

            // Preview-only class id mapping (does not touch DB)
            var previewClassIds = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            var nextPreviewId = -1;

            // Load lecturer blocked times from DB (applied to selected lecturers in the plan)
            var lecturerIds = request.Items.Select(i => i.LecturerId).Where(id => id != Guid.Empty).Distinct().ToList();

            var lecturerBlockedMap = new Dictionary<Guid, List<CMS_Models.TimetableGeneration.TimeBlock>>();
            if (lecturerIds.Count > 0)
            {
                var blockedRows = await _db.StaffBlockedTimes
                    .Where(b => lecturerIds.Contains(b.LeccturerId))
                    .ToListAsync();

                lecturerBlockedMap = blockedRows
                    .GroupBy(b => b.LeccturerId)
                    .ToDictionary(
                        g => g.Key,
                        g => g.Select(x => new CMS_Models.TimetableGeneration.TimeBlock
                        {
                            Day = string.IsNullOrWhiteSpace(x.Day) ? null : x.Day,
                            Start = x.Start,
                            End = x.End
                        }).ToList());
            }

            // Lunch (default) + caller-specified global blocked times.
            var blockedPeriods = new List<(string? Day, TimeSpan Start, TimeSpan End)>();
            blockedPeriods.Add((null, new TimeSpan(12, 30, 0), new TimeSpan(13, 30, 0)));
            if (request.GlobalBlockedTimes != null)
            {
                blockedPeriods.AddRange(request.GlobalBlockedTimes.Select(b => (b.Day, b.Start, b.End)));
            }

            // Track how many sessions already scheduled per class per day (to spread evenly)
            var classDayCounts = new Dictionary<int, Dictionary<string, int>>();

            // Track global day usage across all courses to distribute evenly across the week
            var globalDayCounts = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            foreach (var day in request.Days)
                globalDayCounts[day] = 0;

            var instances = request.Items
                .SelectMany(i => Enumerable.Range(1, Math.Max(0, i.SessionsPerWeek))
                    .Select(idx => new SessionInstance(i, idx)))
                .ToList();

            instances = instances
                .OrderByDescending(x => x.FixedRoomId.HasValue ? 1000 : 0)
                .ThenBy(x => x.AllowedRoomsCount) // smaller -> more constrained
                .ThenByDescending(x => x.DurationMinutes)
                .ToList();

            var candidateByDuration = new Dictionary<int, List<CandidateSlot>>();

            foreach (var inst in instances)
            {
                if (inst.IntakeIds.Count == 0)
                {
                    result.Unscheduled.Add(new UnscheduledItem
                    {
                        CourseId = inst.CourseId,
                        IntakeIds = inst.IntakeIds.ToList(),
                        SessionIndex = inst.SessionIndex,
                        Reason = "No IntakeIds provided"
                    });
                    continue;
                }

                if (inst.DurationMinutes <= 0)
                {
                    result.Unscheduled.Add(new UnscheduledItem
                    {
                        CourseId = inst.CourseId,
                        IntakeIds = inst.IntakeIds.ToList(),
                        SessionIndex = inst.SessionIndex,
                        Reason = "Invalid DurationMinutes"
                    });
                    continue;
                }

                if (!candidateByDuration.TryGetValue(inst.DurationMinutes, out var candidates))
                {
                    candidates = BuildCandidates(request, inst.DurationMinutes, blockedPeriods);
                    candidateByDuration[inst.DurationMinutes] = candidates;
                }

                var allowedRooms = ResolveAllowedRooms(inst, rooms);
                if (allowedRooms.Count == 0)
                {
                    result.Unscheduled.Add(new UnscheduledItem
                    {
                        CourseId = inst.CourseId,
                        IntakeIds = inst.IntakeIds.ToList(),
                        SessionIndex = inst.SessionIndex,
                        Reason = "No rooms available/allowed"
                    });
                    continue;
                }

                int classId;
                if (commit)
                {
                    classId = await GetOrCreateClassIdAsync(request.SemesterId, inst);
                }
                else
                {
                    var key = BuildPreviewClassKey(request.SemesterId, inst);
                    if (!previewClassIds.TryGetValue(key, out classId))
                    {
                        classId = nextPreviewId;
                        nextPreviewId--;
                        previewClassIds[key] = classId;
                    }
                }

                // Filter candidates per course constraints (avoid Friday unless allowed, allowed days only, lecturer prohibited times)
                var filteredCandidates = FilterCandidatesForInstance(inst, candidates);

                // Merge DB-based lecturer blocks into instance prohibited windows
                if (lecturerBlockedMap.TryGetValue(inst.LecturerId, out var dbBlocks) && dbBlocks != null && dbBlocks.Count > 0)
                {
                    inst.AppendLecturerBlocks(dbBlocks);
                }

                // Spread sessions across different days when possible
                // Use both per-class and global day counts to distribute across the week
                if (inst.SpreadEvenlyAcrossDays)
                {
                    filteredCandidates = filteredCandidates
                        .OrderBy(c => GetClassDayCount(classDayCounts, classId, c.Day))
                        .ThenBy(c => globalDayCounts.TryGetValue(c.Day, out var gc) ? gc : 0)
                        .ThenBy(c => c.Start)
                        .ThenBy(c => DayOrder(c.Day))
                        .ToList();
                }

                // Check if all candidates were filtered out before attempting placement
                if (filteredCandidates.Count == 0)
                {
                    var filterParts = new List<string>();
                    if (candidates.Count == 0)
                    {
                        filterParts.Add("no base time slots generated for this duration");
                    }
                    else
                    {
                        filterParts.Add($"{candidates.Count} base slot(s) all excluded by constraints");
                        if (inst.AllowedDays != null && inst.AllowedDays.Count > 0)
                            filterParts.Add($"restricted to days: {string.Join(", ", inst.AllowedDays)}");
                        else if (!inst.AllowFriday)
                            filterParts.Add("Friday excluded");
                        if (inst.LecturerProhibitedTimes != null && inst.LecturerProhibitedTimes.Count > 0)
                            filterParts.Add($"{inst.LecturerProhibitedTimes.Count} lecturer blocked time window(s)");
                    }

                    result.Unscheduled.Add(new UnscheduledItem
                    {
                        CourseId = inst.CourseId,
                        IntakeIds = inst.IntakeIds.ToList(),
                        SessionIndex = inst.SessionIndex,
                        Reason = "No candidate time slots after filtering: " + string.Join("; ", filterParts)
                    });
                    continue;
                }

                var placed = TryPlace(occupied, roomBookings, inst, classId, filteredCandidates, allowedRooms, roomInfoMap, inst.NumStudents, out var placement, out var placementFailureReason);
                if (!placed)
                {
                    result.Unscheduled.Add(new UnscheduledItem
                    {
                        CourseId = inst.CourseId,
                        IntakeIds = inst.IntakeIds.ToList(),
                        SessionIndex = inst.SessionIndex,
                        Reason = placementFailureReason
                    });
                    continue;
                }

                result.Rows.Add(placement);

                occupied.Add(
                    placement.Day,
                    placement.Start,
                    placement.End,
                    placement.RoomId,
                    placement.LecturerId,
                    placement.SecondLecturerId,
                    placement.IntakeIds);

                IncrementClassDayCount(classDayCounts, classId, placement.Day);

                // Increment global day usage
                if (globalDayCounts.ContainsKey(placement.Day))
                    globalDayCounts[placement.Day]++;
                else
                    globalDayCounts[placement.Day] = 1;

                if (commit)
                {
                    var baseDate = DateTime.UtcNow.AddHours(8).Date;
                    var timeStart = baseDate.Add(placement.Start);
                    var timeEnd = baseDate.Add(placement.End);

                    _db.ClassTimetables.Add(new CMS_DataAccess.ClassTimetable
                    {
                        ClassId = placement.ClassId,
                        Day = placement.Day,
                        TimeStart = timeStart,
                        TimeEnd = timeEnd,
                        RoomId = placement.RoomId,
                        ClassType = placement.ClassType ?? string.Empty,
                        CreatedByUserId = Guid.Empty,
                        CreatedDate = DateTime.UtcNow.AddHours(8)
                    });
                }
            }

            if (commit)
            {
                await _db.SaveChangesAsync();
            }

            return result;
        }

        private static string BuildPreviewClassKey(int semesterId, SessionInstance inst)
        {
            // Stable key so multiple sessions per week map to the same preview class id
            return $"sem:{semesterId}|course:{inst.CourseId}|lect:{inst.LecturerId}|lect2:{inst.SecondLecturerId}|intakes:{string.Join(',', inst.IntakeIds)}";
        }

        private static List<int> ResolveAllowedRooms(SessionInstance inst, List<int> allRooms)
        {
            if (inst.FixedRoomId.HasValue) return new List<int> { inst.FixedRoomId.Value };
            if (inst.AllowedRoomIds.Count > 0) return inst.AllowedRoomIds.Distinct().ToList();
            return allRooms;
        }

        private static int GetClassDayCount(Dictionary<int, Dictionary<string, int>> dict, int classId, string day)
        {
            if (!dict.TryGetValue(classId, out var byDay)) return 0;
            return byDay.TryGetValue(day, out var cnt) ? cnt : 0;
        }

        private static void IncrementClassDayCount(Dictionary<int, Dictionary<string, int>> dict, int classId, string day)
        {
            if (!dict.TryGetValue(classId, out var byDay))
            {
                byDay = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
                dict[classId] = byDay;
            }

            if (!byDay.ContainsKey(day)) byDay[day] = 0;
            byDay[day]++;
        }

        private static void IncrementGlobalDayCount(Dictionary<string, int> dict, string day)
        {
            if (!dict.ContainsKey(day)) dict[day] = 0;
            dict[day]++;
        }

        private static List<CandidateSlot> FilterCandidatesForInstance(SessionInstance inst, List<CandidateSlot> candidates)
        {
            IEnumerable<CandidateSlot> q = candidates;

            // AllowedDays takes precedence if provided
            if (inst.AllowedDays != null && inst.AllowedDays.Count > 0)
            {
                var set = new HashSet<string>(inst.AllowedDays, StringComparer.OrdinalIgnoreCase);
                q = q.Where(c => set.Contains(c.Day));
            }
            else
            {
                // Default: avoid Friday unless explicitly allowed
                if (!inst.AllowFriday)
                    q = q.Where(c => !string.Equals(c.Day, "Fri", StringComparison.OrdinalIgnoreCase));
            }

            // Per-plan prohibited windows
            if (inst.LecturerProhibitedTimes != null && inst.LecturerProhibitedTimes.Count > 0)
            {
                q = q.Where(c => !inst.LecturerProhibitedTimes.Any(b =>
                    (string.IsNullOrWhiteSpace(b.Day) || string.Equals(b.Day, c.Day, StringComparison.OrdinalIgnoreCase))
                    && Overlaps(c.Start, c.End, b.Start, b.End)));
            }

            return q.ToList();
        }

        private static List<CandidateSlot> BuildCandidates(
            TimetableGenerateRequest request,
            int durationMinutes,
            List<(string? Day, TimeSpan Start, TimeSpan End)> blocked)
        {
            var list = new List<CandidateSlot>();
            var step = TimeSpan.FromMinutes(Math.Max(1, request.SlotMinutes));
            var duration = TimeSpan.FromMinutes(durationMinutes);

            foreach (var day in request.Days)
            {
                for (var t = request.DayStart; t + duration <= request.DayEnd; t += step)
                {
                    var slotStart = t;
                    var slotEnd = t + duration;

                    // Exclude blocked periods (e.g. lunch) by day
                    if (blocked != null && blocked.Any(b =>
                        (string.IsNullOrWhiteSpace(b.Day) || string.Equals(b.Day, day, StringComparison.OrdinalIgnoreCase))
                        && Overlaps(slotStart, slotEnd, b.Start, b.End)))
                    {
                        continue;
                    }

                    list.Add(new CandidateSlot(day, slotStart, slotEnd));
                }
            }

            // Interleave days so the greedy algorithm distributes across the week
            // instead of filling Monday first, then Tuesday, etc.
            // Group by time slot, then cycle through days for each time slot.
            var timeSlots = list.Select(c => c.Start).Distinct().OrderBy(t => t).ToList();
            var interleaved = new List<CandidateSlot>();
            foreach (var time in timeSlots)
            {
                var slotsAtTime = list
                    .Where(c => c.Start == time)
                    .OrderBy(c => DayOrder(c.Day))
                    .ToList();
                interleaved.AddRange(slotsAtTime);
            }

            return interleaved;
        }

        private static int DayOrder(string day)
        {
            var d = (day ?? string.Empty).Trim().ToLowerInvariant();
            if (d.StartsWith("mon")) return 1;
            if (d.StartsWith("tue")) return 2;
            if (d.StartsWith("wed")) return 3;
            if (d.StartsWith("thu")) return 4;
            if (d.StartsWith("fri")) return 5;
            return 99;
        }

        private static bool TryPlace(
            OccupancyIndex occupied,
            List<RoomBookingSlot> bookings,
            SessionInstance inst,
            int classId,
            List<CandidateSlot> candidates,
            List<int> allowedRooms,
            Dictionary<int, RoomInfo> roomInfoMap,
            int numStudents,
            out GeneratedTimetableRow placement,
            out string failureReason)
        {
            int lecturerConflicts = 0;
            int intakeConflicts = 0;
            int noRoomAvailable = 0;

            // Prioritize rooms:
            // 1. Registry NotifyRole rooms first (managed by Registry)
            // 2. Best-fit capacity: rooms that fit the students but aren't too large
            // 3. Randomize within same priority to distribute
            var prioritizedRooms = allowedRooms
                .Select(id => roomInfoMap.TryGetValue(id, out var info) ? info : new RoomInfo { Id = id, MaxCapacity = 0, NotifyRole = "" })
                .OrderByDescending(r => string.Equals(r.NotifyRole, "Registry", StringComparison.OrdinalIgnoreCase) ? 1 : 0) // Registry rooms first
                .ThenByDescending(r => numStudents > 0 && r.MaxCapacity >= numStudents ? 1 : 0) // rooms that fit students
                .ThenBy(r => numStudents > 0 && r.MaxCapacity >= numStudents ? r.MaxCapacity - numStudents : int.MaxValue) // best-fit (smallest surplus)
                .ThenBy(_ => Guid.NewGuid()) // randomize within same priority
                .Select(r => r.Id)
                .ToList();

            foreach (var c in candidates)
            {
                if (!occupied.IsLecturerFree(inst.LecturerId, inst.SecondLecturerId, c.Day, c.Start, c.End))
                {
                    lecturerConflicts++;
                    continue;
                }

                if (!occupied.AreIntakesFree(inst.IntakeIds, c.Day, c.Start, c.End))
                {
                    intakeConflicts++;
                    continue;
                }

                foreach (var roomId in prioritizedRooms)
                {
                    if (!occupied.IsRoomFree(roomId, c.Day, c.Start, c.End))
                        continue;

                    if (IsRoomBlockedByBooking(bookings, roomId, c.Day, c.Start, c.End))
                        continue;

                    placement = new GeneratedTimetableRow
                    {
                        ClassId = classId,
                        CourseId = inst.CourseId,
                        IntakeIds = inst.IntakeIds.ToList(),
                        Day = c.Day,
                        Start = c.Start,
                        End = c.End,
                        RoomId = roomId,
                        LecturerId = inst.LecturerId,
                        SecondLecturerId = inst.SecondLecturerId,
                        ClassType = inst.ClassType,
                        NumStudents = numStudents
                    };
                    failureReason = string.Empty;
                    return true;
                }

                // Lecturer + intake were free but no room was available for this slot
                noRoomAvailable++;
            }

            // Build descriptive failure reason
            var total = candidates.Count;
            var parts = new List<string>();
            if (lecturerConflicts > 0)
                parts.Add($"lecturer busy in {lecturerConflicts}/{total} slot(s)");
            if (intakeConflicts > 0)
                parts.Add($"intake overlap in {intakeConflicts}/{total} slot(s)");
            if (noRoomAvailable > 0)
                parts.Add($"all {prioritizedRooms.Count} room(s) occupied/booked in {noRoomAvailable}/{total} slot(s)");

            failureReason = parts.Count > 0
                ? $"Tried {total} candidate slot(s): {string.Join("; ", parts)}"
                : $"No feasible slot found in {total} candidate(s)";

            placement = new GeneratedTimetableRow();
            return false;
        }

        private static bool IsRoomBlockedByBooking(List<RoomBookingSlot> bookings, int roomId, string day, TimeSpan start, TimeSpan end)
        {
            foreach (var b in bookings)
            {
                if (b.RoomId != roomId) continue;
                if (!string.Equals(b.Day, day, StringComparison.OrdinalIgnoreCase)) continue;
                if (b.IsWholeDay) return true;

                if (!b.Start.HasValue || !b.End.HasValue) continue;
                if (Overlaps(start, end, b.Start.Value, b.End.Value)) return true;
            }
            return false;
        }

        private async Task<int> GetOrCreateClassIdAsync(int semesterId, SessionInstance inst)
        {
            var intakeStored = BuildIntakeStoredValue(inst.IntakeIds);

            var existing = await _db.Classes
                .Where(c => c.SemesterId == semesterId
                            && c.CourseId == inst.CourseId
                            && c.Intake == intakeStored
                            && c.LecturerId == inst.LecturerId
                            && c.SecondLecturerId == inst.SecondLecturerId)
                .Select(c => c.Id)
                .FirstOrDefaultAsync();

            if (existing != 0) return existing;

            var cls = new CMS_DataAccess.Class
            {
                SemesterId = semesterId,
                CourseId = inst.CourseId,
                LecturerId = inst.LecturerId,
                SecondLecturerId = inst.SecondLecturerId,
                Intake = intakeStored,
                Name = $"Course {inst.CourseId} - {intakeStored}",
                Code = null,
                Description = null,
                IsActive = true
            };
            _db.Classes.Add(cls);
            await _db.SaveChangesAsync();
            return cls.Id;
        }

        private static List<int> ParseIntakeIds(string? stored)
        {
            // Existing UI stores it like: "[1,2]". Support also single value "1".
            if (string.IsNullOrWhiteSpace(stored)) return new List<int>();
            var s = stored.Trim();

            s = s.Trim('[', ']');
            if (string.IsNullOrWhiteSpace(s)) return new List<int>();

            var parts = s.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            var list = new List<int>();
            foreach (var p in parts)
            {
                if (int.TryParse(p, out var id)) list.Add(id);
            }
            return list;
        }

        private static string BuildIntakeStoredValue(IEnumerable<int> intakeIds)
        {
            var ids = (intakeIds ?? Array.Empty<int>()).Distinct().OrderBy(x => x).ToArray();
            return "[" + string.Join(",", ids) + "]";
        }

        private static string ToDayLabel(DateTime dt)
        {
            return dt.DayOfWeek switch
            {
                DayOfWeek.Monday => "Mon",
                DayOfWeek.Tuesday => "Tue",
                DayOfWeek.Wednesday => "Wed",
                DayOfWeek.Thursday => "Thu",
                DayOfWeek.Friday => "Fri",
                DayOfWeek.Saturday => "Sat",
                DayOfWeek.Sunday => "Sun",
                _ => string.Empty
            };
        }

        private static bool Overlaps(TimeSpan s1, TimeSpan e1, TimeSpan s2, TimeSpan e2)
            => s1 < e2 && s2 < e1;

        private sealed record CandidateSlot(string Day, TimeSpan Start, TimeSpan End);

        private sealed class SessionInstance
        {
            public SessionInstance(CoursePlanItem item, int sessionIndex)
            {
                CourseId = item.CourseId;
                IntakeIds = (item.IntakeIds ?? new List<int>()).Distinct().OrderBy(x => x).ToList();
                LecturerId = item.LecturerId;
                SecondLecturerId = item.SecondLecturerId;
                DurationMinutes = item.DurationMinutes;
                FixedRoomId = item.FixedRoomId;
                AllowedRoomIds = item.AllowedRoomIds ?? new List<int>();
                ClassType = item.ClassType;
                SessionIndex = sessionIndex;
                NumStudents = item.NumStudents;

                AllowFriday = item.AllowFriday;
                AllowedDays = item.AllowedDays ?? new List<string>();
                LecturerProhibitedTimes = item.LecturerProhibitedTimes ?? new List<CMS_Models.TimetableGeneration.TimeBlock>();
                SpreadEvenlyAcrossDays = item.SpreadEvenlyAcrossDays;
            }

            public int CourseId { get; }
            public List<int> IntakeIds { get; }
            public Guid LecturerId { get; }
            public Guid? SecondLecturerId { get; }
            public int DurationMinutes { get; }
            public int? FixedRoomId { get; }
            public List<int> AllowedRoomIds { get; }
            public int AllowedRoomsCount => (FixedRoomId.HasValue ? 1 : (AllowedRoomIds?.Count > 0 ? AllowedRoomIds.Count : int.MaxValue));
            public string? ClassType { get; }
            public int SessionIndex { get; }

            public bool AllowFriday { get; }
            public List<string> AllowedDays { get; }
            public List<CMS_Models.TimetableGeneration.TimeBlock> LecturerProhibitedTimes { get; private set; }

            public void AppendLecturerBlocks(IEnumerable<CMS_Models.TimetableGeneration.TimeBlock> blocks)
            {
                if (blocks == null) return;
                LecturerProhibitedTimes = (LecturerProhibitedTimes ?? new List<CMS_Models.TimetableGeneration.TimeBlock>())
                    .Concat(blocks)
                    .ToList();
            }

            public int NumStudents { get; }
            public bool SpreadEvenlyAcrossDays { get; }
        }

        private sealed class ExistingSlot
        {
            public string Day { get; set; } = string.Empty;
            public TimeSpan Start { get; set; }
            public TimeSpan End { get; set; }
            public int? RoomId { get; set; }
            public Guid LecturerId { get; set; }
            public Guid? SecondLecturerId { get; set; }
            public List<int> IntakeIds { get; set; } = new();
            public int SemesterId { get; set; }
        }

        private sealed class RoomBookingSlot
        {
            public int RoomId { get; set; }
            public string Day { get; set; } = string.Empty;
            public TimeSpan? Start { get; set; }
            public TimeSpan? End { get; set; }
            public bool IsWholeDay { get; set; }
        }

        private sealed class OccupancyIndex
        {
            private readonly Dictionary<string, List<TimeRange>> _room = new(StringComparer.OrdinalIgnoreCase);
            private readonly Dictionary<string, List<TimeRange>> _intake = new(StringComparer.OrdinalIgnoreCase);
            private readonly Dictionary<Guid, Dictionary<string, List<TimeRange>>> _lecturer = new();

            public OccupancyIndex(IEnumerable<ExistingSlot> existing)
            {
                foreach (var e in existing)
                {
                    if (e.RoomId.HasValue)
                        AddRoom(e.RoomId.Value, e.Day, e.Start, e.End);

                    foreach (var intakeId in e.IntakeIds)
                        AddIntake(intakeId, e.Day, e.Start, e.End);

                    AddLecturer(e.LecturerId, e.Day, e.Start, e.End);
                    if (e.SecondLecturerId.HasValue)
                        AddLecturer(e.SecondLecturerId.Value, e.Day, e.Start, e.End);
                }
            }

            public void Add(string day, TimeSpan start, TimeSpan end, int roomId, Guid lecturerId, Guid? secondLecturerId, List<int> intakeIds)
            {
                AddRoom(roomId, day, start, end);
                foreach (var intakeId in intakeIds)
                    AddIntake(intakeId, day, start, end);

                AddLecturer(lecturerId, day, start, end);
                if (secondLecturerId.HasValue)
                    AddLecturer(secondLecturerId.Value, day, start, end);
            }

            public bool IsRoomFree(int roomId, string day, TimeSpan start, TimeSpan end)
                => !HasOverlap(_room, $"{roomId}|{day}", start, end);

            public bool AreIntakesFree(List<int> intakeIds, string day, TimeSpan start, TimeSpan end)
            {
                foreach (var id in intakeIds)
                {
                    if (HasOverlap(_intake, $"{id}|{day}", start, end)) return false;
                }
                return true;
            }

            public bool IsLecturerFree(Guid lecturerId, Guid? secondLecturerId, string day, TimeSpan start, TimeSpan end)
            {
                if (lecturerId != Guid.Empty && HasLecturerOverlap(lecturerId, day, start, end)) return false;
                if (secondLecturerId.HasValue && HasLecturerOverlap(secondLecturerId.Value, day, start, end)) return false;
                return true;
            }

            private void AddRoom(int roomId, string day, TimeSpan start, TimeSpan end)
                => AddTo(_room, $"{roomId}|{day}", start, end);

            private void AddIntake(int intakeId, string day, TimeSpan start, TimeSpan end)
                => AddTo(_intake, $"{intakeId}|{day}", start, end);

            private void AddLecturer(Guid lecturerId, string day, TimeSpan start, TimeSpan end)
            {
                if (!_lecturer.TryGetValue(lecturerId, out var byDay))
                {
                    byDay = new Dictionary<string, List<TimeRange>>(StringComparer.OrdinalIgnoreCase);
                    _lecturer[lecturerId] = byDay;
                }

                AddTo(byDay, day, start, end);
            }

            private bool HasLecturerOverlap(Guid lecturerId, string day, TimeSpan start, TimeSpan end)
            {
                if (!_lecturer.TryGetValue(lecturerId, out var byDay)) return false;
                return HasOverlap(byDay, day, start, end);
            }

            private static void AddTo(Dictionary<string, List<TimeRange>> dict, string key, TimeSpan start, TimeSpan end)
            {
                if (!dict.TryGetValue(key, out var list))
                {
                    list = new List<TimeRange>();
                    dict[key] = list;
                }
                list.Add(new TimeRange(start, end));
            }

            private static bool HasOverlap(Dictionary<string, List<TimeRange>> dict, string key, TimeSpan start, TimeSpan end)
            {
                if (!dict.TryGetValue(key, out var list)) return false;
                foreach (var tr in list)
                {
                    if (Overlaps(start, end, tr.Start, tr.End)) return true;
                }
                return false;
            }

            private sealed record TimeRange(TimeSpan Start, TimeSpan End);
        }

        private sealed class RoomInfo
        {
            public int Id { get; set; }
            public int MaxCapacity { get; set; }
            public string NotifyRole { get; set; } = string.Empty;
            public bool IsActive { get; set; }
        }
    }
}
