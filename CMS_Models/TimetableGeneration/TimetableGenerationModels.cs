using System;
using System.Collections.Generic;

namespace CMS_Models.TimetableGeneration
{
    public sealed class TimetableGenerateRequest
    {
        public int SemesterId { get; set; }
        public List<CoursePlanItem> Items { get; set; } = new();

        // Weekly template space
        public string[] Days { get; set; } = new[] { "Mon", "Tue", "Wed", "Thu", "Fri" };
        public TimeSpan DayStart { get; set; } = new TimeSpan(8, 30, 0);
        public TimeSpan DayEnd { get; set; } = new TimeSpan(18, 0, 0);
        public int SlotMinutes { get; set; } = 30;

        // Global blocks (e.g. lunch) can be configured by caller; generator may also enforce defaults.
        public List<TimeBlock> GlobalBlockedTimes { get; set; } = new();
    }

    public sealed class CoursePlanItem
    {
        public int CourseId { get; set; }

        /// <summary>
        /// Intakes (from Intake table). Use multiple values for combined intakes.
        /// </summary>
        public List<int> IntakeIds { get; set; } = new();

        // Lecturer(s) teaching this course/intake.
        public Guid LecturerId { get; set; }
        public Guid? SecondLecturerId { get; set; }

        // How many sessions per week for this course/intake.
        public int SessionsPerWeek { get; set; }

        // Duration per session.
        public int DurationMinutes { get; set; }

        // Optional fixed room. If null, generator will choose an available room.
        public int? FixedRoomId { get; set; }

        // Optional allowed rooms. If empty and FixedRoomId is null -> any room.
        public List<int> AllowedRoomIds { get; set; } = new();

        public string? ClassType { get; set; }

        /// <summary>
        /// Number of students for capacity-based room selection.
        /// </summary>
        public int NumStudents { get; set; }

        /// <summary>
        /// Default policy: avoid Friday. Set true if this course is allowed/required to be scheduled on Friday.
        /// </summary>
        public bool AllowFriday { get; set; } = false;

        /// <summary>
        /// Optional restriction: only generate sessions on these days (e.g. ["Fri"]). Empty means any day.
        /// </summary>
        public List<string> AllowedDays { get; set; } = new();

        /// <summary>
        /// Optional lecturer prohibited windows for this particular plan item (e.g. lecturer unavailable).
        /// Applied in addition to global blocked times.
        /// </summary>
        public List<TimeBlock> LecturerProhibitedTimes { get; set; } = new();

        /// <summary>
        /// Try to spread sessions for the same class across different days.
        /// </summary>
        public bool SpreadEvenlyAcrossDays { get; set; } = true;
    }

    public sealed class TimeBlock
    {
        /// <summary>
        /// Day label (Mon/Tue/Wed/Thu/Fri). If null/empty => applies to all days.
        /// </summary>
        public string? Day { get; set; }

        public TimeSpan Start { get; set; }
        public TimeSpan End { get; set; }
    }

    public sealed class TimetableGenerateResult
    {
        public List<GeneratedTimetableRow> Rows { get; set; } = new();
        public List<UnscheduledItem> Unscheduled { get; set; } = new();
    }

    public sealed class GeneratedTimetableRow
    {
        public int ClassId { get; set; }
        public int CourseId { get; set; }

        /// <summary>
        /// The intake group (single or combined) represented by IntakeIds.
        /// </summary>
        public List<int> IntakeIds { get; set; } = new();

        public string Day { get; set; } = string.Empty;
        public TimeSpan Start { get; set; }
        public TimeSpan End { get; set; }
        public int RoomId { get; set; }
        public Guid LecturerId { get; set; }
        public Guid? SecondLecturerId { get; set; }
        public string? ClassType { get; set; }
        public int NumStudents { get; set; }
    }

    public sealed class UnscheduledItem
    {
        public int CourseId { get; set; }
        public List<int> IntakeIds { get; set; } = new();
        public int SessionIndex { get; set; }
        public string Reason { get; set; } = string.Empty;
    }
}
