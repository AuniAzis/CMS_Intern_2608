using CMS_Business.Mapper;
using CMSWeb_Server.Helper;
using System.Linq;
using System.Security.Claims;
// Reuses the factory mock nested in TktTicketRepositoryTests until it is moved to a shared helper file.
using DbContextFactoryMock = CMS_UnitTests.RepositoryTests.TktTicketRepositoryTests.TktTicketRepositoryTestBase.DbContextFactoryMock;

namespace CMS_UnitTests.RepositoryTests
{
    public class DKMRepositoryTests
    {
        public class DKMTestBase //Arrange: Common Setups
        {
            // The real MappingProfile, so a missing DKM map fails the tests.
            protected static readonly IMapper _mapper = new MapperConfiguration(c => c.AddProfile<MappingProfile>()).CreateMapper();
            protected readonly DbContextFactoryMock _dbContextFactoryMock;
            protected readonly Guid _instructorId = Guid.NewGuid();
            protected readonly Guid _otherInstructorId = Guid.NewGuid();
            protected readonly Guid _userId = Guid.NewGuid();

            public DKMTestBase(string databaseName) //isolated mockDb
            {
                var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                    .UseInMemoryDatabase(databaseName)
                    .Options;
                _dbContextFactoryMock = new DbContextFactoryMock(options);

                // The shared programme list as SKMDKM_SeedProgrammes.sql leaves it: one SKM and one DKM programme.
                using var context = _dbContextFactoryMock.CreateDbContext();
                context.Programmes.AddRange(
                    new Programme { IsActive = true, SchoolId = SKMDKMConstants.ProgrammeSchoolId, ProgrammeType = SKMDKMConstants.Module_SKM, Code = "CIA", Name = SKMConstants.Programme_SKM },
                    new Programme { IsActive = true, SchoolId = SKMDKMConstants.ProgrammeSchoolId, ProgrammeType = SKMDKMConstants.Module_DKM, Code = "CIA", Name = DKMConstants.Programme_DKM });
                context.SaveChanges();
            }

            protected int AddClass(Guid instructorId, bool isActive = true)
            {
                using var context = _dbContextFactoryMock.CreateDbContext();
                var obj = new DKMClass { Name = "CIA-" + Guid.NewGuid().ToString("N")[..6], ProgrammeId = context.Programmes.Single(p => p.Name == DKMConstants.Programme_DKM).Id, InstructorId = instructorId, IsActive = isActive };
                context.DKMClasses.Add(obj);
                context.SaveChanges();
                return obj.Id;
            }

            protected int DKMProgrammeId()
            {
                using var context = _dbContextFactoryMock.CreateDbContext();
                return context.Programmes.Single(p => p.Name == DKMConstants.Programme_DKM).Id;
            }

            // A new person (TVETStudents, with an IC number of their own) with a DKM enrollment, in the class if one is given
            // (DKMClassStudents); returns the enrollment's id, which is what DKMStudentId holds.
            protected int AddStudent(int? classId, string status = DKMConstants.StudentStatus_Active, string? eduEmail = null, double leaveQuota = DKMConstants.DefaultLeaveQuota)
            {
                using var context = _dbContextFactoryMock.CreateDbContext();
                var obj = new TVETEnrollment
                {
                    ProgrammeId = context.Programmes.Single(p => p.Name == DKMConstants.Programme_DKM).Id,
                    EduEmail = eduEmail ?? $"{Guid.NewGuid():N}@vitrox.edu.my",
                    Status = status,
                    LeaveQuota = leaveQuota
                };
                var person = new TVETStudent { Name = "Student " + Guid.NewGuid().ToString("N")[..6], NRIC = NewNric(), Mobile = "0123456789" };
                person.Enrollments.Add(obj);
                context.TVETStudents.Add(person);
                context.SaveChanges();
                if (classId != null)
                {
                    context.DKMClassStudents.Add(new DKMClassStudent { DKMClassId = classId.Value, DKMStudentId = obj.Id });
                    context.SaveChanges();
                }
                return obj.Id;
            }

            // The classes the student is in.
            protected List<int> ClassesOf(int studentId)
            {
                using var context = _dbContextFactoryMock.CreateDbContext();
                return context.DKMClassStudents.Where(cs => cs.DKMStudentId == studentId).Select(cs => cs.DKMClassId).OrderBy(id => id).ToList();
            }

            // An intake (a batch: TVETCompanies with a programme) of the DKM programme.
            protected int AddBatch(string name, bool isActive = true)
            {
                using var context = _dbContextFactoryMock.CreateDbContext();
                var obj = new TVETCompany { Name = name, Year = 2026, ProgrammeId = context.Programmes.Single(p => p.Name == DKMConstants.Programme_DKM).Id, IsActive = isActive };
                context.TVETCompanies.Add(obj);
                context.SaveChanges();
                return obj.Id;
            }

            private static int _lastNric;
            protected static string NewNric() => $"000202-07-{Interlocked.Increment(ref _lastNric):0000}";

            protected DKMStudentRepository StudentRepository => new DKMStudentRepository(_dbContextFactoryMock, _mapper);
            protected DKMClassRepository ClassRepository => new DKMClassRepository(_dbContextFactoryMock, _mapper);
            protected DKMLeaveApplicationRepository LeaveRepository => new DKMLeaveApplicationRepository(_dbContextFactoryMock, _mapper);
            protected DKMAttendanceSessionRepository SessionRepository => new DKMAttendanceSessionRepository(_dbContextFactoryMock, _mapper);
            protected DKMAttendanceRepository AttendanceRepository => new DKMAttendanceRepository(_dbContextFactoryMock, _mapper);
            protected DKMWarningLetterRepository WarningLetterRepository => new DKMWarningLetterRepository(_dbContextFactoryMock, _mapper);
            protected SKMDKMProgrammeRepository ProgrammeRepository => new SKMDKMProgrammeRepository(_dbContextFactoryMock, _mapper);

            protected void MarkAttendance(int sessionId, int studentId, string status)
            {
                using var context = _dbContextFactoryMock.CreateDbContext();
                context.DKMAttendances.Single(a => a.DKMAttendanceSessionId == sessionId && a.DKMStudentId == studentId).Status = status;
                context.SaveChanges();
            }

            // Creates `count` Saturday sessions (Morning and Afternoon) before ClassDay and marks the student Absent in each.
            protected async Task<List<DKMAttendanceSessionDTO>> AddAbsentSessions(int classId, int studentId, int count)
            {
                var sessions = new List<DKMAttendanceSessionDTO>();
                for (var i = 0; i < count; i++)
                {
                    var session = await CreateSession(classId, ClassDay.AddDays(-7 * (i / 2 + 1)),
                        i % 2 == 0 ? DKMConstants.AttendanceSession_Morning : DKMConstants.AttendanceSession_Afternoon);
                    MarkAttendance(session.Id, studentId, DKMConstants.AttendanceStatus_Absent);
                    sessions.Add(session);
                }
                return sessions;
            }

            protected Task<DKMAttendanceSessionDTO> CreateSession(int classId, DateTime date, string session = DKMConstants.AttendanceSession_Morning) =>
                SessionRepository.Create(new DKMAttendanceSessionDTO { DKMClassId = classId, SessionDate = date, Session = session, CreatedByUserId = _userId });

            protected static DKMLeaveApplicationDTO NewLeave(int studentId, string type = DKMConstants.LeaveType_Regular, string? mcFileName = null) =>
                new DKMLeaveApplicationDTO { DKMStudentId = studentId, LeaveType = type, Reason = "Family matter", MCFileName = mcFileName };

            // Applies "as of" a fixed day, so the 3-days-before / 1-month-after window doesn't depend on when the tests run.
            protected async Task<List<DKMLeaveApplicationDTO>> ApplyOn(DateTime today, DKMLeaveApplicationDTO leave, params int[] sessionIds) =>
                (await LeaveRepository.Apply(leave, sessionIds, today)).ToList();

            protected static readonly DateTime ClassDay = new DateTime(2026, 11, 14);  // a Saturday
        }

        public class DKMStudent_Repository : DKMTestBase
        {
            public DKMStudent_Repository() : base("DKMStudentRepositoryTests" + Guid.NewGuid()) { }

            [Fact]
            public async Task Create_RefusesADuplicateEduEmail_IgnoringCase()
            {
                AddStudent(null, eduEmail: "ali@vitrox.edu.my");

                var act = () => StudentRepository.Create(new DKMStudentDTO { Name = "Ali 2", NRIC = "1", Mobile = "1", EduEmail = " ALI@vitrox.edu.my ", Programme = DKMConstants.Programme_DKM });

                await act.Should().ThrowAsync<InvalidOperationException>();
            }

            [Fact]
            public async Task SaveDocuments_PutsTheRegistrysUploadsOnThePerson_IncludingTheSKML3Certificate()
            {
                var studentId = AddStudent(null, eduEmail: "dkm_x@vitrox.edu.my");
                var documents = await StudentRepository.Get(studentId);
                documents.SKML3CertFileName = "dkm_reg/1/abc/Sijil_SKM_L3_ALI.pdf";
                documents.ResultSheetFileName = "dkm_reg/1/def/SPM_result_sheet_ALI.pdf";

                var changed = await StudentRepository.SaveDocuments(studentId, documents, _userId);

                var saved = await StudentRepository.Get(studentId);
                using (new AssertionScope())
                {
                    changed.Should().Be(1);
                    saved.SKML3CertFileName.Should().Be("dkm_reg/1/abc/Sijil_SKM_L3_ALI.pdf");
                    saved.ResultSheetFileName.Should().Be("dkm_reg/1/def/SPM_result_sheet_ALI.pdf");
                }
            }

            [Fact]
            public async Task GetByEduEmail_MatchesExactlyAndNeverByContains()
            {
                AddStudent(null, eduEmail: "ali.bakar@vitrox.edu.my");

                var exact = await StudentRepository.GetByEduEmail("ALI.BAKAR@vitrox.edu.my");
                var partial = await StudentRepository.GetByEduEmail("bakar@vitrox.edu.my");

                using (new AssertionScope())
                {
                    exact.Id.Should().NotBe(0);
                    partial.Id.Should().Be(0);
                }
            }

            [Fact]
            public async Task Update_StampsApprovalTheFirstTimeAStudentBecomesActive()
            {
                var id = AddStudent(null, status: DKMConstants.StudentStatus_Pending);
                var dto = await StudentRepository.Get(id);
                dto.Status = DKMConstants.StudentStatus_Active;
                dto.UpdatedByUserId = _userId;

                var updated = await StudentRepository.Update(dto);

                using (new AssertionScope())
                {
                    updated.ApprovedByUserId.Should().Be(_userId);
                    updated.ApprovedDate.Should().NotBeNull();
                }
            }

            [Fact]
            public async Task GetAllByInstructor_ReturnsOnlyStudentsOfThatInstructorsClasses()
            {
                var myClass = AddClass(_instructorId);
                var otherClass = AddClass(_otherInstructorId);
                var mine = AddStudent(myClass);
                AddStudent(otherClass);

                var result = await StudentRepository.GetAllByInstructor(_instructorId);

                result.Select(s => s.Id).Should().BeEquivalentTo(new[] { mine });
            }
        }

        public class DKMClass_Repository : DKMTestBase
        {
            public DKMClass_Repository() : base("DKMClassRepositoryTests" + Guid.NewGuid()) { }

            [Fact]
            public async Task GetAllByInstructor_ReturnsOwnClassesWithActiveStudentCounts()
            {
                var myClass = AddClass(_instructorId);
                AddClass(_otherInstructorId);
                AddStudent(myClass);
                AddStudent(myClass);
                AddStudent(myClass, status: DKMConstants.StudentStatus_Withdraw);

                var result = (await ClassRepository.GetAllByInstructor(_instructorId)).ToList();

                using (new AssertionScope())
                {
                    result.Should().ContainSingle();
                    result[0].Id.Should().Be(myClass);
                    result[0].StudentCount.Should().Be(2);
                }
            }

            // The class page's Student List: ticked students join, unticked students of the class leave, and nobody else changes.
            // A student is in one class per course, so joining this class keeps them in their other classes.
            [Fact]
            public async Task SetClassStudents_AddsTickedStudentsAndTakesUntickedOnesOut_LeavingEveryoneElseAlone()
            {
                var myClass = AddClass(_instructorId);
                var otherClass = AddClass(_otherInstructorId);
                var staying = AddStudent(myClass);
                var removed = AddStudent(myClass);
                var alsoInOther = AddStudent(otherClass);
                var joining = AddStudent(null, status: DKMConstants.StudentStatus_Pending);
                var notListed = AddStudent(myClass);
                var withdrawn = AddStudent(myClass, status: DKMConstants.StudentStatus_Withdraw);

                var changed = await StudentRepository.SetClassStudents(myClass,
                    new[] { staying, removed, alsoInOther, joining, withdrawn },
                    new[] { staying, alsoInOther, joining },
                    _userId);

                using (new AssertionScope())
                {
                    changed.Should().Be(3);
                    ClassesOf(staying).Should().Equal(myClass);
                    ClassesOf(removed).Should().BeEmpty();
                    ClassesOf(alsoInOther).Should().BeEquivalentTo(new[] { myClass, otherClass });
                    ClassesOf(joining).Should().Equal(myClass);
                    ClassesOf(notListed).Should().Equal(myClass);    // not in the Student List, so untouched
                    ClassesOf(withdrawn).Should().Equal(myClass);    // has left the programme, so stays in their class
                    (await StudentRepository.GetAllByClassId(myClass)).Select(s => s.Id)     // the Active ones: the attendance roster
                        .Should().BeEquivalentTo(new[] { staying, alsoInOther, notListed });
                }
            }

            [Fact]
            public async Task SetClassStudents_RefusesJoiningAnInactiveClass_AndSavesNothing()
            {
                var retired = AddClass(_instructorId, isActive: false);
                var leaving = AddStudent(retired);
                var joining = AddStudent(null);

                var act = () => StudentRepository.SetClassStudents(retired, new[] { leaving, joining }, new[] { joining }, _userId);

                await act.Should().ThrowAsync<InvalidOperationException>();
                ClassesOf(leaving).Should().Equal(retired);
            }

        }

        // The DKM students' values for its custom fields.
        public class SKMDKMProgramme_Repository : DKMTestBase
        {
            public SKMDKMProgramme_Repository() : base("SKMDKMProgrammeRepositoryTests" + Guid.NewGuid()) { }

            private SKMDKMProgrammeDTO NewProgramme(string module, string name, string code = "P1") =>
                new SKMDKMProgrammeDTO { Module = module, Code = code, Name = name, CreatedByUserId = _userId };

            private SKMDKMProgrammeCustomFieldDTO NewField(int programmeId, string name, string type = SKMDKMConstants.CustomFieldType_Text) =>
                new SKMDKMProgrammeCustomFieldDTO { ProgrammeId = programmeId, FieldName = name, FieldType = type, CreatedByUserId = _userId };

            [Fact]
            public async Task FieldWithValues_CantBeDeletedOrChangeType_ButCanBeRetired()
            {
                var student = AddStudent(null);
                var used = await ProgrammeRepository.CreateField(NewField(DKMProgrammeId(), "Badge No"));
                var unused = await ProgrammeRepository.CreateField(NewField(DKMProgrammeId(), "Locker"));
                await StudentRepository.SaveCustomFieldValues(student, new Dictionary<int, string?> { [used.Id] = "B-1001" }, _userId);

                used.FieldType = SKMDKMConstants.CustomFieldType_Number;
                var changeType = () => ProgrammeRepository.UpdateField(used);
                await changeType.Should().ThrowAsync<InvalidOperationException>();

                used.FieldType = SKMDKMConstants.CustomFieldType_Text;
                used.IsActive = false;
                await ProgrammeRepository.UpdateField(used);

                using (new AssertionScope())
                {
                    (await ProgrammeRepository.DeleteField(used.Id)).Should().Be(-1);
                    (await ProgrammeRepository.DeleteField(unused.Id)).Should().Be(1);
                    (await ProgrammeRepository.GetFields(DKMProgrammeId(), activeOnly: true)).Should().BeEmpty();
                    (await ProgrammeRepository.GetFieldsByProgrammeName(DKMConstants.Programme_DKM)).Select(f => f.Id).Should().Equal(used.Id);
                    (await StudentRepository.GetCustomFieldValues(new[] { student })).Single().Value.Should().Be("B-1001");
                }
            }

            [Fact]
            public async Task SaveCustomFieldValues_StoresEachTypeAsText_ChecksIt_AndABlankClearsTheValue()
            {
                var student = AddStudent(null);
                var induction = await ProgrammeRepository.CreateField(NewField(DKMProgrammeId(), "Induction", SKMDKMConstants.CustomFieldType_Date));
                var shoeSize = await ProgrammeRepository.CreateField(NewField(DKMProgrammeId(), "Shoe Size", SKMDKMConstants.CustomFieldType_Number));

                await StudentRepository.SaveCustomFieldValues(student, new Dictionary<int, string?>
                {
                    [induction.Id] = SKMDKMProgrammeRepository.ToStoredValue(SKMDKMConstants.CustomFieldType_Date, null, new DateTime(2026, 11, 2), null),
                    [shoeSize.Id] = SKMDKMProgrammeRepository.ToStoredValue(SKMDKMConstants.CustomFieldType_Number, null, null, 42.5)
                }, _userId);
                var notANumber = () => StudentRepository.SaveCustomFieldValues(student, new Dictionary<int, string?> { [shoeSize.Id] = "large" }, _userId);
                await notANumber.Should().ThrowAsync<InvalidOperationException>();

                var values = (await StudentRepository.GetCustomFieldValues(new[] { student })).ToDictionary(v => v.ProgrammeCustomFieldId, v => v.Value);
                using (new AssertionScope())
                {
                    values[induction.Id].Should().Be("2026-11-02");
                    values[shoeSize.Id].Should().Be("42.5");
                    SKMDKMProgrammeRepository.DisplayValue(SKMDKMConstants.CustomFieldType_Date, values[induction.Id]).Should().Be("2/11/2026");
                }

                await StudentRepository.SaveCustomFieldValues(student, new Dictionary<int, string?> { [shoeSize.Id] = " " }, _userId);
                (await StudentRepository.GetCustomFieldValues(new[] { student })).Select(v => v.ProgrammeCustomFieldId).Should().Equal(induction.Id);
            }

            // A student's values belong to the programme they were filled in for: they're kept after a change of programme,
            // but only the current programme's fields can be filled in.
            [Fact]
            public async Task SaveCustomFieldValues_OnlyTakesFieldsOfTheStudentsProgramme_AndKeepsEarlierValues()
            {
                var student = AddStudent(null);
                var badge = await ProgrammeRepository.CreateField(NewField(DKMProgrammeId(), "Badge No"));
                await StudentRepository.SaveCustomFieldValues(student, new Dictionary<int, string?> { [badge.Id] = "B-1001" }, _userId);

                await ProgrammeRepository.Create(NewProgramme(SKMDKMConstants.Module_DKM, "DKM Welding"));
                var moved = await StudentRepository.Get(student);
                moved.Programme = "DKM Welding";
                await StudentRepository.Update(moved);
                var oldProgrammeField = () => StudentRepository.SaveCustomFieldValues(student, new Dictionary<int, string?> { [badge.Id] = "B-2002" }, _userId);

                await oldProgrammeField.Should().ThrowAsync<InvalidOperationException>();
                (await StudentRepository.GetCustomFieldValues(new[] { student })).Single().Value.Should().Be("B-1001");
            }
        }

        public class DKMLeaveApplication_Repository : DKMTestBase
        {
            public DKMLeaveApplication_Repository() : base("DKMLeaveRepositoryTests" + Guid.NewGuid()) { }

            [Fact]
            public async Task Apply_CountsEachSessionAsHalfADayAndRoutesItToThatSessionsClass()
            {
                var classId = AddClass(_instructorId);
                var studentId = AddStudent(classId);
                var morning = await CreateSession(classId, ClassDay, DKMConstants.AttendanceSession_Morning);
                var afternoon = await CreateSession(classId, ClassDay, DKMConstants.AttendanceSession_Afternoon);

                var created = await ApplyOn(ClassDay.AddDays(-1), NewLeave(studentId), morning.Id, afternoon.Id);

                using (new AssertionScope())
                {
                    created.Should().HaveCount(2);
                    created.Should().OnlyContain(l => l.Days == 0.5 && l.DKMClassId == classId && l.LeaveDate == ClassDay && l.Status == DKMConstants.LeaveStatus_Pending);
                    created.Single(l => l.DKMAttendanceSessionId == morning.Id).Session.Should().Be(DKMConstants.LeaveSession_AM);
                    created.Single(l => l.DKMAttendanceSessionId == afternoon.Id).Session.Should().Be(DKMConstants.LeaveSession_PM);
                }
            }

            [Fact]
            public void CannotApplyReason_OpensThreeDaysBeforeTheClassAndClosesOneWeekAfter()
            {
                string? On(DateTime today) => DKMLeaveApplicationRepository.CannotApplyReason(ClassDay, today, null, null);

                using (new AssertionScope())
                {
                    On(ClassDay.AddDays(-4)).Should().NotBeNull();              // too early
                    On(ClassDay.AddDays(-3)).Should().BeNull();                 // window opens
                    On(ClassDay).Should().BeNull();
                    On(ClassDay.AddDays(7)).Should().BeNull();                  // last day
                    On(ClassDay.AddDays(8)).Should().NotBeNull();               // closed
                }
            }

            [Fact]
            public async Task Apply_RefusesAClassOutsideTheWindow()
            {
                var classId = AddClass(_instructorId);
                var studentId = AddStudent(classId);
                var session = await CreateSession(classId, ClassDay);

                var tooEarly = () => ApplyOn(ClassDay.AddDays(-4), NewLeave(studentId), session.Id);
                var tooLate = () => ApplyOn(ClassDay.AddDays(8), NewLeave(studentId), session.Id);

                await tooEarly.Should().ThrowAsync<InvalidOperationException>();
                await tooLate.Should().ThrowAsync<InvalidOperationException>();
            }

            [Fact]
            public async Task Apply_IsAllOrNothing()
            {
                var classId = AddClass(_instructorId);
                var studentId = AddStudent(classId);
                var open = await CreateSession(classId, ClassDay);
                var notYetOpen = await CreateSession(classId, ClassDay.AddDays(14));

                var act = () => ApplyOn(ClassDay, NewLeave(studentId), open.Id, notYetOpen.Id);

                await act.Should().ThrowAsync<InvalidOperationException>();
                (await LeaveRepository.GetAllByStudent(studentId)).Should().BeEmpty();
            }

            [Fact]
            public async Task Apply_RefusesAClassTheStudentWasMarkedPresentFor()
            {
                var classId = AddClass(_instructorId);
                var studentId = AddStudent(classId);
                var session = await CreateSession(classId, ClassDay);
                await AttendanceRepository.MarkAllUnmarkedPresent(session.Id, _userId);

                var act = () => ApplyOn(ClassDay.AddDays(1), NewLeave(studentId), session.Id);

                await act.Should().ThrowAsync<InvalidOperationException>();
            }

            [Fact]
            public async Task Apply_RefusesASecondApplicationForTheSameClass_EvenAfterARejection()
            {
                var classId = AddClass(_instructorId);
                var studentId = AddStudent(classId);
                var session = await CreateSession(classId, ClassDay);
                var first = (await ApplyOn(ClassDay, NewLeave(studentId), session.Id)).Single();
                await LeaveRepository.Decide(first.Id, approve: false, remarks: null, decidedByUserId: _userId);

                var act = () => ApplyOn(ClassDay, NewLeave(studentId), session.Id);

                await act.Should().ThrowAsync<InvalidOperationException>();
            }

            [Fact]
            public async Task Apply_RefusesInactiveStudentsOtherClassesAndMedicalLeaveWithoutAnMc()
            {
                var classId = AddClass(_instructorId);
                var active = AddStudent(classId);
                var pending = AddStudent(classId, status: DKMConstants.StudentStatus_Pending);
                var session = await CreateSession(classId, ClassDay);
                var otherClassSession = await CreateSession(AddClass(_otherInstructorId), ClassDay);

                var inactive = () => ApplyOn(ClassDay, NewLeave(pending), session.Id);
                var otherClass = () => ApplyOn(ClassDay, NewLeave(active), otherClassSession.Id);
                var noMc = () => ApplyOn(ClassDay, NewLeave(active, DKMConstants.LeaveType_Medical), session.Id);

                await inactive.Should().ThrowAsync<InvalidOperationException>();
                await otherClass.Should().ThrowAsync<InvalidOperationException>();
                await noMc.Should().ThrowAsync<InvalidOperationException>();
                (await ApplyOn(ClassDay, NewLeave(active, DKMConstants.LeaveType_Medical, "dkm_leave_1_abc.pdf"), session.Id)).Should().ContainSingle();
            }

            [Fact]
            public async Task Create_RequiresAClassSession()
            {
                var studentId = AddStudent(AddClass(_instructorId));

                var act = () => LeaveRepository.Create(NewLeave(studentId));

                await act.Should().ThrowAsync<InvalidOperationException>();
            }

            [Fact]
            public async Task Decide_RefusesASecondDecision()
            {
                var classId = AddClass(_instructorId);
                var studentId = AddStudent(classId);
                var session = await CreateSession(classId, ClassDay);
                var created = (await ApplyOn(ClassDay, NewLeave(studentId), session.Id)).Single();
                await LeaveRepository.Decide(created.Id, approve: true, remarks: null, decidedByUserId: _userId);

                var act = () => LeaveRepository.Decide(created.Id, approve: false, remarks: null, decidedByUserId: _userId);

                await act.Should().ThrowAsync<InvalidOperationException>();
            }

            [Fact]
            public async Task GetLeaveBalance_SubtractsApprovedLeave_NotPendingOrRejected()
            {
                var classId = AddClass(_instructorId);
                var studentId = AddStudent(classId, leaveQuota: 9);
                var morning = await CreateSession(classId, ClassDay, DKMConstants.AttendanceSession_Morning);
                var afternoon = await CreateSession(classId, ClassDay, DKMConstants.AttendanceSession_Afternoon);
                var lastWeek = await CreateSession(classId, ClassDay.AddDays(-7));
                var twoWeeksAgo = await CreateSession(classId, ClassDay.AddDays(-14));
                var threeWeeksAgo = await CreateSession(classId, ClassDay.AddDays(-21));
                var fullDay = await ApplyOn(ClassDay, NewLeave(studentId), morning.Id, afternoon.Id);
                var halfDay = await ApplyOn(ClassDay, NewLeave(studentId), lastWeek.Id);
                var rejected = await ApplyOn(ClassDay.AddDays(-14), NewLeave(studentId), twoWeeksAgo.Id);
                await ApplyOn(ClassDay.AddDays(-21), NewLeave(studentId), threeWeeksAgo.Id); // still pending
                foreach (var leave in fullDay.Concat(halfDay))
                {
                    await LeaveRepository.Decide(leave.Id, true, null, _userId);
                }
                await LeaveRepository.Decide(rejected.Single().Id, false, null, _userId);

                var balance = await LeaveRepository.GetLeaveBalance(studentId);

                using (new AssertionScope())
                {
                    balance.DaysTaken.Should().Be(1.5);
                    balance.DaysRemaining.Should().Be(7.5);
                }
            }

            [Fact]
            public async Task GetLeaveBalance_AlsoSubtractsAbsencesWithoutApprovedLeave()
            {
                var classId = AddClass(_instructorId);
                var studentId = AddStudent(classId, leaveQuota: 9);
                var onLeave = await CreateSession(classId, ClassDay, DKMConstants.AttendanceSession_Morning);
                var noLeave = await CreateSession(classId, ClassDay, DKMConstants.AttendanceSession_Afternoon);
                var rejectedLeave = await CreateSession(classId, ClassDay.AddDays(-7));
                var pendingLeave = await CreateSession(classId, ClassDay.AddDays(-14));
                var tooOldToApply = await CreateSession(classId, ClassDay.AddMonths(-3));
                var present = await CreateSession(classId, ClassDay.AddDays(-21));

                var approved = await ApplyOn(ClassDay, NewLeave(studentId), onLeave.Id);
                await LeaveRepository.Decide(approved.Single().Id, true, null, _userId);
                var rejected = await ApplyOn(ClassDay, NewLeave(studentId), rejectedLeave.Id);
                await LeaveRepository.Decide(rejected.Single().Id, false, null, _userId);
                await ApplyOn(ClassDay.AddDays(-14), NewLeave(studentId), pendingLeave.Id);
                foreach (var session in new[] { onLeave, noLeave, rejectedLeave, pendingLeave, tooOldToApply })
                {
                    MarkAttendance(session.Id, studentId, DKMConstants.AttendanceStatus_Absent);
                }
                MarkAttendance(present.Id, studentId, DKMConstants.AttendanceStatus_Present);

                var balance = await LeaveRepository.GetLeaveBalance(studentId);

                using (new AssertionScope())
                {
                    balance.DaysTaken.Should().Be(0.5);              // approved leave, counted once although the session is also Absent
                    balance.AbsentWithoutLeaveDays.Should().Be(2);   // no leave, rejected, pending and too old to apply: 4 x 0.5
                    balance.AbsenceDays.Should().Be(2.5);
                    balance.DaysRemaining.Should().Be(6.5);
                }
            }

            [Fact]
            public async Task GetLeaveBalance_TakesHalfADayForEveryThreeLateSessions_EachSessionCounting()
            {
                var classId = AddClass(_instructorId);
                var studentId = AddStudent(classId, leaveQuota: 9);
                for (var week = 1; week <= 3; week++)                                             // late for both sessions of 3 days: 6 lates
                {
                    foreach (var session in DKMConstants.AttendanceSessions_All)
                    {
                        MarkAttendance((await CreateSession(classId, ClassDay.AddDays(-7 * week), session)).Id, studentId, DKMConstants.AttendanceStatus_Late);
                    }
                }
                var onLeave = await CreateSession(classId, ClassDay);                             // late for a class on approved leave: counted once, as leave
                await LeaveRepository.Decide((await ApplyOn(ClassDay, NewLeave(studentId), onLeave.Id)).Single().Id, true, null, _userId);
                MarkAttendance(onLeave.Id, studentId, DKMConstants.AttendanceStatus_Late);

                var balance = await LeaveRepository.GetLeaveBalance(studentId);

                using (new AssertionScope())
                {
                    DKMConstants.LateDays(2).Should().Be(0);
                    DKMConstants.LateDays(3).Should().Be(0.5);
                    balance.LateSessions.Should().Be(6);
                    balance.LateDays.Should().Be(1);
                    balance.AbsenceDays.Should().Be(1.5);
                    balance.DaysRemaining.Should().Be(7.5);
                }
            }

            [Fact]
            public async Task GetAllByInstructor_ReturnsOnlyApplicationsFromThatInstructorsClasses()
            {
                var myClass = AddClass(_instructorId);
                var otherClass = AddClass(_otherInstructorId);
                var mine = AddStudent(myClass);
                var other = AddStudent(otherClass);
                var mySession = await CreateSession(myClass, ClassDay);
                var otherSession = await CreateSession(otherClass, ClassDay);
                var myLeave = (await ApplyOn(ClassDay, NewLeave(mine), mySession.Id)).Single();
                await ApplyOn(ClassDay, NewLeave(other), otherSession.Id);

                var result = await LeaveRepository.GetAllByInstructor(_instructorId, null);

                result.Select(l => l.Id).Should().BeEquivalentTo(new[] { myLeave.Id });
            }
        }

        public class DKMAttendance_Repository : DKMTestBase
        {
            public DKMAttendance_Repository() : base("DKMAttendanceRepositoryTests" + Guid.NewGuid()) { }

            [Fact]
            public async Task CreateFromTimetable_AddsTheNewSessionsWithTheirStudents_AndKeepsTheOnesAlreadyThere()
            {
                var classId = AddClass(_instructorId);
                AddStudent(classId);
                AddStudent(classId, DKMConstants.StudentStatus_Pending);
                var existing = await CreateSession(classId, new DateTime(2026, 11, 4), DKMConstants.AttendanceSession_Morning);
                var template = new SKMDKMTimetableTemplateDTO
                {
                    Days = new List<DayOfWeek> { DayOfWeek.Monday, DayOfWeek.Wednesday },
                    Sessions = DKMConstants.AttendanceSessions_All.ToList(),
                    StartDate = new DateTime(2026, 11, 2),
                    Ends = SKMDKMTimetableTemplateDTO.Ends_AfterSessions,
                    SessionCount = 6
                };

                var result = await SessionRepository.CreateFromTimetable(classId, template, _userId);
                var sessions = (await SessionRepository.GetAllByClassId(classId)).ToList();

                using (new AssertionScope())
                {
                    result.Created.Should().Be(5);                                                // 6 sessions, one already there
                    result.Students.Should().Be(1);
                    sessions.Should().HaveCount(6);
                    sessions.Max(s => s.SessionDate).Should().Be(new DateTime(2026, 11, 9));
                    sessions.Where(s => s.Id != existing.Id).Should().OnlyContain(s => s.TotalStudents == 1);
                }
            }

            [Fact]
            public async Task SessionCreate_AddsUnmarkedRowsForActiveStudentsOfThatClassOnly()
            {
                var classId = AddClass(_instructorId);
                var active = AddStudent(classId);
                AddStudent(classId, status: DKMConstants.StudentStatus_Withdraw);
                AddStudent(AddClass(_otherInstructorId));

                var session = await CreateSession(classId, new DateTime(2026, 10, 10));
                var rows = (await AttendanceRepository.GetAllBySessionId(session.Id)).ToList();

                using (new AssertionScope())
                {
                    rows.Select(r => r.DKMStudentId).Should().BeEquivalentTo(new[] { active });
                    rows.Should().OnlyContain(r => r.Status == null);
                }
            }

            [Fact]
            public async Task SessionCreate_RefusesADuplicateSessionAndAnInactiveClass()
            {
                var classId = AddClass(_instructorId);
                await CreateSession(classId, new DateTime(2026, 10, 10));

                var duplicate = () => CreateSession(classId, new DateTime(2026, 10, 10));
                var inactive = () => CreateSession(AddClass(_instructorId, isActive: false), new DateTime(2026, 10, 10));

                await duplicate.Should().ThrowAsync<InvalidOperationException>();
                await inactive.Should().ThrowAsync<InvalidOperationException>();
            }

            [Fact]
            public async Task SessionDelete_OnlyDeletesASessionWithNothingMarked()
            {
                var classId = AddClass(_instructorId);
                AddStudent(classId);
                var unmarked = await CreateSession(classId, new DateTime(2026, 10, 10));
                var marked = await CreateSession(classId, new DateTime(2026, 10, 17));
                await AttendanceRepository.MarkAllUnmarkedPresent(marked.Id, _userId);

                var deleted = await SessionRepository.Delete(unmarked.Id);
                var act = () => SessionRepository.Delete(marked.Id);

                deleted.Should().BeGreaterThan(0);
                await act.Should().ThrowAsync<InvalidOperationException>();
                (await SessionRepository.Get(marked.Id)).Id.Should().Be(marked.Id);
            }

            [Fact]
            public async Task MarkAllUnmarkedPresent_MarksStudentsOnApprovedLeaveAbsent()
            {
                var classId = AddClass(_instructorId);
                var present = AddStudent(classId);
                var onLeave = AddStudent(classId);
                var session = await CreateSession(classId, ClassDay, DKMConstants.AttendanceSession_Morning);
                var leave = (await ApplyOn(ClassDay.AddDays(-2), NewLeave(onLeave), session.Id)).Single();
                await LeaveRepository.Decide(leave.Id, true, null, _userId);

                var count = await AttendanceRepository.MarkAllUnmarkedPresent(session.Id, _userId);
                var rows = (await AttendanceRepository.GetAllBySessionId(session.Id)).ToList();

                using (new AssertionScope())
                {
                    count.Should().Be(2);
                    rows.Single(r => r.DKMStudentId == present).Status.Should().Be(DKMConstants.AttendanceStatus_Present);
                    rows.Single(r => r.DKMStudentId == onLeave).Status.Should().Be(DKMConstants.AttendanceStatus_Absent);
                    rows.Single(r => r.DKMStudentId == onLeave).OnApprovedLeave.Should().BeTrue();
                }
            }

            [Fact]
            public async Task SessionDelete_RefusesASessionStudentsAppliedLeaveFor()
            {
                var classId = AddClass(_instructorId);
                var studentId = AddStudent(classId);
                var session = await CreateSession(classId, ClassDay);
                await ApplyOn(ClassDay, NewLeave(studentId), session.Id);

                var act = () => SessionRepository.Delete(session.Id);

                await act.Should().ThrowAsync<InvalidOperationException>();
            }

            [Fact]
            public async Task GetAllForStudent_ShowsOwnClassSessionsAndWhichAreOpenForLeave()
            {
                var classId = AddClass(_instructorId);
                var studentId = AddStudent(classId);
                var tooOld = await CreateSession(classId, ClassDay.AddDays(-8));     // its leave closed yesterday
                var recent = await CreateSession(classId, ClassDay.AddDays(-7));     // today is its last day for leave
                var soon = await CreateSession(classId, ClassDay.AddDays(3));
                var later = await CreateSession(classId, ClassDay.AddDays(10));
                await CreateSession(AddClass(_otherInstructorId), ClassDay);   // another class: not on this timetable

                var result = (await SessionRepository.GetAllForStudent(studentId, ClassDay.AddDays(-60), ClassDay.AddDays(60), ClassDay)).ToList();

                using (new AssertionScope())
                {
                    result.Select(s => s.DKMAttendanceSessionId).Should().Equal(tooOld.Id, recent.Id, soon.Id, later.Id);
                    result.Single(s => s.DKMAttendanceSessionId == tooOld.Id).CanApplyLeave.Should().BeFalse();
                    result.Single(s => s.DKMAttendanceSessionId == recent.Id).CanApplyLeave.Should().BeTrue();
                    result.Single(s => s.DKMAttendanceSessionId == soon.Id).CanApplyLeave.Should().BeTrue();
                    result.Single(s => s.DKMAttendanceSessionId == later.Id).CanApplyLeave.Should().BeFalse();
                    result.Single(s => s.DKMAttendanceSessionId == later.Id).CannotApplyReason.Should().Contain("opens on");
                }
            }

            [Fact]
            public async Task SyncStudents_AddsOnlyStudentsMissingFromTheSession()
            {
                var classId = AddClass(_instructorId);
                AddStudent(classId);
                var session = await CreateSession(classId, new DateTime(2026, 10, 10));
                AddStudent(classId); // joined after the session was created

                var firstRun = await SessionRepository.SyncStudents(session.Id, _userId);
                var secondRun = await SessionRepository.SyncStudents(session.Id, _userId);

                using (new AssertionScope())
                {
                    firstRun.Should().Be(1);
                    secondRun.Should().Be(0);
                    (await AttendanceRepository.GetAllBySessionId(session.Id)).Should().HaveCount(2);
                }
            }

            // Student Module Attendance: each Active student of the batch in each of their classes, counting only the sessions held
            // so far; an instructor sees only their own classes.
            [Fact]
            public async Task GetStudentClassAttendance_CountsEachActiveStudentsHeldSessionsPerClass_AndAnInstructorSeesOnlyTheirClasses()
            {
                var batchId = AddBatch("ADI DKM B" + Guid.NewGuid().ToString("N")[..4]);
                var mine = AddClass(_instructorId);
                var other = AddClass(_otherInstructorId);
                var ali = AddStudent(mine);
                AddStudent(mine);                                                                 // in the class, not the batch
                using (var context = _dbContextFactoryMock.CreateDbContext())
                {
                    context.TVETEnrollments.Single(e => e.Id == ali).CompanyId = batchId;
                    context.DKMClassStudents.Add(new DKMClassStudent { DKMClassId = other, DKMStudentId = ali });
                    context.SaveChanges();
                }

                var present = await CreateSession(mine, ClassDay.AddDays(-7), DKMConstants.AttendanceSession_Morning);
                var absent = await CreateSession(mine, ClassDay.AddDays(-7), DKMConstants.AttendanceSession_Afternoon);
                await CreateSession(mine, ClassDay.AddDays(7));                                   // not held yet
                var otherSession = await CreateSession(other, ClassDay.AddDays(-7));
                MarkAttendance(present.Id, ali, DKMConstants.AttendanceStatus_Present);
                MarkAttendance(absent.Id, ali, DKMConstants.AttendanceStatus_Absent);
                MarkAttendance(otherSession.Id, ali, DKMConstants.AttendanceStatus_Late);

                var registry = (await AttendanceRepository.GetStudentClassAttendance(batchId, null, ClassDay)).ToList();
                var instructor = (await AttendanceRepository.GetStudentClassAttendance(batchId, _instructorId, ClassDay)).ToList();
                var inMine = registry.Single(r => r.ClassId == mine);

                using (new AssertionScope())
                {
                    registry.Should().OnlyContain(r => r.StudentId == ali && r.Module == SKMDKMConstants.Module_DKM);
                    registry.Select(r => r.ClassId).Should().BeEquivalentTo(new[] { mine, other });
                    instructor.Select(r => r.ClassId).Should().Equal(mine);
                    (inMine.Sessions, inMine.Present, inMine.Absent, inMine.OnLeave).Should().Be((2, 1, 1, 0));
                    inMine.PercentagePresent.Should().Be(50);
                    registry.Single(r => r.ClassId == other).PercentagePresent.Should().Be(100);   // Late counts as attended
                    (await AttendanceRepository.GetAllByStudentInClass(ali, other)).Select(a => a.DKMAttendanceSessionId).Should().Equal(otherSession.Id);
                }
            }
        }

        public class DKMWarningLetter_Repository : DKMTestBase
        {
            public DKMWarningLetter_Repository() : base("DKMWarningLetterRepositoryTests" + Guid.NewGuid()) { }

            private DKMWarningLetterDTO Letter(int studentId, string type, string? meetingRemarks = null) =>
                new DKMWarningLetterDTO { DKMStudentId = studentId, LetterType = type, MeetingRemarks = meetingRemarks, SentByUserId = _userId };

            // DKM follows the SKM Level 4 / DKM policy: no reminder; First Warning at 2 days, Second at 4, Final at 6.
            [Fact]
            public void CannotSendReason_FollowsTheDKMPolicy_FirstWarningAt2Days_SecondAt4_FinalAt6()
            {
                var none = Array.Empty<string>();
                var w1Sent = new[] { DKMConstants.WarningLetter_W1 };
                var allButFw = new[] { DKMConstants.WarningLetter_W1, DKMConstants.WarningLetter_W2 };

                using (new AssertionScope())
                {
                    DKMWarningLetterRepository.CannotSendReason(DKMConstants.WarningLetter_W1, 1.5, none).Should().NotBeNull();   // below 2 days
                    DKMWarningLetterRepository.CannotSendReason(DKMConstants.WarningLetter_W1, 2, none).Should().BeNull();
                    DKMWarningLetterRepository.CannotSendReason(DKMConstants.WarningLetter_W2, 5, none).Should().NotBeNull();     // W1 not sent yet
                    DKMWarningLetterRepository.CannotSendReason(DKMConstants.WarningLetter_W2, 3.5, w1Sent).Should().NotBeNull(); // below 4 days
                    DKMWarningLetterRepository.CannotSendReason(DKMConstants.WarningLetter_W2, 4, w1Sent).Should().BeNull();
                    DKMWarningLetterRepository.CannotSendReason(DKMConstants.WarningLetter_W1, 9, w1Sent).Should().NotBeNull();   // already sent
                    DKMWarningLetterRepository.CannotSendReason(DKMConstants.WarningLetter_FW, 5.5, allButFw).Should().NotBeNull(); // below 6 days
                    DKMWarningLetterRepository.CannotSendReason(DKMConstants.WarningLetter_FW, 6, allButFw).Should().BeNull();
                    DKMWarningLetterRepository.CannotSendReason("R1", 9, none).Should().NotBeNull();                               // no reminder in DKM
                    DKMWarningLetterRepository.NextLetterType(none).Should().Be(DKMConstants.WarningLetter_W1);
                    DKMWarningLetterRepository.NextLetterType(allButFw).Should().Be(DKMConstants.WarningLetter_FW);
                    DKMWarningLetterRepository.NextLetterType(allButFw.Append(DKMConstants.WarningLetter_FW)).Should().BeNull();
                }
            }

            [Fact]
            public async Task GetAbsenceSummary_CountsAbsentSessionsAsHalfDaysButNotLeaveLateOrUnmarked()
            {
                var classId = AddClass(_instructorId);
                var studentId = AddStudent(classId);
                await AddAbsentSessions(classId, studentId, 6);                                   // 3 days
                var excused = await CreateSession(classId, ClassDay, DKMConstants.AttendanceSession_Morning);
                var leave = (await ApplyOn(ClassDay, NewLeave(studentId), excused.Id)).Single();
                await LeaveRepository.Decide(leave.Id, true, null, _userId);
                MarkAttendance(excused.Id, studentId, DKMConstants.AttendanceStatus_Absent);      // absent, but on approved leave
                var late = await CreateSession(classId, ClassDay, DKMConstants.AttendanceSession_Afternoon);
                MarkAttendance(late.Id, studentId, DKMConstants.AttendanceStatus_Late);
                await CreateSession(classId, ClassDay.AddDays(7));                                // not marked yet

                var summary = await WarningLetterRepository.GetAbsenceSummary(studentId);

                using (new AssertionScope())
                {
                    summary.UnexcusedAbsences.Should().HaveCount(6);
                    summary.ExcusedSessions.Should().Be(1);
                    summary.AbsenceDays.Should().Be(3);
                    summary.NextLetterType.Should().Be(DKMConstants.WarningLetter_W1);
                    summary.NextLetterDue.Should().BeTrue();
                }
            }

            // Lateness takes leave (GetLeaveBalance) but isn't absence without leave, so the DKM letters don't count it.
            [Fact]
            public async Task LatenessUsesUpLeave_ButDoesntCountTowardsTheLetters()
            {
                var classId = AddClass(_instructorId);
                var studentId = AddStudent(classId);
                for (var week = 1; week <= 6; week++)                                             // 6 late sessions: 1 day of leave
                {
                    MarkAttendance((await CreateSession(classId, ClassDay.AddDays(-7 * week))).Id, studentId, DKMConstants.AttendanceStatus_Late);
                }

                var summary = await WarningLetterRepository.GetAbsenceSummary(studentId);
                var balance = await LeaveRepository.GetLeaveBalance(studentId);

                using (new AssertionScope())
                {
                    balance.LateDays.Should().Be(1);
                    summary.AbsenceDays.Should().Be(0);
                    summary.NextLetterDue.Should().BeFalse();
                }
            }

            [Fact]
            public async Task Create_RecordsTheLetterAndRefusesItBelowTheThresholdOutOfOrderOrTwice()
            {
                var classId = AddClass(_instructorId);
                var studentId = AddStudent(classId);
                await AddAbsentSessions(classId, studentId, 3);                                   // 1.5 days

                var tooEarly = () => WarningLetterRepository.Create(Letter(studentId, DKMConstants.WarningLetter_W1));
                await tooEarly.Should().ThrowAsync<InvalidOperationException>();

                var extra = await CreateSession(classId, ClassDay.AddDays(-50));
                MarkAttendance(extra.Id, studentId, DKMConstants.AttendanceStatus_Absent);       // 2 days
                var outOfOrder = () => WarningLetterRepository.Create(Letter(studentId, DKMConstants.WarningLetter_W2));
                await outOfOrder.Should().ThrowAsync<InvalidOperationException>();

                var w1 = await WarningLetterRepository.Create(Letter(studentId, DKMConstants.WarningLetter_W1));
                var twice = () => WarningLetterRepository.Create(Letter(studentId, DKMConstants.WarningLetter_W1));

                using (new AssertionScope())
                {
                    w1.Id.Should().NotBe(0);
                    w1.AbsenceDaysAtSend.Should().Be(2);
                    w1.DKMClassId.Should().Be(classId);
                }
                await twice.Should().ThrowAsync<InvalidOperationException>();
                (await WarningLetterRepository.GetAbsenceSummary(studentId)).NextLetterType.Should().Be(DKMConstants.WarningLetter_W2);
            }

            [Fact]
            public async Task Create_TheFinalWarningNeedsNoMeeting_ButKeepsOneWhenGiven()
            {
                // One class each: AddAbsentSessions creates the class's sessions.
                var withoutMeetingClass = AddClass(_instructorId);
                var withMeetingClass = AddClass(_instructorId);
                var withoutMeeting = AddStudent(withoutMeetingClass);
                var withMeeting = AddStudent(withMeetingClass);
                await AddAbsentSessions(withoutMeetingClass, withoutMeeting, 12);                // 6 days
                await AddAbsentSessions(withMeetingClass, withMeeting, 12);
                foreach (var studentId in new[] { withoutMeeting, withMeeting })
                {
                    await WarningLetterRepository.Create(Letter(studentId, DKMConstants.WarningLetter_W1));
                    await WarningLetterRepository.Create(Letter(studentId, DKMConstants.WarningLetter_W2));
                }

                var plain = await WarningLetterRepository.Create(Letter(withoutMeeting, DKMConstants.WarningLetter_FW));
                var meeting = await WarningLetterRepository.Create(Letter(withMeeting, DKMConstants.WarningLetter_FW, "A meeting will be held with the registry."));

                using (new AssertionScope())
                {
                    plain.Id.Should().NotBe(0);
                    plain.MeetingRemarks.Should().BeNull();
                    meeting.MeetingRemarks.Should().Be("A meeting will be held with the registry.");
                }
            }
            [Fact]
            public async Task GetAbsenceSummaries_ForAnInstructorOnlyShowsTheirActiveStudents()
            {
                var myClass = AddClass(_instructorId);
                var mine = AddStudent(myClass);
                AddStudent(myClass, status: DKMConstants.StudentStatus_Withdraw);
                AddStudent(AddClass(_otherInstructorId));

                var result = await WarningLetterRepository.GetAbsenceSummaries(_instructorId);

                result.Select(s => s.DKMStudentId).Should().BeEquivalentTo(new[] { mine });
            }

            [Fact]
            public async Task BuiltInLetter_RendersAPdfWithThePlaceholders()
            {
                var classId = AddClass(_instructorId);
                var studentId = AddStudent(classId);
                await AddAbsentSessions(classId, studentId, 20);
                var summary = await WarningLetterRepository.GetAbsenceSummary(studentId);
                var service = new CMS_Business.Services.DKMWarningLetterPdfService(Mock.Of<IDocumentTemplateRepository>(), Mock.Of<CMS_Business.Services.IGoogleWorkspaceService>());

                var placeholders = service.BuildPlaceholders(summary, DKMConstants.WarningLetter_FW, ClassDay, "Instructor Name",
                                                             "A meeting will be held.", ClassDay.AddDays(3).AddHours(10), "Room 1");
                var pdf = CMS_Business.Services.SKMWarningLetterPdfService.BuildDefaultLetterPdf(CMS_Business.Services.AttendanceLetterStyle.DKM, DKMConstants.WarningLetter_FW, placeholders, logoPath: null);

                using (new AssertionScope())
                {
                    placeholders["AbsenceDays"].Should().Be("10");
                    placeholders["MeetingVenue"].Should().Be("Room 1");
                    placeholders["FinalWarningConsequence"].Should().Be(DKMConstants.FinalWarningConsequence);
                    placeholders.Should().NotContainKey("ReminderDate");
                    System.Text.Encoding.ASCII.GetString(pdf, 0, 4).Should().Be("%PDF");
                }
            }
        }

        public class DKMRegistration_Repository : DKMTestBase
        {
            public DKMRegistration_Repository() : base("DKMRegistrationRepositoryTests" + Guid.NewGuid()) { }

            private const string LoginEmail = "dkm_ali@vitrox.edu.my";

            // A form with everything RegistrationProblems requires.
            private static DKMStudentDTO CompleteForm() => new DKMStudentDTO
            {
                PhotoFileName = "photo.jpg",
                ICCopyFileName = "ic.pdf",
                Name = "Ali bin Abu",
                NRIC = "050101-07-0001",
                DateOfBirth = new DateTime(2005, 1, 1),
                Mobile = "0123456789",
                Gender = "Male",
                Address = "1 Jalan Satu",
                EmergencyName = "Abu bin Bakar",
                EmergencyRelationship = "Father",
                EmergencyMobile = "0198765432",
                HasHealthCondition = false,
                Sponsorship = DKMConstants.Sponsorship_Company,
                DeclarationAccepted = true,
                Qualifications = new List<DKMStudentQualificationDTO> { new() { SchoolName = "SMK Satu", Exam = "SPM", Year = 2022 } },
                Siblings = new List<DKMStudentSiblingDTO> { new() { Name = "Siti", Age = 12 } },
                // Never taken from the student:
                Status = DKMConstants.StudentStatus_Active,
                StudentNumber = "HACK001",
                LeaveQuota = 60
            };

            [Fact]
            public async Task SubmitRegistration_CreatesAPendingDKMRecordForTheLoginEmail_WithItsRows()
            {
                var saved = await StudentRepository.SubmitRegistration(CompleteForm(), LoginEmail, _userId);

                using (new AssertionScope())
                {
                    saved.Id.Should().NotBe(0);
                    saved.EduEmail.Should().Be(LoginEmail);
                    saved.Programme.Should().Be(DKMConstants.Programme_DKM);
                    saved.Status.Should().Be(DKMConstants.StudentStatus_Pending);
                    saved.StudentNumber.Should().BeNull();
                    saved.LeaveQuota.Should().Be(DKMConstants.DefaultLeaveQuota);
                    saved.RegistrationSubmittedDate.Should().NotBeNull();
                    saved.DeclarationDate.Should().NotBeNull();
                    saved.Qualifications.Select(q => q.SchoolName).Should().Equal("SMK SATU");   // typed text is stored in capitals
                    saved.Siblings.Select(s => s.Name).Should().Equal("SITI");
                }
            }

            [Fact]
            public async Task SubmitRegistration_RefusesAnIncompleteForm()
            {
                var form = CompleteForm();
                form.ICCopyFileName = null;
                form.DeclarationAccepted = false;

                var act = () => StudentRepository.SubmitRegistration(form, LoginEmail, _userId);

                (await act.Should().ThrowAsync<InvalidOperationException>())
                    .Which.Message.Should().Contain("IC").And.Contain("declaration");
            }

            [Fact]
            public void RegistrationProblems_AsksForThePaymentAndHealthFollowUps()
            {
                var partial = CompleteForm();
                partial.Sponsorship = DKMConstants.Sponsorship_Partial;
                var selfPay = CompleteForm();
                selfPay.Sponsorship = DKMConstants.Sponsorship_SelfPay;
                var health = CompleteForm();
                health.HasHealthCondition = true;

                using (new AssertionScope())
                {
                    DKMStudentRepository.RegistrationProblems(CompleteForm()).Should().BeEmpty();
                    DKMStudentRepository.RegistrationProblems(partial).Should().ContainSingle(p => p.Contains("sponsored amount"));
                    DKMStudentRepository.RegistrationProblems(selfPay).Should().ContainSingle(p => p.Contains("financial assistance"));
                    DKMStudentRepository.RegistrationProblems(health).Should().ContainSingle(p => p.Contains("health condition"));
                }
            }

            [Fact]
            public async Task SubmitRegistration_AfterARejection_GoesBackToPending_ClearsTheReason_AndReplacesTheRows()
            {
                var first = await StudentRepository.SubmitRegistration(CompleteForm(), LoginEmail, _userId);
                await StudentRepository.DecideRegistration(first.Id, false, new DKMStudentDTO { StatusRemarks = "Wrong IC copy", LeaveQuota = 9 }, _userId);

                var corrected = CompleteForm();
                corrected.Qualifications = new List<DKMStudentQualificationDTO> { new() { SchoolName = "SMK Dua" } };
                corrected.Siblings = new List<DKMStudentSiblingDTO>();
                var resubmitted = await StudentRepository.SubmitRegistration(corrected, LoginEmail.ToUpper(), _userId);

                using (new AssertionScope())
                {
                    resubmitted.Id.Should().Be(first.Id);   // the same record, found by login email whatever its case
                    resubmitted.Status.Should().Be(DKMConstants.StudentStatus_Pending);
                    resubmitted.StatusRemarks.Should().BeNull();
                    resubmitted.Qualifications.Select(q => q.SchoolName).Should().Equal("SMK DUA");
                    resubmitted.Siblings.Should().BeEmpty();
                }
            }

            [Fact]
            public async Task SubmitRegistration_StoresTypedTextInCapitals_ButNotEmailsChoicesOrFiles()
            {
                var form = CompleteForm();
                form.PersonalEmail = "Ali.Abu@Gmail.com";
                form.EmergencyEmail = "Abu.Bakar@Example.com";

                var saved = await StudentRepository.SubmitRegistration(form, LoginEmail, _userId);

                using (new AssertionScope())
                {
                    saved.Name.Should().Be(form.Name.ToUpperInvariant());
                    saved.Address.Should().Be(form.Address!.ToUpperInvariant());
                    saved.PersonalEmail.Should().Be("Ali.Abu@Gmail.com");
                    saved.EmergencyEmail.Should().Be("Abu.Bakar@Example.com");
                    saved.EduEmail.Should().Be(LoginEmail);
                    saved.Gender.Should().Be(form.Gender);
                    saved.EmergencyRelationship.Should().Be(form.EmergencyRelationship);
                    saved.PhotoFileName.Should().Be(form.PhotoFileName);
                }
            }

            [Fact]
            public async Task SubmitRegistration_RefusesOnceTheRegistrationIsApproved()
            {
                var first = await StudentRepository.SubmitRegistration(CompleteForm(), LoginEmail, _userId);
                await StudentRepository.DecideRegistration(first.Id, true, new DKMStudentDTO { LeaveQuota = 9 }, _userId);

                var act = () => StudentRepository.SubmitRegistration(CompleteForm(), LoginEmail, _userId);

                await act.Should().ThrowAsync<InvalidOperationException>();
            }

            [Fact]
            public async Task DecideRegistration_ApprovalMakesTheStudentActive_WithOfficeUseIntakeAndNumber()
            {
                var batchId = AddBatch("ADI DKM B3");
                var first = await StudentRepository.SubmitRegistration(CompleteForm(), LoginEmail, _userId);

                var approved = await StudentRepository.DecideRegistration(first.Id, true, new DKMStudentDTO
                {
                    StudentNumber = "DKM2026001",
                    BatchId = batchId,
                    LeaveQuota = 7,
                    CounselledBy = "Encik Rahman",
                    ReceiptNo = "R-100"
                }, _userId);

                using (new AssertionScope())
                {
                    approved.Status.Should().Be(DKMConstants.StudentStatus_Active);
                    approved.ApprovedByUserId.Should().Be(_userId);
                    approved.ApprovedDate.Should().NotBeNull();
                    approved.StudentNumber.Should().Be("DKM2026001");
                    approved.BatchId.Should().Be(batchId);
                    approved.LeaveQuota.Should().Be(7);
                    approved.CounselledBy.Should().Be("Encik Rahman");
                    approved.ReceiptNo.Should().Be("R-100");
                }
            }

            [Fact]
            public async Task DecideRegistration_RejectionNeedsAReason_AndADecisionIsNeverOverwritten()
            {
                var first = await StudentRepository.SubmitRegistration(CompleteForm(), LoginEmail, _userId);

                var noReason = () => StudentRepository.DecideRegistration(first.Id, false, new DKMStudentDTO { LeaveQuota = 9 }, _userId);
                await noReason.Should().ThrowAsync<InvalidOperationException>();

                await StudentRepository.DecideRegistration(first.Id, true, new DKMStudentDTO { LeaveQuota = 9 }, _userId);
                var again = () => StudentRepository.DecideRegistration(first.Id, false, new DKMStudentDTO { StatusRemarks = "Too late", LeaveQuota = 9 }, _userId);
                await again.Should().ThrowAsync<InvalidOperationException>();
            }

            [Fact]
            public async Task GetAllRegistrations_ListsSubmittedFormsOnly_WaitingOnesFirst_AndFiltersByStatus()
            {
                AddStudent(null, status: DKMConstants.StudentStatus_Pending);   // created by the registry, no form
                var approved = await StudentRepository.SubmitRegistration(CompleteForm(), "dkm_approved@vitrox.edu.my", _userId);
                await StudentRepository.DecideRegistration(approved.Id, true, new DKMStudentDTO { LeaveQuota = 9 }, _userId);
                var waitingFirst = await StudentRepository.SubmitRegistration(CompleteForm(), "dkm_first@vitrox.edu.my", _userId);
                var waitingSecond = await StudentRepository.SubmitRegistration(CompleteForm(), "dkm_second@vitrox.edu.my", _userId);

                var all = (await StudentRepository.GetAllRegistrations(null)).ToList();
                var waiting = (await StudentRepository.GetAllRegistrations(DKMConstants.StudentStatus_Pending)).ToList();

                using (new AssertionScope())
                {
                    all.Select(s => s.Id).Should().Equal(waitingFirst.Id, waitingSecond.Id, approved.Id);
                    waiting.Select(s => s.Id).Should().Equal(waitingFirst.Id, waitingSecond.Id);
                }
            }

            [Fact]
            public async Task CountPendingRegistrations_CountsOnlySubmittedFormsAwaitingADecision()
            {
                AddStudent(null, status: DKMConstants.StudentStatus_Pending);   // created by the registry, no form
                await StudentRepository.SubmitRegistration(CompleteForm(), LoginEmail, _userId);
                var decided = await StudentRepository.SubmitRegistration(CompleteForm(), "dkm_other@vitrox.edu.my", _userId);
                await StudentRepository.DecideRegistration(decided.Id, true, new DKMStudentDTO { LeaveQuota = 9 }, _userId);

                (await StudentRepository.CountPendingRegistrations()).Should().Be(1);
            }
        }

        public class DKMImport_Repository : DKMTestBase
        {
            private const string ImportIntake = "ADI DKM B6";
            private const string OtherIntake = "ADI DKM B7";
            private readonly int _importBatchId;
            private readonly int _otherBatchId;

            // The intakes the rows' Intake column names (a row's intake must be an active batch of its DKM programme).
            public DKMImport_Repository() : base("DKMImportRepositoryTests" + Guid.NewGuid())
            {
                _importBatchId = AddBatch(ImportIntake);
                _otherBatchId = AddBatch(OtherIntake);
            }

            // Ticked columns for Update Existing.
            private static readonly string[] NoFields = Array.Empty<string>();
            private static readonly string[] ProgrammeNames = { DKMConstants.Programme_DKM };
            private static readonly string[] BadgeOnly = { nameof(DKMStudentImportRowDTO.StudentBadge) };
            private static readonly string[] StatusOnly = { nameof(DKMStudentImportRowDTO.Status) };
            private static readonly string[] BadgeAndStatus = { nameof(DKMStudentImportRowDTO.StudentBadge), nameof(DKMStudentImportRowDTO.Status) };
            private static readonly string[] AllFields = DKMStudentImportRowDTO.UpdatableColumns.Select(c => c.Field).ToArray();

            // A row with everything Create New requires.
            private static DKMStudentImportRowDTO Row(int rowNumber, string studentId, string eduEmail, string nric) => new DKMStudentImportRowDTO
            {
                RowNumber = rowNumber,
                Name = "Student " + studentId,
                NRIC = nric,
                Mobile = "0123456789",
                EduEmail = eduEmail,
                BatchName = ImportIntake,
                Programme = DKMConstants.Programme_DKM,
                StudentNumber = studentId
            };

            private int AddImportedStudent(string studentNumber, string eduEmail, string nric, string status = DKMConstants.StudentStatus_Active, DateTime? registrationSubmittedDate = null)
            {
                using var context = _dbContextFactoryMock.CreateDbContext();
                var obj = new TVETEnrollment
                {
                    ProgrammeId = DKMProgrammeId(),
                    EduEmail = eduEmail,
                    StudentNumber = studentNumber,
                    Status = status,
                    RegistrationSubmittedDate = registrationSubmittedDate
                };
                var person = new TVETStudent { Name = "Existing " + studentNumber, NRIC = nric, Mobile = "0123456789" };
                person.Enrollments.Add(obj);
                context.TVETStudents.Add(person);
                context.SaveChanges();
                return obj.Id;
            }

            // Batch names carry their year since 2026-10-28; a name without it (an older file) is read while only one year has it.
            [Fact]
            public async Task ImportNew_ReadsABatchNameWithoutItsYear_WhileOnlyOneYearHasIt()
            {
                var batchId = AddBatch("ADI DKM B3/26");
                AddBatch("ADI DKM B4/26");
                AddBatch("ADI DKM B4/27");
                var withoutYear = Row(2, "A1", "dkm_a1@vitrox.edu.my", "050101071001");
                withoutYear.BatchName = "adi dkm b3";
                var inTwoYears = Row(3, "A2", "dkm_a2@vitrox.edu.my", "050101071002");
                inTwoYears.BatchName = "ADI DKM B4";

                var result = await StudentRepository.CheckImport(new List<DKMStudentImportRowDTO> { withoutYear, inTwoYears }, false, NoFields);

                using (new AssertionScope())
                {
                    result[0].Problems.Should().BeEmpty();
                    result[0].BatchName.Should().Be("ADI DKM B3/26");
                    result[1].Problems.Should().ContainSingle().Which.Should().Be("Batch \"ADI DKM B4\" is in more than one year. Write it with its year: ADI DKM B4/26 or ADI DKM B4/27.");
                }
                var row = Row(2, "A1", "dkm_a1@vitrox.edu.my", "050101071001");
                row.BatchName = "ADI DKM B3";
                (await StudentRepository.ImportNew(new List<DKMStudentImportRowDTO> { row }, _userId)).Should().Be(1);
                using var check = _dbContextFactoryMock.CreateDbContext();
                check.TVETEnrollments.Single().CompanyId.Should().Be(batchId);
            }

            [Fact]
            public async Task CheckImport_TidiesTheValuesTheWayTVETsImportDoes()
            {
                var row = Row(2, " A260001 ", " dkm_ali@vitrox.edu.my ", "50101070123");   // an IC typed as a number lost its 0
                row.Mobile = "123456789";
                row.EmergencyMobile = "+60198765432";
                row.Gender = "L";
                row.Status = "active";
                row.Programme = DKMConstants.Programme_DKM.ToUpper();
                row.Race = "  ";

                var result = (await StudentRepository.CheckImport(new List<DKMStudentImportRowDTO> { row }, false, NoFields)).Single();

                using (new AssertionScope())
                {
                    result.Problems.Should().BeEmpty();
                    result.StudentNumber.Should().Be("A260001");
                    result.EduEmail.Should().Be("dkm_ali@vitrox.edu.my");
                    result.NRIC.Should().Be("050101070123");
                    result.Mobile.Should().Be("0123456789");
                    result.EmergencyMobile.Should().Be("+60198765432");
                    result.Gender.Should().Be(DKMConstants.Gender_Male);
                    result.Status.Should().Be(DKMConstants.StudentStatus_Active);
                    result.Programme.Should().Be(DKMConstants.Programme_DKM);
                    result.Race.Should().BeNull();
                }
            }

            [Fact]
            public void ImportRowProblems_CreateNewNeedsTheStarredColumnsAndAnEduLoginEmail()
            {
                var empty = new DKMStudentImportRowDTO { RowNumber = 2 };
                var wrong = Row(3, "A1", "ali@gmail.com", "050101070123");
                wrong.Programme = "Diploma in Something";
                wrong.Gender = "X";
                wrong.Status = "Expelled";
                wrong.StudentBadge = "975060996";   // a badge typed as a number lost its leading 0

                var emptyProblems = DKMStudentRepository.ImportRowProblems(empty, false, NoFields, ProgrammeNames);
                var wrongProblems = DKMStudentRepository.ImportRowProblems(wrong, false, NoFields, ProgrammeNames);

                using (new AssertionScope())
                {
                    emptyProblems.Should().HaveCount(7);
                    emptyProblems.Should().Contain(p => p.Contains("Student ID")).And.Contain(p => p.Contains("Login Email")).And.Contain(p => p.Contains("Batch is required"));
                    wrongProblems.Should().HaveCount(5);
                    wrongProblems.Should().Contain(p => p.Contains("@vitrox.edu.my"))
                        .And.Contain(p => p.Contains("Programme must be"))
                        .And.Contain(p => p.Contains("Gender must be"))
                        .And.Contain(p => p.Contains("Status must be"))
                        .And.Contain(p => p.Contains("Student Badge") && p.Contains("dropped the 0"));
                }
            }

            [Fact]
            public void ImportRowProblems_UpdateExistingOnlyNeedsTheStudentIdAndChecksTheTickedFields()
            {
                var row = new DKMStudentImportRowDTO { RowNumber = 2, StudentNumber = "A1", StudentBadge = "123", Status = "Expelled" };

                using (new AssertionScope())
                {
                    DKMStudentRepository.ImportRowProblems(row, true, BadgeAndStatus, ProgrammeNames).Should().HaveCount(2);
                    DKMStudentRepository.ImportRowProblems(row, true, StatusOnly, ProgrammeNames).Should().ContainSingle(p => p.Contains("Status"));
                    DKMStudentRepository.ImportRowProblems(row, true, BadgeOnly, ProgrammeNames).Should().ContainSingle(p => p.Contains("Student Badge"));
                    DKMStudentRepository.ImportRowProblems(new DKMStudentImportRowDTO { RowNumber = 3 }, true, BadgeAndStatus, ProgrammeNames)
                        .Should().ContainSingle(p => p.Contains("Student ID"));
                }
            }

            [Fact]
            public async Task CheckImport_CreateNewRefusesStudentsAlreadyInTheModuleOrTwiceInTheFile()
            {
                AddImportedStudent("A100", "dkm_old@vitrox.edu.my", "050101-07-0100");
                var rows = new List<DKMStudentImportRowDTO>
                {
                    Row(2, "a100 ", "dkm_new2@vitrox.edu.my", "050101070002"),   // Student ID taken, whatever its case
                    Row(3, "A101", "DKM_OLD@vitrox.edu.my", "050101070003"),     // login email taken
                    Row(4, "A102", "dkm_new4@vitrox.edu.my", "050101070100"),    // IC taken, ignoring dashes
                    Row(5, "A103", "dkm_twice@vitrox.edu.my", "050101070005"),
                    Row(6, "A103", "dkm_twice@vitrox.edu.my", "050101070006"),   // the same Student ID and email as row 5
                    Row(7, "A104", "dkm_ok@vitrox.edu.my", "050101070007"),
                };

                var result = (await StudentRepository.CheckImport(rows, false, NoFields)).ToDictionary(r => r.RowNumber);

                using (new AssertionScope())
                {
                    result[2].Problems.Should().ContainSingle().Which.Should().Contain("Student ID");
                    result[3].Problems.Should().ContainSingle().Which.Should().Contain("login email");
                    result[4].Problems.Should().ContainSingle().Which.Should().Contain("IC number");
                    result[5].Problems.Should().HaveCount(2).And.OnlyContain(p => p.Contains("rows 5, 6"));
                    result[6].Problems.Should().HaveCount(2);
                    result[7].Problems.Should().BeEmpty();
                }
            }

            [Fact]
            public async Task ImportNew_AddsEveryRowAsAnActiveApprovedStudentUnlessAStatusIsGiven()
            {
                var active = Row(2, "A200", "dkm_a@vitrox.edu.my", "050101070200");
                active.StudentBadge = "0975060996";
                active.Gender = "P";
                var pending = Row(3, "A201", "dkm_b@vitrox.edu.my", "050101070201");
                pending.Status = DKMConstants.StudentStatus_Pending;

                var count = await StudentRepository.ImportNew(new List<DKMStudentImportRowDTO> { active, pending }, _userId);

                var all = (await StudentRepository.GetAll()).ToDictionary(s => s.StudentNumber!);
                using (new AssertionScope())
                {
                    count.Should().Be(2);
                    all["A200"].Status.Should().Be(DKMConstants.StudentStatus_Active);
                    all["A200"].ApprovedByUserId.Should().Be(_userId);
                    all["A200"].ApprovedDate.Should().NotBeNull();
                    all["A200"].StudentBadge.Should().Be("0975060996");
                    all["A200"].Gender.Should().Be(DKMConstants.Gender_Female);
                    all["A200"].EduEmail.Should().Be("dkm_a@vitrox.edu.my");
                    all["A200"].BatchId.Should().Be(_importBatchId);
                    all["A200"].LeaveQuota.Should().Be(DKMConstants.DefaultLeaveQuota);
                    all["A200"].CreatedByUserId.Should().Be(_userId);
                    all["A201"].Status.Should().Be(DKMConstants.StudentStatus_Pending);
                    all["A201"].ApprovedDate.Should().BeNull();
                }
            }

            [Fact]
            public async Task ImportNew_IsAllOrNothing()
            {
                var rows = new List<DKMStudentImportRowDTO>
                {
                    Row(2, "A300", "dkm_c@vitrox.edu.my", "050101070300"),
                    Row(3, "A301", "c@gmail.com", "050101070301")
                };

                var act = () => StudentRepository.ImportNew(rows, _userId);

                await act.Should().ThrowAsync<InvalidOperationException>().WithMessage("1 row(s) have problems*");
                (await StudentRepository.GetAll()).Should().BeEmpty();
                rows[1].Problems.Should().NotBeEmpty();   // for the page to show
            }

            [Fact]
            public async Task ImportUpdate_ChangesOnlyTheTickedFields_AndABlankCellLeavesAFieldAsItIs()
            {
                var first = AddImportedStudent("A400", "dkm_d@vitrox.edu.my", "050101070400", status: DKMConstants.StudentStatus_Withdraw);
                var second = AddImportedStudent("A401", "dkm_e@vitrox.edu.my", "050101070401");
                using (var context = _dbContextFactoryMock.CreateDbContext())
                {
                    context.TVETEnrollments.Single(s => s.Id == second).StudentBadge = "1111111111";
                    context.SaveChanges();
                }
                var rows = new List<DKMStudentImportRowDTO>
                {
                    new() { RowNumber = 2, StudentNumber = " a400 ", StudentBadge = "0975060996", Status = "active" },
                    new() { RowNumber = 3, StudentNumber = "A401", Status = DKMConstants.StudentStatus_Graduated },   // blank badge
                };

                var updated = await StudentRepository.ImportUpdate(rows, BadgeOnly, _userId);
                var afterBadgeOnly = await StudentRepository.Get(first);
                await StudentRepository.ImportUpdate(rows, BadgeAndStatus, _userId);
                var a400 = await StudentRepository.Get(first);
                var a401 = await StudentRepository.Get(second);

                using (new AssertionScope())
                {
                    updated.Should().Be(2);
                    afterBadgeOnly.StudentBadge.Should().Be("0975060996");
                    afterBadgeOnly.Status.Should().Be(DKMConstants.StudentStatus_Withdraw);   // Status wasn't ticked
                    a400.Status.Should().Be(DKMConstants.StudentStatus_Active);
                    a400.ApprovedByUserId.Should().Be(_userId);                               // the first time Active is the approval
                    a400.UpdatedByUserId.Should().Be(_userId);
                    a401.StudentBadge.Should().Be("1111111111");                              // blank cell: unchanged
                    a401.Status.Should().Be(DKMConstants.StudentStatus_Graduated);
                }
            }

            [Fact]
            public async Task CheckImport_UpdateExistingNeedsExactlyOneMatch_AndLeavesWaitingRegistrationFormsToTheRegistry()
            {
                AddImportedStudent("A500", "dkm_f@vitrox.edu.my", "050101070500");
                AddImportedStudent("A501", "dkm_g@vitrox.edu.my", "050101070501");
                AddImportedStudent("A501", "dkm_h@vitrox.edu.my", "050101070502");
                AddImportedStudent("A502", "dkm_i@vitrox.edu.my", "050101070503", status: DKMConstants.StudentStatus_Pending, registrationSubmittedDate: DateTime.Today);
                var rows = new List<DKMStudentImportRowDTO>
                {
                    new() { RowNumber = 2, StudentNumber = "A999", Status = DKMConstants.StudentStatus_Active },
                    new() { RowNumber = 3, StudentNumber = "A501", Status = DKMConstants.StudentStatus_Active },
                    new() { RowNumber = 4, StudentNumber = "A502", Status = DKMConstants.StudentStatus_Active },
                    new() { RowNumber = 5, StudentNumber = "A500", Status = DKMConstants.StudentStatus_Graduated },
                };

                var problems = (await StudentRepository.CheckImport(rows, true, BadgeAndStatus)).ToDictionary(r => r.RowNumber, r => r.Problems);
                var badgeOnly = (await StudentRepository.CheckImport(rows, true, BadgeOnly)).ToDictionary(r => r.RowNumber, r => r.Problems);

                using (new AssertionScope())
                {
                    problems[2].Should().ContainSingle().Which.Should().Contain("No DKM student");
                    problems[3].Should().ContainSingle().Which.Should().Contain("2 DKM students");
                    problems[4].Should().ContainSingle().Which.Should().Contain("Registration Forms");
                    problems[5].Should().BeEmpty();
                    badgeOnly[4].Should().BeEmpty();   // its status isn't being changed
                }
            }

            [Fact]
            public async Task Update_SavesABlankBadgeAsNone_AndRefusesAShortOne()
            {
                var id = AddImportedStudent("A600", "dkm_j@vitrox.edu.my", "050101070600");
                var dto = await StudentRepository.Get(id);
                dto.StudentBadge = "   ";
                var blank = await StudentRepository.Update(dto);
                dto.StudentBadge = "12345";

                var act = () => StudentRepository.Update(dto);

                blank.StudentBadge.Should().BeNull();
                await act.Should().ThrowAsync<InvalidOperationException>();
            }

            [Fact]
            public async Task ImportUpdate_CanChangeEveryColumnButTheStudentId()
            {
                var id = AddImportedStudent("A700", "dkm_k@vitrox.edu.my", "050101070700", status: DKMConstants.StudentStatus_Pending);
                var row = new DKMStudentImportRowDTO
                {
                    RowNumber = 2,
                    StudentNumber = "A700",
                    Name = "New Name",
                    NRIC = "050101070799",
                    Mobile = "0111111111",
                    PersonalEmail = "new@gmail.com",
                    Gender = "female",
                    Race = "Malay",
                    Religion = "Islam",
                    Address = "2 Jalan Dua",
                    EmergencyName = "New Parent",
                    EmergencyRelationship = "Mother",
                    EmergencyMobile = "0122222222",
                    EduEmail = "dkm_k2@vitrox.edu.my",
                    BatchName = OtherIntake,
                    DateOfBirth = "5/1/2005",
                    Nationality = "Malaysian",
                    Postcode = "11900",
                    State = "Pulau Pinang",
                    Sponsorship = "Self Pay",
                    IntakeYear = "2026",
                    IntakeMonth = "apr",
                    Programme = DKMConstants.Programme_DKM,
                    StudentBadge = "0975060999",
                    Status = DKMConstants.StudentStatus_Active
                };

                await StudentRepository.ImportUpdate(new List<DKMStudentImportRowDTO> { row }, AllFields, _userId);

                var s = await StudentRepository.Get(id);
                using (new AssertionScope())
                {
                    s.StudentNumber.Should().Be("A700");
                    s.Name.Should().Be("New Name");
                    s.NRIC.Should().Be("050101070799");
                    s.Mobile.Should().Be("0111111111");
                    s.PersonalEmail.Should().Be("new@gmail.com");
                    s.Gender.Should().Be(DKMConstants.Gender_Female);
                    s.Race.Should().Be("Malay");
                    s.Religion.Should().Be("Islam");
                    s.Address.Should().Be("2 Jalan Dua");
                    s.EmergencyName.Should().Be("New Parent");
                    s.EmergencyRelationship.Should().Be("Mother");
                    s.EmergencyMobile.Should().Be("0122222222");
                    s.EduEmail.Should().Be("dkm_k2@vitrox.edu.my");
                    s.BatchId.Should().Be(_otherBatchId);
                    s.DateOfBirth.Should().Be(new DateTime(2005, 1, 5));
                    s.Nationality.Should().Be("Malaysian");
                    s.Postcode.Should().Be("11900");
                    s.State.Should().Be("Pulau Pinang");
                    s.Sponsorship.Should().Be(DKMConstants.Sponsorship_SelfPay);
                    s.IntakeYear.Should().Be(2026);
                    s.IntakeMonth.Should().Be("April");
                    s.StudentBadge.Should().Be("0975060999");
                    s.Status.Should().Be(DKMConstants.StudentStatus_Active);
                    s.ApprovedByUserId.Should().Be(_userId);
                }
            }

            [Fact]
            public async Task ImportUpdate_LeavesUntickedColumnsAsTheyAre_EvenWhenTheFileHasValues()
            {
                var id = AddImportedStudent("A800", "dkm_l@vitrox.edu.my", "050101070800");
                var row = Row(2, "A800", "dkm_l2@vitrox.edu.my", "050101070899");
                row.BatchName = OtherIntake;

                await StudentRepository.ImportUpdate(new List<DKMStudentImportRowDTO> { row }, new[] { nameof(DKMStudentImportRowDTO.BatchName) }, _userId);

                var s = await StudentRepository.Get(id);
                using (new AssertionScope())
                {
                    s.BatchId.Should().Be(_otherBatchId);
                    s.Name.Should().Be("Existing A800");
                    s.EduEmail.Should().Be("dkm_l@vitrox.edu.my");
                    s.NRIC.Should().Be("050101070800");
                }
            }

            [Fact]
            public async Task CheckImport_UpdateExistingChecksATickedColumnOnly_AndTheLoginEmailAndICStayUnique()
            {
                AddImportedStudent("A900", "dkm_m@vitrox.edu.my", "050101070900");
                AddImportedStudent("A901", "dkm_n@vitrox.edu.my", "050101070901");
                // A901 takes A900's login email and IC, and has a gender the module doesn't store.
                var clash = new DKMStudentImportRowDTO { RowNumber = 2, StudentNumber = "A901", EduEmail = "DKM_M@vitrox.edu.my", NRIC = "050101-07-0900", Gender = "X" };
                // A900 keeps its own login email and IC: not a clash with itself.
                var own = new DKMStudentImportRowDTO { RowNumber = 2, StudentNumber = "A900", EduEmail = "dkm_m@vitrox.edu.my", NRIC = "050101070900" };

                var clashAll = (await StudentRepository.CheckImport(new List<DKMStudentImportRowDTO> { clash }, true, AllFields)).Single().Problems;
                var clashBadgeOnly = (await StudentRepository.CheckImport(new List<DKMStudentImportRowDTO> { clash }, true, BadgeOnly)).Single().Problems;
                var ownAll = (await StudentRepository.CheckImport(new List<DKMStudentImportRowDTO> { own }, true, AllFields)).Single().Problems;

                using (new AssertionScope())
                {
                    clashAll.Should().HaveCount(3);
                    clashAll.Should().Contain(p => p.Contains("login email")).And.Contain(p => p.Contains("IC number")).And.Contain(p => p.Contains("Gender"));
                    clashBadgeOnly.Should().BeEmpty();
                    ownAll.Should().BeEmpty();
                }
            }

            [Fact]
            public async Task ImportUpdate_NeedsAtLeastOneTickedColumn()
            {
                AddImportedStudent("A950", "dkm_o@vitrox.edu.my", "050101070950");
                var rows = new List<DKMStudentImportRowDTO> { new() { RowNumber = 2, StudentNumber = "A950", Name = "X" } };

                var none = () => StudentRepository.ImportUpdate(rows, NoFields, _userId);
                var onlyTheStudentId = () => StudentRepository.ImportUpdate(rows, new[] { nameof(DKMStudentImportRowDTO.StudentNumber) }, _userId);

                await none.Should().ThrowAsync<InvalidOperationException>();
                await onlyTheStudentId.Should().ThrowAsync<InvalidOperationException>();
            }
        }
    }
}
