using CMS_Business.Mapper;
using CMSWeb_Server.Helper;
using System.Linq;
using System.Security.Claims;
// Reuses the factory mock nested in TktTicketRepositoryTests until it is moved to a shared helper file.
using DbContextFactoryMock = CMS_UnitTests.RepositoryTests.TktTicketRepositoryTests.TktTicketRepositoryTestBase.DbContextFactoryMock;

namespace CMS_UnitTests.RepositoryTests
{
    public class SKMRepositoryTests
    {
        public class SKMTestBase //Arrange: Common Setups
        {
            // The real MappingProfile, so a missing SKM map fails the tests.
            protected static readonly IMapper _mapper = new MapperConfiguration(c => c.AddProfile<MappingProfile>()).CreateMapper();
            protected readonly DbContextFactoryMock _dbContextFactoryMock;
            protected readonly Guid _instructorId = Guid.NewGuid();
            protected readonly Guid _otherInstructorId = Guid.NewGuid();
            protected readonly Guid _userId = Guid.NewGuid();

            public SKMTestBase(string databaseName) //isolated mockDb
            {
                var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                    .UseInMemoryDatabase(databaseName)
                    .Options;
                _dbContextFactoryMock = new DbContextFactoryMock(options);

                // The shared programme list as SKMDKM_SeedProgrammes.sql leaves it: one SKM and one DKM programme.
                using var context = _dbContextFactoryMock.CreateDbContext();
                context.SKMDKMProgrammes.AddRange(
                    new SKMDKMProgramme { Module = SKMDKMConstants.Module_SKM, Code = "CIA", Name = SKMConstants.Programme_SKM },
                    new SKMDKMProgramme { Module = SKMDKMConstants.Module_DKM, Code = "CIA", Name = DKMConstants.Programme_DKM });
                context.SaveChanges();
            }

            protected int AddClass(Guid instructorId, bool isActive = true)
            {
                using var context = _dbContextFactoryMock.CreateDbContext();
                var obj = new SKMClass { Name = "CIA-" + Guid.NewGuid().ToString("N")[..6], Programme = SKMConstants.Programme_SKM, InstructorId = instructorId, IsActive = isActive };
                context.SKMClasses.Add(obj);
                context.SaveChanges();
                return obj.Id;
            }

            protected int SKMProgrammeId()
            {
                using var context = _dbContextFactoryMock.CreateDbContext();
                return context.SKMDKMProgrammes.Single(p => p.Name == SKMConstants.Programme_SKM).Id;
            }

            protected int AddStudent(int? classId, string status = SKMConstants.StudentStatus_Active, string? eduEmail = null, double leaveQuota = SKMConstants.DefaultLeaveQuota)
            {
                using var context = _dbContextFactoryMock.CreateDbContext();
                var obj = new SKMStudent
                {
                    Name = "Student " + Guid.NewGuid().ToString("N")[..6],
                    NRIC = "000101-07-0001",
                    Mobile = "0123456789",
                    EduEmail = eduEmail ?? $"{Guid.NewGuid():N}@vitrox.edu.my",
                    Programme = SKMConstants.Programme_SKM,
                    SKMClassId = classId,
                    Status = status,
                    LeaveQuota = leaveQuota
                };
                context.SKMStudents.Add(obj);
                context.SaveChanges();
                return obj.Id;
            }

            protected SKMStudentRepository StudentRepository => new SKMStudentRepository(_dbContextFactoryMock, _mapper);
            protected SKMClassRepository ClassRepository => new SKMClassRepository(_dbContextFactoryMock, _mapper);
            protected SKMLeaveApplicationRepository LeaveRepository => new SKMLeaveApplicationRepository(_dbContextFactoryMock, _mapper);
            protected SKMAttendanceSessionRepository SessionRepository => new SKMAttendanceSessionRepository(_dbContextFactoryMock, _mapper);
            protected SKMAttendanceRepository AttendanceRepository => new SKMAttendanceRepository(_dbContextFactoryMock, _mapper);
            protected SKMWarningLetterRepository WarningLetterRepository => new SKMWarningLetterRepository(_dbContextFactoryMock, _mapper);
            protected SKMDKMProgrammeRepository ProgrammeRepository => new SKMDKMProgrammeRepository(_dbContextFactoryMock, _mapper);

            protected void MarkAttendance(int sessionId, int studentId, string status)
            {
                using var context = _dbContextFactoryMock.CreateDbContext();
                context.SKMAttendances.Single(a => a.SKMAttendanceSessionId == sessionId && a.SKMStudentId == studentId).Status = status;
                context.SaveChanges();
            }

            // Creates `count` Saturday sessions (Morning and Afternoon) before ClassDay and marks the student Absent in each.
            protected async Task<List<SKMAttendanceSessionDTO>> AddAbsentSessions(int classId, int studentId, int count)
            {
                var sessions = new List<SKMAttendanceSessionDTO>();
                for (var i = 0; i < count; i++)
                {
                    var session = await CreateSession(classId, ClassDay.AddDays(-7 * (i / 2 + 1)),
                        i % 2 == 0 ? SKMConstants.AttendanceSession_Morning : SKMConstants.AttendanceSession_Afternoon);
                    MarkAttendance(session.Id, studentId, SKMConstants.AttendanceStatus_Absent);
                    sessions.Add(session);
                }
                return sessions;
            }

            protected Task<SKMAttendanceSessionDTO> CreateSession(int classId, DateTime date, string session = SKMConstants.AttendanceSession_Morning) =>
                SessionRepository.Create(new SKMAttendanceSessionDTO { SKMClassId = classId, SessionDate = date, Session = session, CreatedByUserId = _userId });

            protected static SKMLeaveApplicationDTO NewLeave(int studentId, string type = SKMConstants.LeaveType_Regular, string? mcFileName = null) =>
                new SKMLeaveApplicationDTO { SKMStudentId = studentId, LeaveType = type, Reason = "Family matter", MCFileName = mcFileName };

            // Applies "as of" a fixed day, so the 5-days-before / 1-month-after window doesn't depend on when the tests run.
            protected async Task<List<SKMLeaveApplicationDTO>> ApplyOn(DateTime today, SKMLeaveApplicationDTO leave, params int[] sessionIds) =>
                (await LeaveRepository.Apply(leave, sessionIds, today)).ToList();

            protected static readonly DateTime ClassDay = new DateTime(2026, 11, 14);  // a Saturday
        }

        public class SKMStudent_Repository : SKMTestBase
        {
            public SKMStudent_Repository() : base("SKMStudentRepositoryTests" + Guid.NewGuid()) { }

            [Fact]
            public async Task Create_RefusesADuplicateEduEmail_IgnoringCase()
            {
                AddStudent(null, eduEmail: "ali@vitrox.edu.my");

                var act = () => StudentRepository.Create(new SKMStudentDTO { Name = "Ali 2", NRIC = "1", Mobile = "1", EduEmail = " ALI@vitrox.edu.my ", Programme = SKMConstants.Programme_SKM });

                await act.Should().ThrowAsync<InvalidOperationException>();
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
                var id = AddStudent(null, status: SKMConstants.StudentStatus_Pending);
                var dto = await StudentRepository.Get(id);
                dto.Status = SKMConstants.StudentStatus_Active;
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

        public class SKMClass_Repository : SKMTestBase
        {
            public SKMClass_Repository() : base("SKMClassRepositoryTests" + Guid.NewGuid()) { }

            [Fact]
            public async Task GetAllByInstructor_ReturnsOwnClassesWithActiveStudentCounts()
            {
                var myClass = AddClass(_instructorId);
                AddClass(_otherInstructorId);
                AddStudent(myClass);
                AddStudent(myClass);
                AddStudent(myClass, status: SKMConstants.StudentStatus_Withdraw);

                var result = (await ClassRepository.GetAllByInstructor(_instructorId)).ToList();

                using (new AssertionScope())
                {
                    result.Should().ContainSingle();
                    result[0].Id.Should().Be(myClass);
                    result[0].StudentCount.Should().Be(2);
                }
            }

            // The class page's Student List: ticked students join, unticked students of the class leave, and nobody else changes.
            [Fact]
            public async Task SetClassStudents_MovesTickedStudentsInAndUntickedOnesOut_LeavingEveryoneElseAlone()
            {
                var myClass = AddClass(_instructorId);
                var otherClass = AddClass(_otherInstructorId);
                var staying = AddStudent(myClass);
                var removed = AddStudent(myClass);
                var movedIn = AddStudent(otherClass);
                var joining = AddStudent(null, status: SKMConstants.StudentStatus_Pending);
                var notListed = AddStudent(myClass);
                var withdrawn = AddStudent(myClass, status: SKMConstants.StudentStatus_Withdraw);

                var changed = await StudentRepository.SetClassStudents(myClass,
                    new[] { staying, removed, movedIn, joining, withdrawn },
                    new[] { staying, movedIn, joining },
                    _userId);

                var classOf = (await StudentRepository.GetAll()).ToDictionary(s => s.Id, s => s.SKMClassId);
                using (new AssertionScope())
                {
                    changed.Should().Be(3);
                    classOf[staying].Should().Be(myClass);
                    classOf[removed].Should().BeNull();
                    classOf[movedIn].Should().Be(myClass);
                    classOf[joining].Should().Be(myClass);
                    classOf[notListed].Should().Be(myClass);    // not in the Student List, so untouched
                    classOf[withdrawn].Should().Be(myClass);    // has left the programme, so keeps their class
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
                (await StudentRepository.Get(leaving)).SKMClassId.Should().Be(retired);
            }

        }

        // The shared SKM / DKM programme list (SKMDKMProgrammeRepository) and the SKM students' values for its custom fields.
        public class SKMDKMProgramme_Repository : SKMTestBase
        {
            public SKMDKMProgramme_Repository() : base("SKMDKMProgrammeRepositoryTests" + Guid.NewGuid()) { }

            private SKMDKMProgrammeDTO NewProgramme(string module, string name, string code = "P1") =>
                new SKMDKMProgrammeDTO { Module = module, Code = code, Name = name, CreatedByUserId = _userId };

            private SKMDKMProgrammeCustomFieldDTO NewField(int programmeId, string name, string type = SKMDKMConstants.CustomFieldType_Text) =>
                new SKMDKMProgrammeCustomFieldDTO { SKMDKMProgrammeId = programmeId, FieldName = name, FieldType = type, CreatedByUserId = _userId };

            [Fact]
            public async Task Create_NeedsACodeAModuleAndANameNoProgrammeOfEitherModuleHas()
            {
                var sameNameAsDKM = () => ProgrammeRepository.Create(NewProgramme(SKMDKMConstants.Module_SKM, " " + DKMConstants.Programme_DKM.ToUpper() + " "));
                var noCode = () => ProgrammeRepository.Create(NewProgramme(SKMDKMConstants.Module_SKM, "SKM Welding", code: " "));
                var noModule = () => ProgrammeRepository.Create(NewProgramme("TVET", "TVET Welding"));

                await sameNameAsDKM.Should().ThrowAsync<InvalidOperationException>();
                await noCode.Should().ThrowAsync<InvalidOperationException>();
                await noModule.Should().ThrowAsync<InvalidOperationException>();
                (await ProgrammeRepository.Create(NewProgramme(SKMDKMConstants.Module_SKM, " SKM Welding "))).Name.Should().Be("SKM Welding");
            }

            // Students and classes store the programme's name, and its module decides which tables they are in.
            [Fact]
            public async Task Update_KeepsTheModule_AndOnlyRenamesAProgrammeNobodyTakesYet()
            {
                var taken = (await ProgrammeRepository.GetAll()).Single(p => p.Name == SKMConstants.Programme_SKM);
                AddStudent(null);   // takes SKMConstants.Programme_SKM
                var untaken = await ProgrammeRepository.Create(NewProgramme(SKMDKMConstants.Module_SKM, "SKM Welding"));

                taken.Name = "Renamed";
                var renameTaken = () => ProgrammeRepository.Update(taken);
                await renameTaken.Should().ThrowAsync<InvalidOperationException>();

                untaken.Name = "SKM Welding L2";
                untaken.Module = SKMDKMConstants.Module_DKM;
                untaken.IsActive = false;
                var updated = await ProgrammeRepository.Update(untaken);

                using (new AssertionScope())
                {
                    updated.Name.Should().Be("SKM Welding L2");
                    updated.Module.Should().Be(SKMDKMConstants.Module_SKM);
                    (await ProgrammeRepository.GetActiveNames(SKMDKMConstants.Module_SKM)).Should().Equal(SKMConstants.Programme_SKM);
                    (await ProgrammeRepository.GetActiveNames(SKMDKMConstants.Module_DKM)).Should().Equal(DKMConstants.Programme_DKM);
                }
            }

            [Fact]
            public async Task ModuleOf_ReadsTheModuleFromTheProgrammeName()
            {
                var programmes = (await ProgrammeRepository.GetAll()).ToList();

                using (new AssertionScope())
                {
                    SKMDKMProgrammeRepository.ModuleOf(programmes, SKMConstants.Programme_SKM).Should().Be(SKMDKMConstants.Module_SKM);
                    SKMDKMProgrammeRepository.ModuleOf(programmes, " " + DKMConstants.Programme_DKM.ToLower() + " ").Should().Be(SKMDKMConstants.Module_DKM);
                    SKMDKMProgrammeRepository.ModuleOf(programmes, "Diploma in Mechatronics").Should().BeNull();
                    SKMDKMProgrammeRepository.ModuleOf(programmes, null).Should().BeNull();
                }
            }

            [Fact]
            public async Task CreateField_NeedsANameNoOtherFieldOfTheProgrammeHas_AndAKnownType()
            {
                var programme = SKMProgrammeId();
                var otherProgramme = (await ProgrammeRepository.Create(NewProgramme(SKMDKMConstants.Module_SKM, "SKM Welding"))).Id;
                await ProgrammeRepository.CreateField(NewField(programme, "Badge No"));

                var sameName = () => ProgrammeRepository.CreateField(NewField(programme, " badge no "));
                var noName = () => ProgrammeRepository.CreateField(NewField(programme, " "));
                var unknownType = () => ProgrammeRepository.CreateField(NewField(programme, "Shoe Size", "Size"));

                await sameName.Should().ThrowAsync<InvalidOperationException>();
                await noName.Should().ThrowAsync<InvalidOperationException>();
                await unknownType.Should().ThrowAsync<InvalidOperationException>();
                (await ProgrammeRepository.CreateField(NewField(otherProgramme, "Badge No"))).Id.Should().NotBe(0);   // another programme may use the name
            }

            [Theory]
            [InlineData("Programme A", null, "Programme A")]                 // the only one is used when none is picked
            [InlineData("Programme A", " programme a ", "Programme A")]
            [InlineData("Programme B", "Programme B", "Programme A", "Programme B")]
            public void RegistrationProgramme_IsThePickedActiveProgramme_OrTheOnlyOne(string expected, string? picked, params string[] active)
            {
                SKMStudentRepository.RegistrationProgramme(picked, active).Should().Be(expected);
            }

            [Theory]
            [InlineData(null, "Programme A", "Programme B")]   // two to choose from and none picked
            [InlineData("Programme C", "Programme A")]         // not an active programme
            [InlineData(null)]                                 // no programme set up yet
            public void RegistrationProgramme_RefusesWhenItCantTellWhichProgramme(string? picked, params string[] active)
            {
                var act = () => SKMStudentRepository.RegistrationProgramme(picked, active);

                act.Should().Throw<InvalidOperationException>();
            }

            [Fact]
            public async Task FieldWithValues_CantBeDeletedOrChangeType_ButCanBeRetired()
            {
                var student = AddStudent(null);
                var used = await ProgrammeRepository.CreateField(NewField(SKMProgrammeId(), "Badge No"));
                var unused = await ProgrammeRepository.CreateField(NewField(SKMProgrammeId(), "Locker"));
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
                    (await ProgrammeRepository.GetFields(SKMProgrammeId(), activeOnly: true)).Should().BeEmpty();
                    (await ProgrammeRepository.GetFieldsByProgrammeName(SKMConstants.Programme_SKM)).Select(f => f.Id).Should().Equal(used.Id);
                    (await StudentRepository.GetCustomFieldValues(new[] { student })).Single().Value.Should().Be("B-1001");
                }
            }

            [Fact]
            public async Task SaveCustomFieldValues_StoresEachTypeAsText_ChecksIt_AndABlankClearsTheValue()
            {
                var student = AddStudent(null);
                var induction = await ProgrammeRepository.CreateField(NewField(SKMProgrammeId(), "Induction", SKMDKMConstants.CustomFieldType_Date));
                var shoeSize = await ProgrammeRepository.CreateField(NewField(SKMProgrammeId(), "Shoe Size", SKMDKMConstants.CustomFieldType_Number));

                await StudentRepository.SaveCustomFieldValues(student, new Dictionary<int, string?>
                {
                    [induction.Id] = SKMDKMProgrammeRepository.ToStoredValue(SKMDKMConstants.CustomFieldType_Date, null, new DateTime(2026, 11, 2), null),
                    [shoeSize.Id] = SKMDKMProgrammeRepository.ToStoredValue(SKMDKMConstants.CustomFieldType_Number, null, null, 42.5)
                }, _userId);
                var notANumber = () => StudentRepository.SaveCustomFieldValues(student, new Dictionary<int, string?> { [shoeSize.Id] = "large" }, _userId);
                await notANumber.Should().ThrowAsync<InvalidOperationException>();

                var values = (await StudentRepository.GetCustomFieldValues(new[] { student })).ToDictionary(v => v.SKMDKMProgrammeCustomFieldId, v => v.Value);
                using (new AssertionScope())
                {
                    values[induction.Id].Should().Be("2026-11-02");
                    values[shoeSize.Id].Should().Be("42.5");
                    SKMDKMProgrammeRepository.DisplayValue(SKMDKMConstants.CustomFieldType_Date, values[induction.Id]).Should().Be("2/11/2026");
                }

                await StudentRepository.SaveCustomFieldValues(student, new Dictionary<int, string?> { [shoeSize.Id] = " " }, _userId);
                (await StudentRepository.GetCustomFieldValues(new[] { student })).Select(v => v.SKMDKMProgrammeCustomFieldId).Should().Equal(induction.Id);
            }

            // A student's values belong to the programme they were filled in for: they're kept after a change of programme,
            // but only the current programme's fields can be filled in.
            [Fact]
            public async Task SaveCustomFieldValues_OnlyTakesFieldsOfTheStudentsProgramme_AndKeepsEarlierValues()
            {
                var student = AddStudent(null);
                var badge = await ProgrammeRepository.CreateField(NewField(SKMProgrammeId(), "Badge No"));
                await StudentRepository.SaveCustomFieldValues(student, new Dictionary<int, string?> { [badge.Id] = "B-1001" }, _userId);

                await ProgrammeRepository.Create(NewProgramme(SKMDKMConstants.Module_SKM, "SKM Welding"));
                var moved = await StudentRepository.Get(student);
                moved.Programme = "SKM Welding";
                await StudentRepository.Update(moved);
                var oldProgrammeField = () => StudentRepository.SaveCustomFieldValues(student, new Dictionary<int, string?> { [badge.Id] = "B-2002" }, _userId);

                await oldProgrammeField.Should().ThrowAsync<InvalidOperationException>();
                (await StudentRepository.GetCustomFieldValues(new[] { student })).Single().Value.Should().Be("B-1001");
            }
        }

        public class SKMLeaveApplication_Repository : SKMTestBase
        {
            public SKMLeaveApplication_Repository() : base("SKMLeaveRepositoryTests" + Guid.NewGuid()) { }

            [Fact]
            public async Task Apply_CountsEachSessionAsHalfADayAndRoutesItToThatSessionsClass()
            {
                var classId = AddClass(_instructorId);
                var studentId = AddStudent(classId);
                var morning = await CreateSession(classId, ClassDay, SKMConstants.AttendanceSession_Morning);
                var afternoon = await CreateSession(classId, ClassDay, SKMConstants.AttendanceSession_Afternoon);

                var created = await ApplyOn(ClassDay.AddDays(-1), NewLeave(studentId), morning.Id, afternoon.Id);

                using (new AssertionScope())
                {
                    created.Should().HaveCount(2);
                    created.Should().OnlyContain(l => l.Days == 0.5 && l.SKMClassId == classId && l.LeaveDate == ClassDay && l.Status == SKMConstants.LeaveStatus_Pending);
                    created.Single(l => l.SKMAttendanceSessionId == morning.Id).Session.Should().Be(SKMConstants.LeaveSession_AM);
                    created.Single(l => l.SKMAttendanceSessionId == afternoon.Id).Session.Should().Be(SKMConstants.LeaveSession_PM);
                }
            }

            [Fact]
            public void CannotApplyReason_OpensFiveDaysBeforeTheClassAndClosesOneMonthAfter()
            {
                string? On(DateTime today) => SKMLeaveApplicationRepository.CannotApplyReason(ClassDay, today, null, null);

                using (new AssertionScope())
                {
                    On(ClassDay.AddDays(-6)).Should().NotBeNull();              // too early
                    On(ClassDay.AddDays(-5)).Should().BeNull();                 // window opens
                    On(ClassDay).Should().BeNull();
                    On(ClassDay.AddMonths(1)).Should().BeNull();                // last day
                    On(ClassDay.AddMonths(1).AddDays(1)).Should().NotBeNull();  // closed
                }
            }

            [Fact]
            public async Task Apply_RefusesAClassOutsideTheWindow()
            {
                var classId = AddClass(_instructorId);
                var studentId = AddStudent(classId);
                var session = await CreateSession(classId, ClassDay);

                var tooEarly = () => ApplyOn(ClassDay.AddDays(-6), NewLeave(studentId), session.Id);
                var tooLate = () => ApplyOn(ClassDay.AddMonths(1).AddDays(1), NewLeave(studentId), session.Id);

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
                var pending = AddStudent(classId, status: SKMConstants.StudentStatus_Pending);
                var session = await CreateSession(classId, ClassDay);
                var otherClassSession = await CreateSession(AddClass(_otherInstructorId), ClassDay);

                var inactive = () => ApplyOn(ClassDay, NewLeave(pending), session.Id);
                var otherClass = () => ApplyOn(ClassDay, NewLeave(active), otherClassSession.Id);
                var noMc = () => ApplyOn(ClassDay, NewLeave(active, SKMConstants.LeaveType_Medical), session.Id);

                await inactive.Should().ThrowAsync<InvalidOperationException>();
                await otherClass.Should().ThrowAsync<InvalidOperationException>();
                await noMc.Should().ThrowAsync<InvalidOperationException>();
                (await ApplyOn(ClassDay, NewLeave(active, SKMConstants.LeaveType_Medical, "skm_leave_1_abc.pdf"), session.Id)).Should().ContainSingle();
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
                var morning = await CreateSession(classId, ClassDay, SKMConstants.AttendanceSession_Morning);
                var afternoon = await CreateSession(classId, ClassDay, SKMConstants.AttendanceSession_Afternoon);
                var lastWeek = await CreateSession(classId, ClassDay.AddDays(-7));
                var twoWeeksAgo = await CreateSession(classId, ClassDay.AddDays(-14));
                var threeWeeksAgo = await CreateSession(classId, ClassDay.AddDays(-21));
                var fullDay = await ApplyOn(ClassDay, NewLeave(studentId), morning.Id, afternoon.Id);
                var halfDay = await ApplyOn(ClassDay, NewLeave(studentId), lastWeek.Id);
                var rejected = await ApplyOn(ClassDay, NewLeave(studentId), twoWeeksAgo.Id);
                await ApplyOn(ClassDay, NewLeave(studentId), threeWeeksAgo.Id); // still pending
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
                var onLeave = await CreateSession(classId, ClassDay, SKMConstants.AttendanceSession_Morning);
                var noLeave = await CreateSession(classId, ClassDay, SKMConstants.AttendanceSession_Afternoon);
                var rejectedLeave = await CreateSession(classId, ClassDay.AddDays(-7));
                var pendingLeave = await CreateSession(classId, ClassDay.AddDays(-14));
                var tooOldToApply = await CreateSession(classId, ClassDay.AddMonths(-3));
                var present = await CreateSession(classId, ClassDay.AddDays(-21));

                var approved = await ApplyOn(ClassDay, NewLeave(studentId), onLeave.Id);
                await LeaveRepository.Decide(approved.Single().Id, true, null, _userId);
                var rejected = await ApplyOn(ClassDay, NewLeave(studentId), rejectedLeave.Id);
                await LeaveRepository.Decide(rejected.Single().Id, false, null, _userId);
                await ApplyOn(ClassDay, NewLeave(studentId), pendingLeave.Id);
                foreach (var session in new[] { onLeave, noLeave, rejectedLeave, pendingLeave, tooOldToApply })
                {
                    MarkAttendance(session.Id, studentId, SKMConstants.AttendanceStatus_Absent);
                }
                MarkAttendance(present.Id, studentId, SKMConstants.AttendanceStatus_Present);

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

        public class SKMAttendance_Repository : SKMTestBase
        {
            public SKMAttendance_Repository() : base("SKMAttendanceRepositoryTests" + Guid.NewGuid()) { }

            [Fact]
            public async Task SessionCreate_AddsUnmarkedRowsForActiveStudentsOfThatClassOnly()
            {
                var classId = AddClass(_instructorId);
                var active = AddStudent(classId);
                AddStudent(classId, status: SKMConstants.StudentStatus_Withdraw);
                AddStudent(AddClass(_otherInstructorId));

                var session = await CreateSession(classId, new DateTime(2026, 10, 10));
                var rows = (await AttendanceRepository.GetAllBySessionId(session.Id)).ToList();

                using (new AssertionScope())
                {
                    rows.Select(r => r.SKMStudentId).Should().BeEquivalentTo(new[] { active });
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
                var session = await CreateSession(classId, ClassDay, SKMConstants.AttendanceSession_Morning);
                var leave = (await ApplyOn(ClassDay.AddDays(-2), NewLeave(onLeave), session.Id)).Single();
                await LeaveRepository.Decide(leave.Id, true, null, _userId);

                var count = await AttendanceRepository.MarkAllUnmarkedPresent(session.Id, _userId);
                var rows = (await AttendanceRepository.GetAllBySessionId(session.Id)).ToList();

                using (new AssertionScope())
                {
                    count.Should().Be(2);
                    rows.Single(r => r.SKMStudentId == present).Status.Should().Be(SKMConstants.AttendanceStatus_Present);
                    rows.Single(r => r.SKMStudentId == onLeave).Status.Should().Be(SKMConstants.AttendanceStatus_Absent);
                    rows.Single(r => r.SKMStudentId == onLeave).OnApprovedLeave.Should().BeTrue();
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
                var tooOld = await CreateSession(classId, ClassDay.AddDays(-40));
                var recent = await CreateSession(classId, ClassDay.AddDays(-10));
                var soon = await CreateSession(classId, ClassDay.AddDays(3));
                var later = await CreateSession(classId, ClassDay.AddDays(10));
                await CreateSession(AddClass(_otherInstructorId), ClassDay);   // another class: not on this timetable

                var result = (await SessionRepository.GetAllForStudent(studentId, ClassDay.AddDays(-60), ClassDay.AddDays(60), ClassDay)).ToList();

                using (new AssertionScope())
                {
                    result.Select(s => s.SKMAttendanceSessionId).Should().Equal(tooOld.Id, recent.Id, soon.Id, later.Id);
                    result.Single(s => s.SKMAttendanceSessionId == tooOld.Id).CanApplyLeave.Should().BeFalse();
                    result.Single(s => s.SKMAttendanceSessionId == recent.Id).CanApplyLeave.Should().BeTrue();
                    result.Single(s => s.SKMAttendanceSessionId == soon.Id).CanApplyLeave.Should().BeTrue();
                    result.Single(s => s.SKMAttendanceSessionId == later.Id).CanApplyLeave.Should().BeFalse();
                    result.Single(s => s.SKMAttendanceSessionId == later.Id).CannotApplyReason.Should().Contain("opens on");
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
        }

        public class SKMWarningLetter_Repository : SKMTestBase
        {
            public SKMWarningLetter_Repository() : base("SKMWarningLetterRepositoryTests" + Guid.NewGuid()) { }

            private SKMWarningLetterDTO Letter(int studentId, string type, string? meetingRemarks = null) =>
                new SKMWarningLetterDTO { SKMStudentId = studentId, LetterType = type, MeetingRemarks = meetingRemarks, SentByUserId = _userId };

            [Fact]
            public void CannotSendReason_FollowsThresholdsOrderAndOnceOnly()
            {
                var none = Array.Empty<string>();
                var r1Sent = new[] { SKMConstants.WarningLetter_R1 };
                var allButFw = new[] { SKMConstants.WarningLetter_R1, SKMConstants.WarningLetter_W1, SKMConstants.WarningLetter_W2 };

                using (new AssertionScope())
                {
                    SKMWarningLetterRepository.CannotSendReason(SKMConstants.WarningLetter_R1, 2.5, none).Should().NotBeNull();   // below 3 days
                    SKMWarningLetterRepository.CannotSendReason(SKMConstants.WarningLetter_R1, 3, none).Should().BeNull();
                    SKMWarningLetterRepository.CannotSendReason(SKMConstants.WarningLetter_W1, 7, none).Should().NotBeNull();     // R1 not sent yet
                    SKMWarningLetterRepository.CannotSendReason(SKMConstants.WarningLetter_W1, 5.5, r1Sent).Should().NotBeNull(); // below 6 days
                    SKMWarningLetterRepository.CannotSendReason(SKMConstants.WarningLetter_W1, 6, r1Sent).Should().BeNull();
                    SKMWarningLetterRepository.CannotSendReason(SKMConstants.WarningLetter_R1, 9, r1Sent).Should().NotBeNull();   // already sent
                    SKMWarningLetterRepository.CannotSendReason(SKMConstants.WarningLetter_FW, 9.5, allButFw).Should().NotBeNull(); // below 10 days
                    SKMWarningLetterRepository.CannotSendReason(SKMConstants.WarningLetter_FW, 10, allButFw).Should().BeNull();
                    SKMWarningLetterRepository.NextLetterType(allButFw).Should().Be(SKMConstants.WarningLetter_FW);
                    SKMWarningLetterRepository.NextLetterType(allButFw.Append(SKMConstants.WarningLetter_FW)).Should().BeNull();
                }
            }

            [Fact]
            public async Task GetAbsenceSummary_CountsEveryAbsenceIncludingApprovedLeave_ButNotLateOrUnmarked()
            {
                var classId = AddClass(_instructorId);
                var studentId = AddStudent(classId);
                await AddAbsentSessions(classId, studentId, 6);                                   // 3 days without leave
                var excused = await CreateSession(classId, ClassDay, SKMConstants.AttendanceSession_Morning);
                var leave = (await ApplyOn(ClassDay, NewLeave(studentId), excused.Id)).Single();
                await LeaveRepository.Decide(leave.Id, true, null, _userId);
                MarkAttendance(excused.Id, studentId, SKMConstants.AttendanceStatus_Absent);      // absent on approved leave: 0.5 day
                var late = await CreateSession(classId, ClassDay, SKMConstants.AttendanceSession_Afternoon);
                MarkAttendance(late.Id, studentId, SKMConstants.AttendanceStatus_Late);
                await CreateSession(classId, ClassDay.AddDays(7));                                // not marked yet

                var summary = await WarningLetterRepository.GetAbsenceSummary(studentId);
                var balance = await LeaveRepository.GetLeaveBalance(studentId);

                using (new AssertionScope())
                {
                    summary.UnexcusedAbsences.Should().HaveCount(6);
                    summary.ExcusedSessions.Should().Be(1);
                    summary.ApprovedLeave.Select(l => l.Id).Should().Equal(leave.Id);
                    summary.ApprovedLeaveDays.Should().Be(0.5);
                    summary.AbsentWithoutLeaveDays.Should().Be(3);
                    summary.AbsenceDays.Should().Be(3.5);
                    summary.AbsenceDays.Should().Be(balance.AbsenceDays);                         // the same as the student's Absence Days
                    summary.NextLetterType.Should().Be(SKMConstants.WarningLetter_R1);
                    summary.NextLetterDue.Should().BeTrue();
                }
            }

            [Fact]
            public async Task ApprovedLeaveCountsTowardsTheLetters()
            {
                var classId = AddClass(_instructorId);
                var studentId = AddStudent(classId);
                await AddAbsentSessions(classId, studentId, 2);                                   // 1 day without leave
                var onLeave = new List<int>();
                for (var week = 1; week <= 2; week++)                                             // 2 days of approved leave
                {
                    onLeave.Add((await CreateSession(classId, ClassDay.AddDays(7 * week), SKMConstants.AttendanceSession_Morning)).Id);
                    onLeave.Add((await CreateSession(classId, ClassDay.AddDays(7 * week), SKMConstants.AttendanceSession_Afternoon)).Id);
                }
                foreach (var application in await ApplyOn(ClassDay.AddDays(14), NewLeave(studentId), onLeave.ToArray()))
                {
                    await LeaveRepository.Decide(application.Id, true, null, _userId);
                }

                var summary = await WarningLetterRepository.GetAbsenceSummary(studentId);
                var r1 = await WarningLetterRepository.Create(Letter(studentId, SKMConstants.WarningLetter_R1));

                using (new AssertionScope())
                {
                    summary.AbsenceDays.Should().Be(3);
                    summary.NextLetterDue.Should().BeTrue();
                    r1.AbsenceDaysAtSend.Should().Be(3);
                }
            }

            [Fact]
            public async Task Create_RecordsTheLetterAndRefusesItBelowTheThresholdOutOfOrderOrTwice()
            {
                var classId = AddClass(_instructorId);
                var studentId = AddStudent(classId);
                await AddAbsentSessions(classId, studentId, 5);                                   // 2.5 days

                var tooEarly = () => WarningLetterRepository.Create(Letter(studentId, SKMConstants.WarningLetter_R1));
                await tooEarly.Should().ThrowAsync<InvalidOperationException>();

                var extra = await CreateSession(classId, ClassDay.AddDays(-50));
                MarkAttendance(extra.Id, studentId, SKMConstants.AttendanceStatus_Absent);       // 3 days
                var outOfOrder = () => WarningLetterRepository.Create(Letter(studentId, SKMConstants.WarningLetter_W1));
                await outOfOrder.Should().ThrowAsync<InvalidOperationException>();

                var r1 = await WarningLetterRepository.Create(Letter(studentId, SKMConstants.WarningLetter_R1));
                var twice = () => WarningLetterRepository.Create(Letter(studentId, SKMConstants.WarningLetter_R1));

                using (new AssertionScope())
                {
                    r1.Id.Should().NotBe(0);
                    r1.AbsenceDaysAtSend.Should().Be(3);
                    r1.SKMClassId.Should().Be(classId);
                }
                await twice.Should().ThrowAsync<InvalidOperationException>();
                (await WarningLetterRepository.GetAbsenceSummary(studentId)).NextLetterType.Should().Be(SKMConstants.WarningLetter_W1);
            }

            [Fact]
            public async Task Create_RequiresTheMeetingRemarkOnTheFinalWarning()
            {
                var classId = AddClass(_instructorId);
                var studentId = AddStudent(classId);
                await AddAbsentSessions(classId, studentId, 20);                                  // 10 days
                foreach (var type in new[] { SKMConstants.WarningLetter_R1, SKMConstants.WarningLetter_W1, SKMConstants.WarningLetter_W2 })
                {
                    await WarningLetterRepository.Create(Letter(studentId, type));
                }

                var noRemark = () => WarningLetterRepository.Create(Letter(studentId, SKMConstants.WarningLetter_FW));
                await noRemark.Should().ThrowAsync<InvalidOperationException>();

                var fw = await WarningLetterRepository.Create(Letter(studentId, SKMConstants.WarningLetter_FW, "A meeting will be held with the registry."));
                fw.MeetingRemarks.Should().Be("A meeting will be held with the registry.");
            }

            [Fact]
            public async Task GetAbsenceSummaries_ForAnInstructorOnlyShowsTheirActiveStudents()
            {
                var myClass = AddClass(_instructorId);
                var mine = AddStudent(myClass);
                AddStudent(myClass, status: SKMConstants.StudentStatus_Withdraw);
                AddStudent(AddClass(_otherInstructorId));

                var result = await WarningLetterRepository.GetAbsenceSummaries(_instructorId);

                result.Select(s => s.SKMStudentId).Should().BeEquivalentTo(new[] { mine });
            }

            [Fact]
            public async Task BuiltInLetter_RendersAPdfWithThePlaceholders()
            {
                var classId = AddClass(_instructorId);
                var studentId = AddStudent(classId);
                await AddAbsentSessions(classId, studentId, 20);
                var summary = await WarningLetterRepository.GetAbsenceSummary(studentId);
                var service = new CMS_Business.Services.SKMWarningLetterPdfService(Mock.Of<IDocumentTemplateRepository>(), Mock.Of<CMS_Business.Services.IGoogleWorkspaceService>());

                var placeholders = service.BuildPlaceholders(summary, SKMConstants.WarningLetter_FW, ClassDay, "Instructor Name",
                                                             "A meeting will be held.", ClassDay.AddDays(3).AddHours(10), "Room 1");
                var pdfs = new[] { SKMConstants.WarningLetter_R1, SKMConstants.WarningLetter_W1, SKMConstants.WarningLetter_FW }
                    .Select(type => CMS_Business.Services.SKMWarningLetterPdfService.BuildDefaultLetterPdf(
                        CMS_Business.Services.AttendanceLetterStyle.SKM, type, placeholders, logoPath: null))
                    .ToList();

                using (new AssertionScope())
                {
                    placeholders["AbsenceDays"].Should().Be("10");
                    placeholders["GenerateDate"].Should().Be("14th November 2026");
                    placeholders["MeetingDate"].Should().Be("Tuesday, 17th November 2026, 10:00 AM");
                    placeholders["MeetingVenue"].Should().Be("Room 1");
                    pdfs.Should().OnlyContain(pdf => System.Text.Encoding.ASCII.GetString(pdf, 0, 4) == "%PDF");
                }
            }

            [Fact]
            public async Task LetterDates_ListApprovedLeaveWithTheAbsences_InTheSKMTemplatesDateFormat()
            {
                var classId = AddClass(_instructorId);
                var studentId = AddStudent(classId);
                var morning = await CreateSession(classId, ClassDay, SKMConstants.AttendanceSession_Morning);
                var afternoon = await CreateSession(classId, ClassDay, SKMConstants.AttendanceSession_Afternoon);
                var nextWeek = await CreateSession(classId, ClassDay.AddDays(7), SKMConstants.AttendanceSession_Afternoon);
                MarkAttendance(morning.Id, studentId, SKMConstants.AttendanceStatus_Absent);      // without leave
                MarkAttendance(afternoon.Id, studentId, SKMConstants.AttendanceStatus_Absent);    // on approved leave, below
                foreach (var application in await ApplyOn(ClassDay.AddDays(7), NewLeave(studentId), afternoon.Id, nextWeek.Id))
                {
                    await LeaveRepository.Decide(application.Id, true, null, _userId);
                }
                var summary = await WarningLetterRepository.GetAbsenceSummary(studentId);
                var service = new CMS_Business.Services.SKMWarningLetterPdfService(Mock.Of<IDocumentTemplateRepository>(), Mock.Of<CMS_Business.Services.IGoogleWorkspaceService>());

                var placeholders = service.BuildPlaceholders(summary, SKMConstants.WarningLetter_R1, ClassDay, null, null, null, null);

                // Both sessions on the 14th (one absent, one on leave) make a whole day; the 21st is an afternoon of leave.
                placeholders["AbsenceDates"].Should().Be("14th November 2026 and 21st November 2026 (afternoon)");
            }

            [Theory]
            [InlineData(1, "1st")]
            [InlineData(2, "2nd")]
            [InlineData(3, "3rd")]
            [InlineData(4, "4th")]
            [InlineData(11, "11th")]
            [InlineData(12, "12th")]
            [InlineData(13, "13th")]
            [InlineData(21, "21st")]
            [InlineData(22, "22nd")]
            [InlineData(23, "23rd")]
            [InlineData(31, "31st")]
            public void OrdinalDate_WritesTheDayTheWayTheSKMTemplatesDo(int day, string expected)
            {
                CMS_Business.Services.SKMWarningLetterPdfService.OrdinalDate(new DateTime(2026, 7, day))
                    .Should().Be($"{expected} July 2026");
            }
        }

        public class SKMRegistration_Repository : SKMTestBase
        {
            public SKMRegistration_Repository() : base("SKMRegistrationRepositoryTests" + Guid.NewGuid()) { }

            private const string LoginEmail = "skm_ali@vitrox.edu.my";

            // A form with everything RegistrationProblems requires.
            private static SKMStudentDTO CompleteForm() => new SKMStudentDTO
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
                Sponsorship = SKMConstants.Sponsorship_Company,
                DeclarationAccepted = true,
                Qualifications = new List<SKMStudentQualificationDTO> { new() { SchoolName = "SMK Satu", Exam = "SPM", Year = 2022 } },
                Siblings = new List<SKMStudentSiblingDTO> { new() { Name = "Siti", Age = 12 } },
                // Never taken from the student:
                Status = SKMConstants.StudentStatus_Active,
                StudentNumber = "HACK001",
                LeaveQuota = 60
            };

            [Fact]
            public async Task SubmitRegistration_CreatesAPendingSKMRecordForTheLoginEmail_WithItsRows()
            {
                var saved = await StudentRepository.SubmitRegistration(CompleteForm(), LoginEmail, _userId);

                using (new AssertionScope())
                {
                    saved.Id.Should().NotBe(0);
                    saved.EduEmail.Should().Be(LoginEmail);
                    saved.Programme.Should().Be(SKMConstants.Programme_SKM);
                    saved.Status.Should().Be(SKMConstants.StudentStatus_Pending);
                    saved.StudentNumber.Should().BeNull();
                    saved.LeaveQuota.Should().Be(SKMConstants.DefaultLeaveQuota);
                    saved.RegistrationSubmittedDate.Should().NotBeNull();
                    saved.DeclarationDate.Should().NotBeNull();
                    saved.Qualifications.Select(q => q.SchoolName).Should().Equal("SMK Satu");
                    saved.Siblings.Select(s => s.Name).Should().Equal("Siti");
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
                partial.Sponsorship = SKMConstants.Sponsorship_Partial;
                var selfPay = CompleteForm();
                selfPay.Sponsorship = SKMConstants.Sponsorship_SelfPay;
                var health = CompleteForm();
                health.HasHealthCondition = true;

                using (new AssertionScope())
                {
                    SKMStudentRepository.RegistrationProblems(CompleteForm()).Should().BeEmpty();
                    SKMStudentRepository.RegistrationProblems(partial).Should().ContainSingle(p => p.Contains("sponsored amount"));
                    SKMStudentRepository.RegistrationProblems(selfPay).Should().ContainSingle(p => p.Contains("financial assistance"));
                    SKMStudentRepository.RegistrationProblems(health).Should().ContainSingle(p => p.Contains("health condition"));
                }
            }

            [Fact]
            public async Task SubmitRegistration_AfterARejection_GoesBackToPending_ClearsTheReason_AndReplacesTheRows()
            {
                var first = await StudentRepository.SubmitRegistration(CompleteForm(), LoginEmail, _userId);
                await StudentRepository.DecideRegistration(first.Id, false, new SKMStudentDTO { StatusRemarks = "Wrong IC copy", LeaveQuota = 9 }, _userId);

                var corrected = CompleteForm();
                corrected.Qualifications = new List<SKMStudentQualificationDTO> { new() { SchoolName = "SMK Dua" } };
                corrected.Siblings = new List<SKMStudentSiblingDTO>();
                var resubmitted = await StudentRepository.SubmitRegistration(corrected, LoginEmail.ToUpper(), _userId);

                using (new AssertionScope())
                {
                    resubmitted.Id.Should().Be(first.Id);   // the same record, found by login email whatever its case
                    resubmitted.Status.Should().Be(SKMConstants.StudentStatus_Pending);
                    resubmitted.StatusRemarks.Should().BeNull();
                    resubmitted.Qualifications.Select(q => q.SchoolName).Should().Equal("SMK Dua");
                    resubmitted.Siblings.Should().BeEmpty();
                }
            }

            [Fact]
            public async Task SubmitRegistration_RefusesOnceTheRegistrationIsApproved()
            {
                var first = await StudentRepository.SubmitRegistration(CompleteForm(), LoginEmail, _userId);
                await StudentRepository.DecideRegistration(first.Id, true, new SKMStudentDTO { LeaveQuota = 9 }, _userId);

                var act = () => StudentRepository.SubmitRegistration(CompleteForm(), LoginEmail, _userId);

                await act.Should().ThrowAsync<InvalidOperationException>();
            }

            [Fact]
            public async Task DecideRegistration_ApprovalMakesTheStudentActive_WithOfficeUseClassAndNumber()
            {
                var classId = AddClass(_instructorId);
                var first = await StudentRepository.SubmitRegistration(CompleteForm(), LoginEmail, _userId);

                var approved = await StudentRepository.DecideRegistration(first.Id, true, new SKMStudentDTO
                {
                    StudentNumber = "SKM2026001",
                    SKMClassId = classId,
                    LeaveQuota = 7,
                    CounselledBy = "Encik Rahman",
                    ReceiptNo = "R-100"
                }, _userId);

                using (new AssertionScope())
                {
                    approved.Status.Should().Be(SKMConstants.StudentStatus_Active);
                    approved.ApprovedByUserId.Should().Be(_userId);
                    approved.ApprovedDate.Should().NotBeNull();
                    approved.StudentNumber.Should().Be("SKM2026001");
                    approved.SKMClassId.Should().Be(classId);
                    approved.LeaveQuota.Should().Be(7);
                    approved.CounselledBy.Should().Be("Encik Rahman");
                    approved.ReceiptNo.Should().Be("R-100");
                }
            }

            [Fact]
            public async Task DecideRegistration_RejectionNeedsAReason_AndADecisionIsNeverOverwritten()
            {
                var first = await StudentRepository.SubmitRegistration(CompleteForm(), LoginEmail, _userId);

                var noReason = () => StudentRepository.DecideRegistration(first.Id, false, new SKMStudentDTO { LeaveQuota = 9 }, _userId);
                await noReason.Should().ThrowAsync<InvalidOperationException>();

                await StudentRepository.DecideRegistration(first.Id, true, new SKMStudentDTO { LeaveQuota = 9 }, _userId);
                var again = () => StudentRepository.DecideRegistration(first.Id, false, new SKMStudentDTO { StatusRemarks = "Too late", LeaveQuota = 9 }, _userId);
                await again.Should().ThrowAsync<InvalidOperationException>();
            }

            [Fact]
            public async Task GetAllRegistrations_ListsSubmittedFormsOnly_WaitingOnesFirst_AndFiltersByStatus()
            {
                AddStudent(null, status: SKMConstants.StudentStatus_Pending);   // created by the registry, no form
                var approved = await StudentRepository.SubmitRegistration(CompleteForm(), "skm_approved@vitrox.edu.my", _userId);
                await StudentRepository.DecideRegistration(approved.Id, true, new SKMStudentDTO { LeaveQuota = 9 }, _userId);
                var waitingFirst = await StudentRepository.SubmitRegistration(CompleteForm(), "skm_first@vitrox.edu.my", _userId);
                var waitingSecond = await StudentRepository.SubmitRegistration(CompleteForm(), "skm_second@vitrox.edu.my", _userId);

                var all = (await StudentRepository.GetAllRegistrations(null)).ToList();
                var waiting = (await StudentRepository.GetAllRegistrations(SKMConstants.StudentStatus_Pending)).ToList();

                using (new AssertionScope())
                {
                    all.Select(s => s.Id).Should().Equal(waitingFirst.Id, waitingSecond.Id, approved.Id);
                    waiting.Select(s => s.Id).Should().Equal(waitingFirst.Id, waitingSecond.Id);
                }
            }

            [Fact]
            public async Task CountPendingRegistrations_CountsOnlySubmittedFormsAwaitingADecision()
            {
                AddStudent(null, status: SKMConstants.StudentStatus_Pending);   // created by the registry, no form
                await StudentRepository.SubmitRegistration(CompleteForm(), LoginEmail, _userId);
                var decided = await StudentRepository.SubmitRegistration(CompleteForm(), "skm_other@vitrox.edu.my", _userId);
                await StudentRepository.DecideRegistration(decided.Id, true, new SKMStudentDTO { LeaveQuota = 9 }, _userId);

                (await StudentRepository.CountPendingRegistrations()).Should().Be(1);
            }
        }

        public class SKMImport_Repository : SKMTestBase
        {
            public SKMImport_Repository() : base("SKMImportRepositoryTests" + Guid.NewGuid()) { }

            // Ticked columns for Update Existing.
            private static readonly string[] NoFields = Array.Empty<string>();
            private static readonly string[] ProgrammeNames = { SKMConstants.Programme_SKM };
            private static readonly string[] BadgeOnly = { nameof(SKMStudentImportRowDTO.StudentBadge) };
            private static readonly string[] StatusOnly = { nameof(SKMStudentImportRowDTO.Status) };
            private static readonly string[] BadgeAndStatus = { nameof(SKMStudentImportRowDTO.StudentBadge), nameof(SKMStudentImportRowDTO.Status) };
            private static readonly string[] AllFields = SKMStudentImportRowDTO.UpdatableColumns.Select(c => c.Field).ToArray();

            // A row with everything Create New requires.
            private static SKMStudentImportRowDTO Row(int rowNumber, string studentId, string eduEmail, string nric) => new SKMStudentImportRowDTO
            {
                RowNumber = rowNumber,
                Name = "Student " + studentId,
                NRIC = nric,
                Mobile = "0123456789",
                EduEmail = eduEmail,
                Company = "ViTrox",
                Programme = SKMConstants.Programme_SKM,
                StudentNumber = studentId
            };

            private int AddImportedStudent(string studentNumber, string eduEmail, string nric, string status = SKMConstants.StudentStatus_Active, DateTime? registrationSubmittedDate = null)
            {
                using var context = _dbContextFactoryMock.CreateDbContext();
                var obj = new SKMStudent
                {
                    Name = "Existing " + studentNumber,
                    NRIC = nric,
                    Mobile = "0123456789",
                    EduEmail = eduEmail,
                    Programme = SKMConstants.Programme_SKM,
                    StudentNumber = studentNumber,
                    Status = status,
                    RegistrationSubmittedDate = registrationSubmittedDate
                };
                context.SKMStudents.Add(obj);
                context.SaveChanges();
                return obj.Id;
            }

            [Fact]
            public async Task CheckImport_TidiesTheValuesTheWayTVETsImportDoes()
            {
                var row = Row(2, " A260001 ", " skm_ali@vitrox.edu.my ", "50101070123");   // an IC typed as a number lost its 0
                row.Mobile = "123456789";
                row.EmergencyMobile = "+60198765432";
                row.Gender = "L";
                row.Status = "active";
                row.Programme = SKMConstants.Programme_SKM.ToUpper();
                row.Race = "  ";

                var result = (await StudentRepository.CheckImport(new List<SKMStudentImportRowDTO> { row }, false, NoFields)).Single();

                using (new AssertionScope())
                {
                    result.Problems.Should().BeEmpty();
                    result.StudentNumber.Should().Be("A260001");
                    result.EduEmail.Should().Be("skm_ali@vitrox.edu.my");
                    result.NRIC.Should().Be("050101070123");
                    result.Mobile.Should().Be("0123456789");
                    result.EmergencyMobile.Should().Be("+60198765432");
                    result.Gender.Should().Be(SKMConstants.Gender_Male);
                    result.Status.Should().Be(SKMConstants.StudentStatus_Active);
                    result.Programme.Should().Be(SKMConstants.Programme_SKM);
                    result.Race.Should().BeNull();
                }
            }

            [Fact]
            public void ImportRowProblems_CreateNewNeedsTheStarredColumnsAndAnEduLoginEmail()
            {
                var empty = new SKMStudentImportRowDTO { RowNumber = 2 };
                var wrong = Row(3, "A1", "ali@gmail.com", "050101070123");
                wrong.Programme = "Diploma in Something";
                wrong.Gender = "X";
                wrong.Status = "Expelled";
                wrong.StudentBadge = "975060996";   // a badge typed as a number lost its leading 0

                var emptyProblems = SKMStudentRepository.ImportRowProblems(empty, false, NoFields, ProgrammeNames);
                var wrongProblems = SKMStudentRepository.ImportRowProblems(wrong, false, NoFields, ProgrammeNames);

                using (new AssertionScope())
                {
                    emptyProblems.Should().HaveCount(7);
                    emptyProblems.Should().Contain(p => p.Contains("Student ID")).And.Contain(p => p.Contains("Emergency Email"));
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
                var row = new SKMStudentImportRowDTO { RowNumber = 2, StudentNumber = "A1", StudentBadge = "123", Status = "Expelled" };

                using (new AssertionScope())
                {
                    SKMStudentRepository.ImportRowProblems(row, true, BadgeAndStatus, ProgrammeNames).Should().HaveCount(2);
                    SKMStudentRepository.ImportRowProblems(row, true, StatusOnly, ProgrammeNames).Should().ContainSingle(p => p.Contains("Status"));
                    SKMStudentRepository.ImportRowProblems(row, true, BadgeOnly, ProgrammeNames).Should().ContainSingle(p => p.Contains("Student Badge"));
                    SKMStudentRepository.ImportRowProblems(new SKMStudentImportRowDTO { RowNumber = 3 }, true, BadgeAndStatus, ProgrammeNames)
                        .Should().ContainSingle(p => p.Contains("Student ID"));
                }
            }

            [Fact]
            public async Task CheckImport_CreateNewRefusesStudentsAlreadyInTheModuleOrTwiceInTheFile()
            {
                AddImportedStudent("A100", "skm_old@vitrox.edu.my", "050101-07-0100");
                var rows = new List<SKMStudentImportRowDTO>
                {
                    Row(2, "a100 ", "skm_new2@vitrox.edu.my", "050101070002"),   // Student ID taken, whatever its case
                    Row(3, "A101", "SKM_OLD@vitrox.edu.my", "050101070003"),     // login email taken
                    Row(4, "A102", "skm_new4@vitrox.edu.my", "050101070100"),    // IC taken, ignoring dashes
                    Row(5, "A103", "skm_twice@vitrox.edu.my", "050101070005"),
                    Row(6, "A103", "skm_twice@vitrox.edu.my", "050101070006"),   // the same Student ID and email as row 5
                    Row(7, "A104", "skm_ok@vitrox.edu.my", "050101070007"),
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
                var active = Row(2, "A200", "skm_a@vitrox.edu.my", "050101070200");
                active.StudentBadge = "0975060996";
                active.Gender = "P";
                var pending = Row(3, "A201", "skm_b@vitrox.edu.my", "050101070201");
                pending.Status = SKMConstants.StudentStatus_Pending;

                var count = await StudentRepository.ImportNew(new List<SKMStudentImportRowDTO> { active, pending }, _userId);

                var all = (await StudentRepository.GetAll()).ToDictionary(s => s.StudentNumber!);
                using (new AssertionScope())
                {
                    count.Should().Be(2);
                    all["A200"].Status.Should().Be(SKMConstants.StudentStatus_Active);
                    all["A200"].ApprovedByUserId.Should().Be(_userId);
                    all["A200"].ApprovedDate.Should().NotBeNull();
                    all["A200"].StudentBadge.Should().Be("0975060996");
                    all["A200"].Gender.Should().Be(SKMConstants.Gender_Female);
                    all["A200"].EduEmail.Should().Be("skm_a@vitrox.edu.my");
                    all["A200"].Company.Should().Be("ViTrox");
                    all["A200"].LeaveQuota.Should().Be(SKMConstants.DefaultLeaveQuota);
                    all["A200"].CreatedByUserId.Should().Be(_userId);
                    all["A201"].Status.Should().Be(SKMConstants.StudentStatus_Pending);
                    all["A201"].ApprovedDate.Should().BeNull();
                }
            }

            [Fact]
            public async Task ImportNew_IsAllOrNothing()
            {
                var rows = new List<SKMStudentImportRowDTO>
                {
                    Row(2, "A300", "skm_c@vitrox.edu.my", "050101070300"),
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
                var first = AddImportedStudent("A400", "skm_d@vitrox.edu.my", "050101070400", status: SKMConstants.StudentStatus_Withdraw);
                var second = AddImportedStudent("A401", "skm_e@vitrox.edu.my", "050101070401");
                using (var context = _dbContextFactoryMock.CreateDbContext())
                {
                    context.SKMStudents.Single(s => s.Id == second).StudentBadge = "1111111111";
                    context.SaveChanges();
                }
                var rows = new List<SKMStudentImportRowDTO>
                {
                    new() { RowNumber = 2, StudentNumber = " a400 ", StudentBadge = "0975060996", Status = "active" },
                    new() { RowNumber = 3, StudentNumber = "A401", Status = SKMConstants.StudentStatus_Graduated },   // blank badge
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
                    afterBadgeOnly.Status.Should().Be(SKMConstants.StudentStatus_Withdraw);   // Status wasn't ticked
                    a400.Status.Should().Be(SKMConstants.StudentStatus_Active);
                    a400.ApprovedByUserId.Should().Be(_userId);                               // the first time Active is the approval
                    a400.UpdatedByUserId.Should().Be(_userId);
                    a401.StudentBadge.Should().Be("1111111111");                              // blank cell: unchanged
                    a401.Status.Should().Be(SKMConstants.StudentStatus_Graduated);
                }
            }

            [Fact]
            public async Task CheckImport_UpdateExistingNeedsExactlyOneMatch_AndLeavesWaitingRegistrationFormsToTheRegistry()
            {
                AddImportedStudent("A500", "skm_f@vitrox.edu.my", "050101070500");
                AddImportedStudent("A501", "skm_g@vitrox.edu.my", "050101070501");
                AddImportedStudent("A501", "skm_h@vitrox.edu.my", "050101070502");
                AddImportedStudent("A502", "skm_i@vitrox.edu.my", "050101070503", status: SKMConstants.StudentStatus_Pending, registrationSubmittedDate: DateTime.Today);
                var rows = new List<SKMStudentImportRowDTO>
                {
                    new() { RowNumber = 2, StudentNumber = "A999", Status = SKMConstants.StudentStatus_Active },
                    new() { RowNumber = 3, StudentNumber = "A501", Status = SKMConstants.StudentStatus_Active },
                    new() { RowNumber = 4, StudentNumber = "A502", Status = SKMConstants.StudentStatus_Active },
                    new() { RowNumber = 5, StudentNumber = "A500", Status = SKMConstants.StudentStatus_Graduated },
                };

                var problems = (await StudentRepository.CheckImport(rows, true, BadgeAndStatus)).ToDictionary(r => r.RowNumber, r => r.Problems);
                var badgeOnly = (await StudentRepository.CheckImport(rows, true, BadgeOnly)).ToDictionary(r => r.RowNumber, r => r.Problems);

                using (new AssertionScope())
                {
                    problems[2].Should().ContainSingle().Which.Should().Contain("No SKM student");
                    problems[3].Should().ContainSingle().Which.Should().Contain("2 SKM students");
                    problems[4].Should().ContainSingle().Which.Should().Contain("Registration Forms");
                    problems[5].Should().BeEmpty();
                    badgeOnly[4].Should().BeEmpty();   // its status isn't being changed
                }
            }

            [Fact]
            public async Task Update_SavesABlankBadgeAsNone_AndRefusesAShortOne()
            {
                var id = AddImportedStudent("A600", "skm_j@vitrox.edu.my", "050101070600");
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
                var id = AddImportedStudent("A700", "skm_k@vitrox.edu.my", "050101070700", status: SKMConstants.StudentStatus_Pending);
                var row = new SKMStudentImportRowDTO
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
                    EduEmail = "skm_k2@vitrox.edu.my",
                    Company = "New Company",
                    Programme = SKMConstants.Programme_SKM,
                    StudentBadge = "0975060999",
                    Status = SKMConstants.StudentStatus_Active
                };

                await StudentRepository.ImportUpdate(new List<SKMStudentImportRowDTO> { row }, AllFields, _userId);

                var s = await StudentRepository.Get(id);
                using (new AssertionScope())
                {
                    s.StudentNumber.Should().Be("A700");
                    s.Name.Should().Be("New Name");
                    s.NRIC.Should().Be("050101070799");
                    s.Mobile.Should().Be("0111111111");
                    s.PersonalEmail.Should().Be("new@gmail.com");
                    s.Gender.Should().Be(SKMConstants.Gender_Female);
                    s.Race.Should().Be("Malay");
                    s.Religion.Should().Be("Islam");
                    s.Address.Should().Be("2 Jalan Dua");
                    s.EmergencyName.Should().Be("New Parent");
                    s.EmergencyRelationship.Should().Be("Mother");
                    s.EmergencyMobile.Should().Be("0122222222");
                    s.EduEmail.Should().Be("skm_k2@vitrox.edu.my");
                    s.Company.Should().Be("New Company");
                    s.StudentBadge.Should().Be("0975060999");
                    s.Status.Should().Be(SKMConstants.StudentStatus_Active);
                    s.ApprovedByUserId.Should().Be(_userId);
                }
            }

            [Fact]
            public async Task ImportUpdate_LeavesUntickedColumnsAsTheyAre_EvenWhenTheFileHasValues()
            {
                var id = AddImportedStudent("A800", "skm_l@vitrox.edu.my", "050101070800");
                var row = Row(2, "A800", "skm_l2@vitrox.edu.my", "050101070899");
                row.Company = "New Company";

                await StudentRepository.ImportUpdate(new List<SKMStudentImportRowDTO> { row }, new[] { nameof(SKMStudentImportRowDTO.Company) }, _userId);

                var s = await StudentRepository.Get(id);
                using (new AssertionScope())
                {
                    s.Company.Should().Be("New Company");
                    s.Name.Should().Be("Existing A800");
                    s.EduEmail.Should().Be("skm_l@vitrox.edu.my");
                    s.NRIC.Should().Be("050101070800");
                }
            }

            [Fact]
            public async Task CheckImport_UpdateExistingChecksATickedColumnOnly_AndTheLoginEmailAndICStayUnique()
            {
                AddImportedStudent("A900", "skm_m@vitrox.edu.my", "050101070900");
                AddImportedStudent("A901", "skm_n@vitrox.edu.my", "050101070901");
                // A901 takes A900's login email and IC, and has a gender the module doesn't store.
                var clash = new SKMStudentImportRowDTO { RowNumber = 2, StudentNumber = "A901", EduEmail = "SKM_M@vitrox.edu.my", NRIC = "050101-07-0900", Gender = "X" };
                // A900 keeps its own login email and IC: not a clash with itself.
                var own = new SKMStudentImportRowDTO { RowNumber = 2, StudentNumber = "A900", EduEmail = "skm_m@vitrox.edu.my", NRIC = "050101070900" };

                var clashAll = (await StudentRepository.CheckImport(new List<SKMStudentImportRowDTO> { clash }, true, AllFields)).Single().Problems;
                var clashBadgeOnly = (await StudentRepository.CheckImport(new List<SKMStudentImportRowDTO> { clash }, true, BadgeOnly)).Single().Problems;
                var ownAll = (await StudentRepository.CheckImport(new List<SKMStudentImportRowDTO> { own }, true, AllFields)).Single().Problems;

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
                AddImportedStudent("A950", "skm_o@vitrox.edu.my", "050101070950");
                var rows = new List<SKMStudentImportRowDTO> { new() { RowNumber = 2, StudentNumber = "A950", Name = "X" } };

                var none = () => StudentRepository.ImportUpdate(rows, NoFields, _userId);
                var onlyTheStudentId = () => StudentRepository.ImportUpdate(rows, new[] { nameof(SKMStudentImportRowDTO.StudentNumber) }, _userId);

                await none.Should().ThrowAsync<InvalidOperationException>();
                await onlyTheStudentId.Should().ThrowAsync<InvalidOperationException>();
            }
        }

        // The one New Student form: the programme picked decides whether the student is created as SKM or DKM.
        public class SKMDKMStudent_Service : SKMTestBase
        {
            public SKMDKMStudent_Service() : base("SKMDKMStudentServiceTests" + Guid.NewGuid()) { }

            private CMS_Business.Services.SKMDKMStudentService Service =>
                new CMS_Business.Services.SKMDKMStudentService(StudentRepository, new DKMStudentRepository(_dbContextFactoryMock, _mapper), ProgrammeRepository, _mapper);

            private static Dictionary<int, string?> NoValues() => new Dictionary<int, string?>();

            private static SKMStudentDTO NewForm(string programme, int? classId = null) => new SKMStudentDTO
            {
                Name = "Aina", NRIC = "010101-07-0101", Mobile = "0123456789", EduEmail = " aina@vitrox.edu.my ",
                Programme = programme, SKMClassId = classId, StudentBadge = "B000000001", Company = "ViTrox", IntakeYear = 2026
            };

            [Fact]
            public async Task Create_PutsADKMProgrammesStudentInTheDKMModule_WithItsClass()
            {
                int dkmClassId;
                using (var context = _dbContextFactoryMock.CreateDbContext())
                {
                    var dkmClass = new DKMClass { Name = "DKM-A", Programme = DKMConstants.Programme_DKM, InstructorId = _instructorId };
                    context.DKMClasses.Add(dkmClass);
                    context.SaveChanges();
                    dkmClassId = dkmClass.Id;
                }

                var id = await Service.Create(NewForm(DKMConstants.Programme_DKM, dkmClassId), NoValues());

                using var check = _dbContextFactoryMock.CreateDbContext();
                var student = check.DKMStudents.Single();
                using (new AssertionScope())
                {
                    student.Id.Should().Be(id);
                    student.Name.Should().Be("Aina");
                    student.EduEmail.Should().Be("aina@vitrox.edu.my");
                    student.Programme.Should().Be(DKMConstants.Programme_DKM);
                    student.DKMClassId.Should().Be(dkmClassId);
                    student.StudentBadge.Should().Be("B000000001");
                    student.Company.Should().Be("ViTrox");
                    student.IntakeYear.Should().Be(2026);
                    check.SKMStudents.Should().BeEmpty();
                }
            }

            [Fact]
            public async Task Create_PutsAnSKMProgrammesStudentInTheSKMModule()
            {
                var classId = AddClass(_instructorId);

                var id = await Service.Create(NewForm(SKMConstants.Programme_SKM, classId), NoValues());

                using var check = _dbContextFactoryMock.CreateDbContext();
                using (new AssertionScope())
                {
                    check.SKMStudents.Single().Id.Should().Be(id);
                    check.SKMStudents.Single().SKMClassId.Should().Be(classId);
                    check.DKMStudents.Should().BeEmpty();
                }
            }

            [Fact]
            public async Task Create_RefusesAProgrammeOfNeitherModule_AndSavesNothing()
            {
                var act = () => Service.Create(NewForm("Diploma in Mechatronics"), NoValues());

                await act.Should().ThrowAsync<InvalidOperationException>();
                using var check = _dbContextFactoryMock.CreateDbContext();
                check.SKMStudents.Should().BeEmpty();
                check.DKMStudents.Should().BeEmpty();
            }

            // The programme's custom fields are filled in on the form too; a bad value stops the student being created.
            [Fact]
            public async Task Create_SavesTheProgrammesCustomFieldValues_AndChecksThemFirst()
            {
                var dkmProgramme = (await ProgrammeRepository.GetAll()).Single(p => p.Name == DKMConstants.Programme_DKM).Id;
                var siteNo = await ProgrammeRepository.CreateField(new SKMDKMProgrammeCustomFieldDTO
                    { SKMDKMProgrammeId = dkmProgramme, FieldName = "Site No", FieldType = SKMDKMConstants.CustomFieldType_Number });

                var badValue = () => Service.Create(NewForm(DKMConstants.Programme_DKM), new Dictionary<int, string?> { [siteNo.Id] = "north" });
                await badValue.Should().ThrowAsync<InvalidOperationException>();
                using (var check = _dbContextFactoryMock.CreateDbContext())
                {
                    check.DKMStudents.Should().BeEmpty();
                }

                var id = await Service.Create(NewForm(DKMConstants.Programme_DKM), new Dictionary<int, string?> { [siteNo.Id] = "7" });

                var values = await new DKMStudentRepository(_dbContextFactoryMock, _mapper).GetCustomFieldValues(new[] { id });
                values.Single().Value.Should().Be("7");
            }
        }

        public class SKMAccess_Helper
        {
            private static ClaimsPrincipal UserWithRoles(params string[] roles) =>
                new ClaimsPrincipal(new ClaimsIdentity(roles.Select(r => new Claim(ClaimTypes.Role, r)), "TestAuth"));

            [Theory]
            [InlineData(true, "SKMStudent")]
            [InlineData(true, "DKMStudent")]
            [InlineData(true, "SKMInstructor")]
            [InlineData(true, "DKMInstructor", "DKMRegistry")]
            [InlineData(true, "SKMInstructor", "SKMRegistry")]
            [InlineData(true, "SKMInstructor", "DKMInstructor")]
            [InlineData(false, "DKMStudent", "Customer")]
            [InlineData(false, "SKMInstructor", "Faculty")]
            [InlineData(false, "SystemAdmin")]
            [InlineData(false, "Student")]
            [InlineData(false)]
            public void IsSKMOnlyUser_IsTrueOnlyWhenEveryRoleIsAnSKMRole(bool expected, params string[] roles)
            {
                SKMAccessHelper.IsSKMOnlyUser(UserWithRoles(roles)).Should().Be(expected);
            }

            [Fact]
            public void IsSKMOnlyUser_IsFalseForAnonymousUsers()
            {
                var anonymous = new ClaimsPrincipal(new ClaimsIdentity(new[] { new Claim(ClaimTypes.Role, "SKMStudent") })); // no auth type = not authenticated
                SKMAccessHelper.IsSKMOnlyUser(anonymous).Should().BeFalse();
            }

            [Theory]
            [InlineData(true, "skm")]
            [InlineData(true, "skmclass/edit/3")]
            [InlineData(true, "SKMMyLeave?x=1")]
            [InlineData(true, "skmstudent?classid=2")]
            [InlineData(true, "dkm")]
            [InlineData(true, "dkmstudent/edit/4")]
            [InlineData(true, "DKMMyLeave")]
            [InlineData(false, "")]
            [InlineData(false, "student")]
            [InlineData(false, "mytimetable/skm")]
            [InlineData(false, "mytimetable/dkm")]
            [InlineData(false, "tvetclass")]
            public void IsSKMPath_OnlyMatchesSKMAndDKMRoutes(bool expected, string path)
            {
                SKMAccessHelper.IsSKMPath(path).Should().Be(expected);
            }

            [Theory]
            [InlineData("skm", "SKMStudent")]
            [InlineData("skm", "SKMInstructor")]
            [InlineData("skm", "SKMRegistry")]
            [InlineData("dkm", "DKMStudent")]
            [InlineData("dkm", "DKMInstructor", "DKMRegistry")]
            [InlineData("skm", "SKMInstructor", "DKMInstructor")]
            public void HomePathFor_SendsUsersWithOnlyDKMRolesToDKM(string expected, params string[] roles)
            {
                SKMAccessHelper.HomePathFor(UserWithRoles(roles)).Should().Be(expected);
            }

            [Theory]
            [InlineData("SKMStudent", null, "skm_ali@vitrox.edu.my")]
            [InlineData("SKMStudent", null, "SKM_Ali@vitrox.edu.my")]
            [InlineData(null, "DKMStudent", "dkm_siti@vitrox.edu.my")]
            [InlineData(null, "DKMStudent", "DKM_Siti@vitrox.edu.my")]
            [InlineData(null, null, "ali.skm_@vitrox.edu.my")]   // must start with the prefix, not just contain it
            [InlineData(null, null, "siti.dkm_@vitrox.edu.my")]
            [InlineData(null, null, "st_ali@vitrox.edu.my")]
            [InlineData(null, null, "")]
            public void StudentRoleForEmail_UsesTheEmailPrefix(string? expectedSKM, string? expectedDKM, string email)
            {
                using (new AssertionScope())
                {
                    SKMConstants.StudentRoleForEmail(email).Should().Be(expectedSKM);
                    DKMConstants.StudentRoleForEmail(email).Should().Be(expectedDKM);
                }
            }

            // The combined SKM / DKM pages show each programme's rows only to its own roles; only its registry (or SystemAdmin) changes them.
            [Theory]
            [InlineData("SKM", "SKM", "SKMRegistry")]
            [InlineData("SKM", "", "SKMInstructor")]
            [InlineData("DKM", "DKM", "DKMRegistry")]
            [InlineData("DKM", "", "DKMInstructor")]
            [InlineData("SKM,DKM", "SKM,DKM", "SystemAdmin")]
            [InlineData("SKM,DKM", "DKM", "SKMInstructor", "DKMRegistry")]
            [InlineData("", "", "SKMStudent", "DKMStudent", "Faculty")]
            public void SKMDKMStaffAccess_SeesAndManagesOnlyItsOwnProgrammes(string sees, string manages, params string[] roles)
            {
                var access = SKMDKMStaffAccess.For(UserWithRoles(roles));

                using (new AssertionScope())
                {
                    string.Join(",", access.Modules).Should().Be(sees);
                    string.Join(",", SKMDKMStaffAccess.Modules_All.Where(access.Manages)).Should().Be(manages);
                    access.IsRegistry.Should().Be(manages != "");
                }
            }

            // Only a module's registry (or SystemAdmin) is offered its active programmes on the New Student form and the import.
            [Theory]
            [InlineData("S1", "SKMRegistry")]
            [InlineData("D1", "DKMRegistry", "SKMInstructor")]
            [InlineData("S1,D1", "SystemAdmin")]
            [InlineData("", "SKMInstructor", "DKMInstructor")]
            public void ManagedProgrammes_AreTheActiveProgrammesOfTheUsersRegistryModules(string expected, params string[] roles)
            {
                var programmes = new List<SKMDKMProgrammeDTO>
                {
                    new SKMDKMProgrammeDTO { Module = SKMDKMConstants.Module_SKM, Name = "S1" },
                    new SKMDKMProgrammeDTO { Module = SKMDKMConstants.Module_SKM, Name = "S2 (retired)", IsActive = false },
                    new SKMDKMProgrammeDTO { Module = SKMDKMConstants.Module_DKM, Name = "D1" }
                };

                string.Join(",", SKMDKMStaffAccess.For(UserWithRoles(roles)).ManagedProgrammes(programmes)).Should().Be(expected);
            }
        }
    }
}
