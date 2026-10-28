using CMS_Business.Services;
using CMS_DataAccess;
using CMS_Models;

namespace CMS_UnitTests.RepositoryTests
{
    // The timetable template of an SKM / DKM class: which dated sessions a template gives (SKMDKMTimetablePlanner).
    public class SKMDKMTimetablePlannerTests
    {
        private static readonly IReadOnlyList<string> Sessions = SKMConstants.AttendanceSessions_All;
        private const string Morning = SKMConstants.AttendanceSession_Morning;
        private const string Afternoon = SKMConstants.AttendanceSession_Afternoon;
        private static readonly DateTime Mon2Nov = new DateTime(2026, 11, 2);   // a Monday

        private static SKMDKMTimetableTemplateDTO Template(DateTime start, DateTime? end, params DayOfWeek[] days) => new SKMDKMTimetableTemplateDTO
        {
            Days = days.ToList(),
            Sessions = new List<string> { Morning, Afternoon },
            StartDate = start,
            EndDate = end
        };

        private static SKMDKMTimetablePlanDTO Plan(SKMDKMTimetableTemplateDTO template, IEnumerable<(DateTime, string)>? existing = null,
                                                   params PublicHoliday[] holidays) =>
            SKMDKMTimetablePlanner.Plan(template, Sessions, existing ?? Enumerable.Empty<(DateTime, string)>(), holidays);

        private static string Slot(SKMDKMTimetableSlotDTO s) => $"{s.Date:d/M} {s.Session}";

        [Fact]
        public void Plan_GivesEachPickedDayAndSession_MorningBeforeAfternoon()
        {
            var plan = Plan(Template(Mon2Nov, new DateTime(2026, 11, 13), DayOfWeek.Monday, DayOfWeek.Wednesday));

            using (new AssertionScope())
            {
                plan.Problems.Should().BeEmpty();
                plan.Slots.Select(Slot).Should().Equal(
                    "2/11 Morning", "2/11 Afternoon", "4/11 Morning", "4/11 Afternoon",
                    "9/11 Morning", "9/11 Afternoon", "11/11 Morning", "11/11 Afternoon");
                plan.NewCount.Should().Be(8);
            }
        }

        [Fact]
        public void Plan_EveryTwoWeeks_CountsWeeksFromTheWeekOfTheStartDay()
        {
            // Starts on Wednesday 4 Nov: that week (from Monday 2 Nov) is on, the next is off, the one after is on again.
            var template = Template(new DateTime(2026, 11, 4), new DateTime(2026, 11, 20), DayOfWeek.Monday, DayOfWeek.Wednesday);
            template.Sessions = new List<string> { Morning };
            template.RepeatEveryWeeks = 2;

            Plan(template).Slots.Select(Slot).Should().Equal("4/11 Morning", "16/11 Morning", "18/11 Morning");
        }

        [Fact]
        public void Plan_AfterNSessions_StopsAtTheNthSession()
        {
            var template = Template(Mon2Nov, null, DayOfWeek.Monday, DayOfWeek.Wednesday, DayOfWeek.Friday);
            template.Sessions = new List<string> { Afternoon };
            template.Ends = SKMDKMTimetableTemplateDTO.Ends_AfterSessions;
            template.SessionCount = 4;

            Plan(template).Slots.Select(Slot).Should().Equal("2/11 Afternoon", "4/11 Afternoon", "6/11 Afternoon", "9/11 Afternoon");
        }

        [Fact]
        public void Plan_SkipsPublicHolidays_WhichDontCountTowardsTheSessions()
        {
            var template = Template(Mon2Nov, null, DayOfWeek.Monday, DayOfWeek.Wednesday);
            template.Sessions = new List<string> { Morning };
            template.Ends = SKMDKMTimetableTemplateDTO.Ends_AfterSessions;
            template.SessionCount = 4;
            var oneDay = new PublicHoliday { HolidayName = "Deepavali ", StartDate = new DateTime(2026, 11, 4), EndDate = DateTime.MinValue };   // no end date, as most are stored
            var twoDays = new PublicHoliday { HolidayName = "State holiday", StartDate = new DateTime(2026, 11, 9), EndDate = new DateTime(2026, 11, 10) };

            var skipped = Plan(template, null, oneDay, twoDays);
            template.SkipPublicHolidays = false;
            var kept = Plan(template, null, oneDay, twoDays);

            using (new AssertionScope())
            {
                skipped.Slots.Select(Slot).Should().Equal("2/11 Morning", "4/11 Morning", "9/11 Morning", "11/11 Morning", "16/11 Morning", "18/11 Morning");
                skipped.Slots.Where(s => s.Holiday != null).Select(s => s.Holiday).Should().Equal("Deepavali", "State holiday");
                skipped.NewCount.Should().Be(4);
                skipped.HolidayCount.Should().Be(2);
                kept.Slots.Select(Slot).Should().Equal("2/11 Morning", "4/11 Morning", "9/11 Morning", "11/11 Morning");
                kept.NewCount.Should().Be(4);
            }
        }

        [Fact]
        public void Plan_KeepsSessionsAlreadyInTheTimetable_AndCountsThem()
        {
            var template = Template(Mon2Nov, null, DayOfWeek.Monday, DayOfWeek.Wednesday);
            template.Ends = SKMDKMTimetableTemplateDTO.Ends_AfterSessions;
            template.SessionCount = 4;

            var plan = Plan(template, new[] { (new DateTime(2026, 11, 2), Afternoon), (new DateTime(2026, 11, 4), Morning) });

            using (new AssertionScope())
            {
                plan.Slots.Select(Slot).Should().Equal("2/11 Morning", "2/11 Afternoon", "4/11 Morning", "4/11 Afternoon");
                plan.Slots.Where(s => s.Exists).Select(Slot).Should().Equal("2/11 Afternoon", "4/11 Morning");
                plan.NewCount.Should().Be(2);
                plan.ExistingCount.Should().Be(2);
            }
        }

        [Fact]
        public void Problems_ExplainWhatIsMissingOrOutOfRange()
        {
            List<string> ProblemsOf(Action<SKMDKMTimetableTemplateDTO> change)
            {
                var template = Template(Mon2Nov, new DateTime(2026, 12, 31), DayOfWeek.Monday);
                change(template);
                return SKMDKMTimetablePlanner.Problems(template, Sessions);
            }

            using (new AssertionScope())
            {
                ProblemsOf(t => { }).Should().BeEmpty();
                ProblemsOf(t => t.Days.Clear()).Should().ContainSingle().Which.Should().Contain("day");
                ProblemsOf(t => t.Sessions.Clear()).Should().ContainSingle().Which.Should().Contain("Morning");
                ProblemsOf(t => t.Sessions = new List<string> { "Evening" }).Should().ContainSingle();
                ProblemsOf(t => t.RepeatEveryWeeks = 0).Should().ContainSingle();
                ProblemsOf(t => t.RepeatEveryWeeks = SKMDKMTimetablePlanner.MaxRepeatEveryWeeks + 1).Should().ContainSingle();
                ProblemsOf(t => t.StartDate = null).Should().ContainSingle();
                ProblemsOf(t => t.EndDate = new DateTime(2026, 11, 1)).Should().ContainSingle().Which.Should().Contain("before it starts");
                ProblemsOf(t => t.EndDate = Mon2Nov.AddMonths(SKMDKMTimetablePlanner.MaxMonths).AddDays(1)).Should().ContainSingle();
                ProblemsOf(t => { t.Ends = SKMDKMTimetableTemplateDTO.Ends_AfterSessions; t.SessionCount = 0; }).Should().ContainSingle();
                ProblemsOf(t => t.Ends = "Never").Should().ContainSingle();
            }
        }

        [Fact]
        public void Plan_RefusesATimetableOfMoreThanTheMaximumSessions()
        {
            var everyDay = Enum.GetValues<DayOfWeek>();
            var plan = Plan(Template(Mon2Nov, Mon2Nov.AddMonths(SKMDKMTimetablePlanner.MaxMonths), everyDay));

            plan.Problems.Should().ContainSingle().Which.Should().Contain(SKMDKMTimetablePlanner.MaxSessions.ToString());
        }
    }
}
