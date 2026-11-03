using CMS_DataAccess;
using CMS_Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace CMS_Business.Services
{
    // Turns a class's timetable template (SKMDKMTimetableTemplateDTO: days, Morning / Afternoon, every N weeks, until a
    // date or a number of sessions) into dated sessions. It is the same for both modules: each module's session repository
    // loads the class's sessions and the public holidays, passes its own session names, and creates the new sessions with
    // their attendance rows (SKM / DKMAttendanceSessionRepository.CreateFromTimetable).
    public static class SKMDKMTimetablePlanner
    {
        public const int MaxRepeatEveryWeeks = 12;
        public const int MaxMonths = 24;          // a template runs for at most this long
        public const int MaxSessions = 1000;      // and adds at most this many sessions (18 months of weekdays, both sessions, is ~780)

        // What is wrong with a template, in the instructor's words; empty when it can be planned.
        public static List<string> Problems(SKMDKMTimetableTemplateDTO template, IReadOnlyList<string> sessionsAll)
        {
            var problems = new List<string>();
            if (!template.Days.Any())
            {
                problems.Add("Please pick at least one day.");
            }
            if (!template.Sessions.Any())
            {
                problems.Add("Please pick the Morning session, the Afternoon session or both.");
            }
            else if (template.Sessions.Any(s => !sessionsAll.Contains(s)))
            {
                problems.Add("Please pick a valid session.");
            }
            if (template.RepeatEveryWeeks < 1 || template.RepeatEveryWeeks > MaxRepeatEveryWeeks)
            {
                problems.Add($"The timetable can repeat every 1 to {MaxRepeatEveryWeeks} weeks.");
            }
            if (template.StartDate == null)
            {
                problems.Add("Please pick the day the timetable starts.");
            }

            if (template.Ends == SKMDKMTimetableTemplateDTO.Ends_AfterSessions)
            {
                if (template.SessionCount == null || template.SessionCount < 1 || template.SessionCount > MaxSessions)
                {
                    problems.Add($"The timetable can have 1 to {MaxSessions} sessions.");
                }
            }
            else if (template.Ends == SKMDKMTimetableTemplateDTO.Ends_OnDate)
            {
                if (template.EndDate == null)
                {
                    problems.Add("Please pick the day the timetable ends.");
                }
                else if (template.StartDate != null && template.EndDate.Value.Date < template.StartDate.Value.Date)
                {
                    problems.Add("The timetable can't end before it starts.");
                }
                else if (template.StartDate != null && template.EndDate.Value.Date > template.StartDate.Value.Date.AddMonths(MaxMonths))
                {
                    problems.Add($"A timetable can run for up to {MaxMonths} months.");
                }
            }
            else
            {
                problems.Add("Please choose when the timetable ends.");
            }
            return problems;
        }

        // The last day a template can reach, to load the public holidays up to it.
        public static DateTime LastDay(SKMDKMTimetableTemplateDTO template) =>
            template.Ends == SKMDKMTimetableTemplateDTO.Ends_OnDate && template.EndDate != null
                ? template.EndDate.Value.Date
                : (template.StartDate ?? DateTime.UtcNow.AddHours(8)).Date.AddMonths(MaxMonths);

        /// <summary>
        /// The sessions a template gives, by date (Morning before Afternoon). Weeks are counted from the week (Monday to
        /// Sunday) of the start day, so "every 2 weeks" takes that week, skips the next, and so on. Each session is new, already
        /// in the class's timetable (kept as it is), or on a public holiday (skipped when the template skips holidays; one
        /// already in the timetable stays). "After N sessions" counts the new sessions and the ones already there, not the
        /// skipped holidays, so filling in the same template again adds nothing.
        /// </summary>
        public static SKMDKMTimetablePlanDTO Plan(SKMDKMTimetableTemplateDTO template, IReadOnlyList<string> sessionsInOrder,
                                                  IEnumerable<(DateTime Date, string Session)> existing, IEnumerable<PublicHoliday> holidays)
        {
            var plan = new SKMDKMTimetablePlanDTO { Problems = Problems(template, sessionsInOrder) };
            if (plan.Problems.Any())
            {
                return plan;
            }

            var start = template.StartDate!.Value.Date;
            var lastDay = LastDay(template);
            var taken = existing.Select(e => (e.Date.Date, e.Session)).ToHashSet();
            var holidayList = holidays.ToList();
            var sessions = sessionsInOrder.Where(s => template.Sessions.Contains(s)).ToList();
            var firstWeek = WeekStart(start);
            var counted = 0;
            var added = 0;

            for (var day = start; day <= lastDay; day = day.AddDays(1))
            {
                if (!template.Days.Contains(day.DayOfWeek) || (WeekStart(day) - firstWeek).Days / 7 % template.RepeatEveryWeeks != 0)
                {
                    continue;
                }
                var holiday = template.SkipPublicHolidays ? holidayList.FirstOrDefault(h => Covers(h, day)) : null;
                foreach (var session in sessions)
                {
                    var exists = taken.Contains((day, session));
                    plan.Slots.Add(new SKMDKMTimetableSlotDTO
                    {
                        Date = day,
                        Session = session,
                        Exists = exists,
                        Holiday = exists || holiday == null ? null
                            : string.IsNullOrWhiteSpace(holiday.HolidayName) ? "Public holiday" : holiday.HolidayName.Trim()
                    });
                    if (!exists && holiday == null)
                    {
                        added++;
                    }
                    if (exists || holiday == null)
                    {
                        counted++;
                    }
                    if (template.Ends == SKMDKMTimetableTemplateDTO.Ends_AfterSessions && counted >= template.SessionCount)
                    {
                        return plan;
                    }
                    if (added > MaxSessions)
                    {
                        plan.Problems.Add($"This timetable would add more than {MaxSessions} sessions. Please end it sooner.");
                        return plan;
                    }
                }
            }
            return plan;
        }

        // Monday of the day's week.
        private static DateTime WeekStart(DateTime day) => day.Date.AddDays(-(((int)day.DayOfWeek + 6) % 7));

        // A holiday without an end date (EndDate 0001-01-01, as most single-day ones are stored) is its start date only.
        private static bool Covers(PublicHoliday holiday, DateTime day)
        {
            var end = holiday.EndDate.Date < holiday.StartDate.Date ? holiday.StartDate.Date : holiday.EndDate.Date;
            return holiday.StartDate.Date <= day && day <= end;
        }
    }
}
