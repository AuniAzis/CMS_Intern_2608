using System;
using System.Collections.Generic;
using System.Linq;

namespace CMS_Models
{
    // The timetable template of an SKM / DKM class: the days and sessions (Morning / Afternoon) the class meets, how often
    // (every N weeks), and from when until a date or a number of sessions. CMS_Business.Services.SKMDKMTimetablePlanner
    // turns it into dated sessions and the class's session repository creates them (CreateFromTimetable). The template
    // itself isn't stored: the sessions it creates are the timetable.
    public class SKMDKMTimetableTemplateDTO
    {
        public const string Ends_OnDate = "OnDate";
        public const string Ends_AfterSessions = "AfterSessions";

        public List<DayOfWeek> Days { get; set; } = new List<DayOfWeek>();
        public List<string> Sessions { get; set; } = new List<string>();   // SKMConstants / DKMConstants.AttendanceSession_*
        public int RepeatEveryWeeks { get; set; } = 1;                     // 1 = every week, 2 = every other week…
        public DateTime? StartDate { get; set; }
        public string Ends { get; set; } = Ends_OnDate;
        public DateTime? EndDate { get; set; }                             // the last day, when Ends is OnDate
        public int? SessionCount { get; set; }                             // sessions in the timetable, when Ends is AfterSessions
        public bool SkipPublicHolidays { get; set; } = true;               // Admin > Public Holiday
        public string? Topic { get; set; }
        public string? Venue { get; set; }
        public string? Remarks { get; set; }
    }

    // One dated session a timetable template gives.
    public class SKMDKMTimetableSlotDTO
    {
        public DateTime Date { get; set; }
        public string Session { get; set; } = "";
        public bool Exists { get; set; }           // already in the class's timetable: kept as it is
        public string? Holiday { get; set; }       // the public holiday it falls on: skipped
        public bool IsNew => !Exists && Holiday == null;
    }

    // What a timetable template gives for one class (SKM / DKMAttendanceSessionRepository.PlanTimetable), and after
    // CreateFromTimetable how many sessions were created and for how many students.
    public class SKMDKMTimetablePlanDTO
    {
        public List<string> Problems { get; set; } = new List<string>();
        public List<SKMDKMTimetableSlotDTO> Slots { get; set; } = new List<SKMDKMTimetableSlotDTO>();
        public int NewCount => Slots.Count(s => s.IsNew);
        public int ExistingCount => Slots.Count(s => s.Exists);
        public int HolidayCount => Slots.Count(s => s.Holiday != null);
        public int Created { get; set; }
        public int Students { get; set; }
    }
}
