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
                context.Programmes.AddRange(
                    new Programme { IsActive = true, SchoolId = SKMDKMConstants.ProgrammeSchoolId, ProgrammeType = SKMDKMConstants.Module_SKM, Code = "CIA", Name = SKMConstants.Programme_SKM },
                    new Programme { IsActive = true, SchoolId = SKMDKMConstants.ProgrammeSchoolId, ProgrammeType = SKMDKMConstants.Module_DKM, Code = "CIA", Name = DKMConstants.Programme_DKM });
                context.SaveChanges();
            }

            protected int AddClass(Guid instructorId, bool isActive = true)
            {
                using var context = _dbContextFactoryMock.CreateDbContext();
                var obj = new SKMClass { Name = "CIA-" + Guid.NewGuid().ToString("N")[..6], ProgrammeId = context.Programmes.Single(p => p.Name == SKMConstants.Programme_SKM).Id, InstructorId = instructorId, IsActive = isActive };
                context.SKMClasses.Add(obj);
                context.SaveChanges();
                return obj.Id;
            }

            // An intake (a batch: TVETCompanies with a programme) of the SKM programme, unless another is given.
            protected int AddBatch(string name, int? programmeId = null, bool isActive = true)
            {
                using var context = _dbContextFactoryMock.CreateDbContext();
                var obj = new TVETCompany
                {
                    Name = name,
                    Year = 2026,
                    ProgrammeId = programmeId ?? context.Programmes.Single(p => p.Name == SKMConstants.Programme_SKM).Id,
                    IsActive = isActive
                };
                context.TVETCompanies.Add(obj);
                context.SaveChanges();
                return obj.Id;
            }

            protected int SKMProgrammeId()
            {
                using var context = _dbContextFactoryMock.CreateDbContext();
                return context.Programmes.Single(p => p.Name == SKMConstants.Programme_SKM).Id;
            }

            // A new person (TVETStudents, with an IC number of their own) with an SKM enrollment, in the class if one is given
            // (SKMClassStudents); returns the enrollment's id, which is what SKMStudentId holds.
            protected int AddStudent(int? classId, string status = SKMConstants.StudentStatus_Active, string? eduEmail = null, double leaveQuota = SKMConstants.DefaultLeaveQuota)
            {
                using var context = _dbContextFactoryMock.CreateDbContext();
                var obj = new TVETEnrollment
                {
                    ProgrammeId = context.Programmes.Single(p => p.Name == SKMConstants.Programme_SKM).Id,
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
                    AddToClass(classId.Value, obj.Id);
                }
                return obj.Id;
            }

            protected void AddToClass(int classId, int studentId)
            {
                using var context = _dbContextFactoryMock.CreateDbContext();
                context.SKMClassStudents.Add(new SKMClassStudent { SKMClassId = classId, SKMStudentId = studentId });
                context.SaveChanges();
            }

            // The classes the student is in.
            protected List<int> ClassesOf(int studentId)
            {
                using var context = _dbContextFactoryMock.CreateDbContext();
                return context.SKMClassStudents.Where(cs => cs.SKMStudentId == studentId).Select(cs => cs.SKMClassId).OrderBy(id => id).ToList();
            }

            private static int _lastNric;
            protected static string NewNric() => $"000101-07-{Interlocked.Increment(ref _lastNric):0000}";

            // The SKM enrollments (what the SKMStudents table held before 2026-10).
            protected static IQueryable<TVETEnrollment> SKMEnrollments(ApplicationDbContext context) =>
                context.TVETEnrollments.Where(e => e.Programme!.ProgrammeType == SKMDKMConstants.Module_SKM);

            protected static IQueryable<TVETEnrollment> DKMEnrollments(ApplicationDbContext context) =>
                context.TVETEnrollments.Where(e => e.Programme!.ProgrammeType == SKMDKMConstants.Module_DKM);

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

            // Applies "as of" a fixed day, so the 3-days-before / 1-month-after window doesn't depend on when the tests run.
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
            // A student is in one class per course, so joining this class keeps them in their other classes.
            [Fact]
            public async Task SetClassStudents_AddsTickedStudentsAndTakesUntickedOnesOut_LeavingEveryoneElseAlone()
            {
                var myClass = AddClass(_instructorId);
                var otherClass = AddClass(_otherInstructorId);
                var staying = AddStudent(myClass);
                var removed = AddStudent(myClass);
                var alsoInOther = AddStudent(otherClass);
                var joining = AddStudent(null, status: SKMConstants.StudentStatus_Pending);
                var notListed = AddStudent(myClass);
                var withdrawn = AddStudent(myClass, status: SKMConstants.StudentStatus_Withdraw);

                var changed = await StudentRepository.SetClassStudents(myClass,
                    new[] { staying, removed, alsoInOther, joining, withdrawn },
                    new[] { staying, alsoInOther, joining },
                    _userId);

                var all = (await StudentRepository.GetAll()).ToDictionary(s => s.Id);
                using (new AssertionScope())
                {
                    changed.Should().Be(3);
                    ClassesOf(staying).Should().Equal(myClass);
                    ClassesOf(removed).Should().BeEmpty();
                    ClassesOf(alsoInOther).Should().BeEquivalentTo(new[] { myClass, otherClass });
                    ClassesOf(joining).Should().Equal(myClass);
                    ClassesOf(notListed).Should().Equal(myClass);    // not in the Student List, so untouched
                    ClassesOf(withdrawn).Should().Equal(myClass);    // has left the programme, so stays in their class
                    all[alsoInOther].ClassIds.Should().BeEquivalentTo(new[] { myClass, otherClass });
                    (await StudentRepository.GetClassMembers(myClass)).Select(s => s.Id)
                        .Should().BeEquivalentTo(new[] { staying, alsoInOther, joining, notListed, withdrawn });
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

        // The shared SKM / DKM programme list (SKMDKMProgrammeRepository) and the SKM students' values for its custom fields.
        public class SKMDKMProgramme_Repository : SKMTestBase
        {
            public SKMDKMProgramme_Repository() : base("SKMDKMProgrammeRepositoryTests" + Guid.NewGuid()) { }

            private SKMDKMProgrammeDTO NewProgramme(string module, string name, string code = "P1") =>
                new SKMDKMProgrammeDTO { Module = module, Code = code, Name = name, CreatedByUserId = _userId };

            private SKMDKMProgrammeCustomFieldDTO NewField(int programmeId, string name, string type = SKMDKMConstants.CustomFieldType_Text) =>
                new SKMDKMProgrammeCustomFieldDTO { ProgrammeId = programmeId, FieldName = name, FieldType = type, CreatedByUserId = _userId };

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

            // Since 2026-11-11 a TVET programme is a Programmes row with a ProgrammeType, next to the CMS programmes.
            [Fact]
            public async Task Create_AddsAProgrammesRowWithItsType_AndTheListShowsOnlyTVETProgrammes()
            {
                using (var context = _dbContextFactoryMock.CreateDbContext())
                {
                    context.Programmes.Add(new Programme { Code = "DCS", Name = "Diploma in Computer Science", SchoolId = 3, GradeSchemeId = 1, IsActive = true });
                    context.SaveChanges();
                }

                var created = await ProgrammeRepository.Create(NewProgramme(SKMDKMConstants.Module_SKM, "SKM Welding"));
                var sameNameAsCMS = () => ProgrammeRepository.Create(NewProgramme(SKMDKMConstants.Module_SKM, "diploma in computer science"));

                using var check = _dbContextFactoryMock.CreateDbContext();
                var row = check.Programmes.Single(p => p.Id == created.Id);
                using (new AssertionScope())
                {
                    row.ProgrammeType.Should().Be(SKMDKMConstants.Module_SKM);
                    row.SchoolId.Should().Be(SKMDKMConstants.ProgrammeSchoolId);
                    row.GradeSchemeId.Should().Be(SKMDKMConstants.ProgrammeGradeSchemeId);
                    row.IsActive.Should().BeTrue();
                    (await ProgrammeRepository.GetAll()).Select(p => p.Name).Should().BeEquivalentTo(SKMConstants.Programme_SKM, DKMConstants.Programme_DKM, "SKM Welding");
                    (await ProgrammeRepository.Get(check.Programmes.Single(p => p.Code == "DCS").Id)).Id.Should().Be(0);   // a CMS programme isn't one
                    await sameNameAsCMS.Should().ThrowAsync<InvalidOperationException>();
                }
            }

            // Programmes cascades a delete into CMS tables such as Courses, so a CMS record keeps a TVET programme too.
            [Fact]
            public async Task Delete_RefusesAProgrammeACMSRecordUses()
            {
                var used = await ProgrammeRepository.Create(NewProgramme(SKMDKMConstants.Module_SKM, "SKM Welding"));
                var unused = await ProgrammeRepository.Create(NewProgramme(SKMDKMConstants.Module_DKM, "DKM Welding", code: "P2"));
                using (var context = _dbContextFactoryMock.CreateDbContext())
                {
                    context.Courses.Add(new Course { Code = "W101", Name = "Welding", ProgrammeId = used.Id, IsActive = true });
                    context.SaveChanges();
                }

                var deleteUsed = () => ProgrammeRepository.Delete(used.Id);

                await deleteUsed.Should().ThrowAsync<InvalidOperationException>().WithMessage("*CMS records*");
                (await ProgrammeRepository.Delete(unused.Id)).Should().Be(1);
                using var check = _dbContextFactoryMock.CreateDbContext();
                check.Courses.Should().ContainSingle(c => c.ProgrammeId == used.Id);
            }

            // Students, batches, CUs and classes point at the programme by id (classes stored its name until 2026-11-12), so a
            // programme they take can be renamed. Its module decides which tables they are in, so that never changes.
            [Fact]
            public async Task Update_KeepsTheModule_AndRenamesAProgrammeThatClassesAndStudentsTake()
            {
                var taken = (await ProgrammeRepository.GetAll()).Single(p => p.Name == SKMConstants.Programme_SKM);
                var classId = AddClass(_instructorId);
                var other = await ProgrammeRepository.Create(NewProgramme(SKMDKMConstants.Module_SKM, "SKM Welding"));
                using (var context = _dbContextFactoryMock.CreateDbContext())
                {
                    var person = new TVETStudent { Name = "Welder", NRIC = NewNric(), Mobile = "0123456789" };
                    person.Enrollments.Add(new TVETEnrollment { ProgrammeId = other.Id, Status = SKMConstants.StudentStatus_Active });
                    context.TVETStudents.Add(person);
                    context.SaveChanges();
                }

                taken.Name = "SKM II & III 2027";
                var renamed = await ProgrammeRepository.Update(taken);

                other.Name = "SKM Welding L2";
                other.Module = SKMDKMConstants.Module_DKM;
                other.IsActive = false;
                var updated = await ProgrammeRepository.Update(other);

                using (new AssertionScope())
                {
                    renamed.Name.Should().Be("SKM II & III 2027");
                    (await ClassRepository.Get(classId)).Programme.Should().Be("SKM II & III 2027");
                    updated.Name.Should().Be("SKM Welding L2");
                    updated.Module.Should().Be(SKMDKMConstants.Module_SKM);
                    (await ProgrammeRepository.GetActiveNames(SKMDKMConstants.Module_SKM)).Should().Equal("SKM II & III 2027");
                    (await ProgrammeRepository.GetActiveNames(SKMDKMConstants.Module_DKM)).Should().Equal(DKMConstants.Programme_DKM);
                }
            }

            // SKM / DKM custom fields are ProgrammeCustomFields rows, like a CMS programme's (since 2026-11-12). A field with
            // values can't be deleted from either page, and a CMS enrollment's value counts too.
            [Fact]
            public async Task CustomFields_AreProgrammeCustomFieldsRows_AndAFieldWithValuesIsNeverDeleted()
            {
                var programmeId = (await ProgrammeRepository.GetAll()).Single(p => p.Name == SKMConstants.Programme_SKM).Id;
                var used = await ProgrammeRepository.CreateField(new SKMDKMProgrammeCustomFieldDTO { ProgrammeId = programmeId, FieldName = "Shoe size", FieldType = SKMDKMConstants.CustomFieldType_Number });
                var cmsUsed = await ProgrammeRepository.CreateField(new SKMDKMProgrammeCustomFieldDTO { ProgrammeId = programmeId, FieldName = "Hostel", FieldType = SKMDKMConstants.CustomFieldType_Text });
                var unused = await ProgrammeRepository.CreateField(new SKMDKMProgrammeCustomFieldDTO { ProgrammeId = programmeId, FieldName = "Remark", FieldType = SKMDKMConstants.CustomFieldType_Text });
                var student = AddStudent(null);
                using (var context = _dbContextFactoryMock.CreateDbContext())
                {
                    context.SKMStudentCustomFieldValues.Add(new SKMStudentCustomFieldValue { SKMStudentId = student, ProgrammeCustomFieldId = used.Id, Value = "42" });
                    context.EnrollmentCustomFieldValues.Add(new EnrollmentCustomFieldValue { EnrollmentId = 1, ProgrammeCustomFieldId = cmsUsed.Id, Value = "A" });
                    context.SaveChanges();
                }
                var cmsFields = new ProgrammeCustomFieldRepository(_dbContextFactoryMock, _mapper);

                using (new AssertionScope())
                {
                    using (var context = _dbContextFactoryMock.CreateDbContext())
                    {
                        context.ProgrammeCustomFields.Where(f => f.ProgrammeId == programmeId).Select(f => f.FieldName)
                            .Should().BeEquivalentTo("Shoe size", "Hostel", "Remark");
                    }
                    (await cmsFields.Delete(used.Id)).Should().Be(-1);
                    (await ProgrammeRepository.DeleteField(used.Id)).Should().Be(-1);
                    (await ProgrammeRepository.DeleteField(cmsUsed.Id)).Should().Be(-1);
                    (await ProgrammeRepository.DeleteField(unused.Id)).Should().Be(1);
                    (await ProgrammeRepository.GetFields(programmeId)).Select(f => f.FieldName).Should().BeEquivalentTo("Shoe size", "Hostel");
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
            public void CannotApplyReason_OpensThreeDaysBeforeTheClassAndClosesOneWeekAfter()
            {
                string? On(DateTime today) => SKMLeaveApplicationRepository.CannotApplyReason(ClassDay, today, null, null);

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
                await ApplyOn(ClassDay.AddDays(-14), NewLeave(studentId), pendingLeave.Id);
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
            public void LateDays_IsHalfADayForEveryThreeLateSessions()
            {
                using (new AssertionScope())
                {
                    SKMConstants.LateDays(0).Should().Be(0);
                    SKMConstants.LateDays(2).Should().Be(0);
                    SKMConstants.LateDays(3).Should().Be(0.5);
                    SKMConstants.LateDays(5).Should().Be(0.5);
                    SKMConstants.LateDays(6).Should().Be(1);
                }
            }

            [Fact]
            public async Task GetLeaveBalance_TakesHalfADayForEveryThreeLateSessions_EachSessionCounting()
            {
                var classId = AddClass(_instructorId);
                var studentId = AddStudent(classId, leaveQuota: 9);
                for (var week = 1; week <= 3; week++)                                             // late for both sessions of 3 days: 6 lates
                {
                    foreach (var session in SKMConstants.AttendanceSessions_All)
                    {
                        MarkAttendance((await CreateSession(classId, ClassDay.AddDays(-7 * week), session)).Id, studentId, SKMConstants.AttendanceStatus_Late);
                    }
                }
                var onLeave = await CreateSession(classId, ClassDay);                             // late for a class on approved leave: counted once, as leave
                await LeaveRepository.Decide((await ApplyOn(ClassDay, NewLeave(studentId), onLeave.Id)).Single().Id, true, null, _userId);
                MarkAttendance(onLeave.Id, studentId, SKMConstants.AttendanceStatus_Late);

                var balance = await LeaveRepository.GetLeaveBalance(studentId);

                using (new AssertionScope())
                {
                    balance.LateSessions.Should().Be(6);
                    balance.LateDays.Should().Be(1);
                    balance.DaysTaken.Should().Be(0.5);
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

        public class SKMAttendance_Repository : SKMTestBase
        {
            public SKMAttendance_Repository() : base("SKMAttendanceRepositoryTests" + Guid.NewGuid()) { }

            // Mondays and Wednesdays, both sessions, 2 to 6 Nov 2026 (4 sessions).
            private static SKMDKMTimetableTemplateDTO MonWedTemplate() => new SKMDKMTimetableTemplateDTO
            {
                Days = new List<DayOfWeek> { DayOfWeek.Monday, DayOfWeek.Wednesday },
                Sessions = SKMConstants.AttendanceSessions_All.ToList(),
                StartDate = new DateTime(2026, 11, 2),
                EndDate = new DateTime(2026, 11, 6),
                Topic = "Technical drawing"
            };

            // A class of a new batch running from start to end.
            private int ClassInBatch(DateTime start, DateTime end)
            {
                var batchId = AddBatch("ADI SKM B" + Guid.NewGuid().ToString("N")[..4]);
                using var context = _dbContextFactoryMock.CreateDbContext();
                var batch = context.TVETCompanies.Single(b => b.Id == batchId);
                batch.StartDate = start;
                batch.EndDate = end;
                var obj = new SKMClass { Name = "CIA-" + Guid.NewGuid().ToString("N")[..6], ProgrammeId = context.Programmes.Single(p => p.Name == SKMConstants.Programme_SKM).Id, InstructorId = _instructorId, IsActive = true, TVETCompanyId = batchId };
                context.SKMClasses.Add(obj);
                context.SaveChanges();
                return obj.Id;
            }

            [Fact]
            public async Task CreateFromTimetable_AddsTheNewSessionsWithTheirStudents_AndKeepsTheOnesAlreadyThere()
            {
                var classId = AddClass(_instructorId);
                AddStudent(classId);
                AddStudent(classId);
                AddStudent(classId, SKMConstants.StudentStatus_Pending);
                var existing = await CreateSession(classId, new DateTime(2026, 11, 4), SKMConstants.AttendanceSession_Morning);

                var result = await SessionRepository.CreateFromTimetable(classId, MonWedTemplate(), _userId);
                var sessions = (await SessionRepository.GetAllByClassId(classId)).ToList();
                var again = () => SessionRepository.CreateFromTimetable(classId, MonWedTemplate(), _userId);

                using (new AssertionScope())
                {
                    result.Created.Should().Be(3);
                    result.Students.Should().Be(2);
                    sessions.Should().HaveCount(4);
                    sessions.Where(s => s.Id != existing.Id).Should().OnlyContain(s => s.TotalStudents == 2 && s.Topic == "Technical drawing");
                    sessions.Single(s => s.Id == existing.Id).Topic.Should().BeNull();
                    await again.Should().ThrowAsync<InvalidOperationException>();   // nothing new to add
                }
            }

            [Fact]
            public async Task CreateFromTimetable_SkipsPublicHolidays_AndRefusesAnInactiveClass()
            {
                using (var context = _dbContextFactoryMock.CreateDbContext())
                {
                    context.PublicHolidays.Add(new PublicHoliday { HolidayName = "Deepavali", Day = "Wednesday", StartDate = new DateTime(2026, 11, 4) });
                    context.SaveChanges();
                }
                var classId = AddClass(_instructorId);

                var result = await SessionRepository.CreateFromTimetable(classId, MonWedTemplate(), _userId);
                var inactive = () => SessionRepository.CreateFromTimetable(AddClass(_instructorId, isActive: false), MonWedTemplate(), _userId);

                using (new AssertionScope())
                {
                    result.Created.Should().Be(2);
                    result.HolidayCount.Should().Be(2);
                    (await SessionRepository.GetAllByClassId(classId)).Should().OnlyContain(s => s.SessionDate == new DateTime(2026, 11, 2));
                    await inactive.Should().ThrowAsync<InvalidOperationException>();
                }
            }

            [Fact]
            public async Task NewTimetableTemplate_RunsFromTheBatchsStartOrToday_UntilTheBatchsEnd()
            {
                var future = await SessionRepository.NewTimetableTemplate(ClassInBatch(new DateTime(2027, 1, 4), new DateTime(2027, 6, 30)), ClassDay);
                var running = await SessionRepository.NewTimetableTemplate(ClassInBatch(new DateTime(2026, 1, 12), new DateTime(2027, 6, 11)), ClassDay);
                var noBatch = await SessionRepository.NewTimetableTemplate(AddClass(_instructorId), ClassDay);

                using (new AssertionScope())
                {
                    future.StartDate.Should().Be(new DateTime(2027, 1, 4));
                    future.EndDate.Should().Be(new DateTime(2027, 6, 30));
                    running.StartDate.Should().Be(ClassDay);
                    running.EndDate.Should().Be(new DateTime(2027, 6, 11));
                    noBatch.StartDate.Should().Be(ClassDay);
                    noBatch.EndDate.Should().Be(ClassDay.AddMonths(3));
                    future.Sessions.Should().Equal(SKMConstants.AttendanceSessions_All);
                    future.Days.Should().BeEmpty();
                }
            }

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
                var tooOld = await CreateSession(classId, ClassDay.AddDays(-8));     // its leave closed yesterday
                var recent = await CreateSession(classId, ClassDay.AddDays(-7));     // today is its last day for leave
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

            // A class of the batch taught by the instructor.
            private int ClassOfBatch(int batchId, Guid instructorId)
            {
                using var context = _dbContextFactoryMock.CreateDbContext();
                var obj = new SKMClass { Name = "CIA-" + Guid.NewGuid().ToString("N")[..6], ProgrammeId = context.Programmes.Single(p => p.Name == SKMConstants.Programme_SKM).Id, InstructorId = instructorId, IsActive = true, TVETCompanyId = batchId };
                context.SKMClasses.Add(obj);
                context.SaveChanges();
                return obj.Id;
            }

            private int StudentOfBatch(int batchId, int classId, string status = SKMConstants.StudentStatus_Active)
            {
                var studentId = AddStudent(classId, status);
                using var context = _dbContextFactoryMock.CreateDbContext();
                context.TVETEnrollments.Single(e => e.Id == studentId).CompanyId = batchId;
                context.SaveChanges();
                return studentId;
            }

            // Student Module Attendance: each Active student of the batch in each of their classes, counting only the sessions held
            // so far. Approved leave stays an absence (also counted as on leave), and an instructor sees only their own classes.
            [Fact]
            public async Task GetStudentClassAttendance_CountsEachActiveStudentsHeldSessionsPerClass_AndAnInstructorSeesOnlyTheirClasses()
            {
                var batchId = AddBatch("ADI SKM B" + Guid.NewGuid().ToString("N")[..4]);
                var mine = ClassOfBatch(batchId, _instructorId);
                var other = ClassOfBatch(batchId, _otherInstructorId);
                var ali = StudentOfBatch(batchId, mine);
                AddToClass(other, ali);
                StudentOfBatch(batchId, mine, SKMConstants.StudentStatus_Withdraw);
                AddStudent(mine);                                                                 // in the class, not the batch

                var present = await CreateSession(mine, ClassDay.AddDays(-7), SKMConstants.AttendanceSession_Morning);
                var late = await CreateSession(mine, ClassDay.AddDays(-7), SKMConstants.AttendanceSession_Afternoon);
                var onLeave = await CreateSession(mine, ClassDay.AddDays(-14));
                await CreateSession(mine, ClassDay.AddDays(-21));                                 // held, not marked yet
                await CreateSession(mine, ClassDay.AddDays(7));                                   // not held yet
                var otherSession = await CreateSession(other, ClassDay.AddDays(-7));
                MarkAttendance(present.Id, ali, SKMConstants.AttendanceStatus_Present);
                MarkAttendance(late.Id, ali, SKMConstants.AttendanceStatus_Late);
                var leave = (await ApplyOn(ClassDay.AddDays(-14), NewLeave(ali), onLeave.Id)).Single();
                await LeaveRepository.Decide(leave.Id, true, null, _userId);
                MarkAttendance(onLeave.Id, ali, SKMConstants.AttendanceStatus_Absent);
                MarkAttendance(otherSession.Id, ali, SKMConstants.AttendanceStatus_Present);

                var registry = (await AttendanceRepository.GetStudentClassAttendance(batchId, null, ClassDay)).ToList();
                var instructor = (await AttendanceRepository.GetStudentClassAttendance(batchId, _instructorId, ClassDay)).ToList();
                var inMine = registry.Single(r => r.ClassId == mine);

                using (new AssertionScope())
                {
                    registry.Should().OnlyContain(r => r.StudentId == ali && r.Module == SKMDKMConstants.Module_SKM);
                    registry.Select(r => r.ClassId).Should().BeEquivalentTo(new[] { mine, other });
                    instructor.Select(r => r.ClassId).Should().Equal(mine);
                    inMine.Sessions.Should().Be(4);
                    (inMine.Present, inMine.Late, inMine.Absent, inMine.OnLeave, inMine.Unmarked).Should().Be((1, 1, 1, 1, 1));
                    inMine.PercentagePresent.Should().Be(66.67);                                  // Present and Late of the 3 marked
                    inMine.PercentageAbsent.Should().Be(33.33);
                    registry.Single(r => r.ClassId == other).PercentagePresent.Should().Be(100);
                    (await AttendanceRepository.GetAllByStudentInClass(ali, other)).Select(a => a.SKMAttendanceSessionId).Should().Equal(otherSession.Id);
                    (await AttendanceRepository.GetAllByStudent(ali)).Should().HaveCount(6);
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
            public async Task LatenessCountsTowardsTheLetters_TheSameAsTheLeaveBalance()
            {
                var classId = AddClass(_instructorId);
                var studentId = AddStudent(classId);
                await AddAbsentSessions(classId, studentId, 5);                                   // 2.5 days without leave
                for (var week = 1; week <= 3; week++)                                             // 3 late sessions: 0.5 day
                {
                    MarkAttendance((await CreateSession(classId, ClassDay.AddDays(7 * week))).Id, studentId, SKMConstants.AttendanceStatus_Late);
                }

                var summary = await WarningLetterRepository.GetAbsenceSummary(studentId);
                var balance = await LeaveRepository.GetLeaveBalance(studentId);

                using (new AssertionScope())
                {
                    summary.LateSessions.Should().Be(3);
                    summary.LateDays.Should().Be(0.5);
                    summary.AbsenceDays.Should().Be(3);
                    summary.AbsenceDays.Should().Be(balance.AbsenceDays);
                    summary.NextLetterDue.Should().BeTrue();                                     // the First Reminder is due at 3 days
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

                var r1Letter = Letter(studentId, SKMConstants.WarningLetter_R1);
                r1Letter.PdfFileName = "skm_letter/0a1b/First_Reminder_14-11-2026_STUDENT.pdf";
                var r1 = await WarningLetterRepository.Create(r1Letter);
                var twice = () => WarningLetterRepository.Create(Letter(studentId, SKMConstants.WarningLetter_R1));

                using (new AssertionScope())
                {
                    r1.Id.Should().NotBe(0);
                    r1.AbsenceDaysAtSend.Should().Be(3);
                    r1.SKMClassId.Should().Be(classId);
                    (await WarningLetterRepository.GetAllByStudent(studentId)).Single().PdfFileName.Should().Be(r1Letter.PdfFileName);   // the dashboard links to it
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
                    resubmitted.Qualifications.Select(q => q.SchoolName).Should().Equal("SMK DUA");
                    resubmitted.Siblings.Should().BeEmpty();
                }
            }

            [Fact]
            public async Task AFormSentBackForCorrection_ComesBackWithEveryAnswer_AndTheNoteUnderItsSection()
            {
                var first = await StudentRepository.SubmitRegistration(CompleteForm(), LoginEmail, _userId);
                var remarks = CMS_Business.Services.SKMDKMRegistrationCorrections.Compose(new Dictionary<string, string?> { ["Section 1"] = "Wrong date of birth." }, null);
                await StudentRepository.DecideRegistration(first.Id, false, new SKMStudentDTO { StatusRemarks = remarks, LeaveQuota = 9 }, _userId);

                var sentBack = await StudentRepository.GetRegistration(first.Id);

                using (new AssertionScope())
                {
                    sentBack.Status.Should().Be(SKMConstants.StudentStatus_Rejected);
                    sentBack.Name.Should().Be("ALI BIN ABU");
                    sentBack.Address.Should().Be("1 JALAN SATU");
                    sentBack.PhotoFileName.Should().Be("photo.jpg");
                    sentBack.ICCopyFileName.Should().Be("ic.pdf");
                    sentBack.Sponsorship.Should().Be(SKMConstants.Sponsorship_Company);
                    sentBack.Qualifications.Select(q => q.SchoolName).Should().Equal("SMK SATU");
                    sentBack.Siblings.Select(s => s.Name).Should().Equal("SITI");
                    CMS_Business.Services.SKMDKMRegistrationCorrections.NoteFor(sentBack.StatusRemarks, "Section 1").Should().Be("Wrong date of birth.");
                }
            }

            [Fact]
            public async Task SubmitRegistration_StoresTypedTextInCapitals_ButNotEmailsChoicesOrFiles()
            {
                var form = CompleteForm();
                form.PersonalEmail = "Ali.Abu@Gmail.com";
                form.EmergencyEmail = "Abu.Bakar@Example.com";
                form.EmergencyOccupation = "Teacher";

                var saved = await StudentRepository.SubmitRegistration(form, LoginEmail, _userId);

                using (new AssertionScope())
                {
                    saved.Name.Should().Be("ALI BIN ABU");
                    saved.EmergencyName.Should().Be("ABU BIN BAKAR");
                    saved.EmergencyOccupation.Should().Be("TEACHER");
                    saved.PersonalEmail.Should().Be("Ali.Abu@Gmail.com");
                    saved.EmergencyEmail.Should().Be("Abu.Bakar@Example.com");
                    saved.EduEmail.Should().Be(LoginEmail);
                    saved.Gender.Should().Be("Male");
                    saved.EmergencyRelationship.Should().Be("Father");
                    saved.Programme.Should().Be(SKMConstants.Programme_SKM);
                    saved.PhotoFileName.Should().Be("photo.jpg");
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
            public async Task DecideRegistration_ApprovalMakesTheStudentActive_WithOfficeUseIntakeAndNumber()
            {
                var batchId = AddBatch("ADI SKM B6");
                var first = await StudentRepository.SubmitRegistration(CompleteForm(), LoginEmail, _userId);

                var approved = await StudentRepository.DecideRegistration(first.Id, true, new SKMStudentDTO
                {
                    StudentNumber = "SKM2026001",
                    BatchId = batchId,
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
                    approved.BatchId.Should().Be(batchId);
                    approved.BatchName.Should().Be("ADI SKM B6");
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
            private const string ImportIntake = "ADI SKM B6";
            private const string OtherIntake = "ADI SKM B7";
            private readonly int _importBatchId;
            private readonly int _otherBatchId;

            // The intakes the rows' Intake column names (a row's intake must be an active batch of its SKM programme).
            public SKMImport_Repository() : base("SKMImportRepositoryTests" + Guid.NewGuid())
            {
                _importBatchId = AddBatch(ImportIntake);
                _otherBatchId = AddBatch(OtherIntake);
            }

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
                BatchName = ImportIntake,
                Programme = SKMConstants.Programme_SKM,
                StudentNumber = studentId
            };

            private int AddImportedStudent(string studentNumber, string eduEmail, string nric, string status = SKMConstants.StudentStatus_Active, DateTime? registrationSubmittedDate = null)
            {
                using var context = _dbContextFactoryMock.CreateDbContext();
                var obj = new TVETEnrollment
                {
                    ProgrammeId = SKMProgrammeId(),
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
                    all["A200"].BatchId.Should().Be(_importBatchId);
                    all["A200"].BatchName.Should().Be(ImportIntake);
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
                    context.TVETEnrollments.Single(s => s.Id == second).StudentBadge = "1111111111";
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
                    BatchName = OtherIntake,
                    DateOfBirth = "5/1/2005",
                    Nationality = "Malaysian",
                    Postcode = "11900",
                    State = "Pulau Pinang",
                    Sponsorship = "Self Pay",
                    IntakeYear = "2026",
                    IntakeMonth = "apr",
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
                    s.BatchId.Should().Be(_otherBatchId);
                    s.DateOfBirth.Should().Be(new DateTime(2005, 1, 5));
                    s.Nationality.Should().Be("Malaysian");
                    s.Postcode.Should().Be("11900");
                    s.State.Should().Be("Pulau Pinang");
                    s.Sponsorship.Should().Be(SKMConstants.Sponsorship_SelfPay);
                    s.IntakeYear.Should().Be(2026);
                    s.IntakeMonth.Should().Be("April");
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
                row.BatchName = OtherIntake;

                await StudentRepository.ImportUpdate(new List<SKMStudentImportRowDTO> { row }, new[] { nameof(SKMStudentImportRowDTO.BatchName) }, _userId);

                var s = await StudentRepository.Get(id);
                using (new AssertionScope())
                {
                    s.BatchId.Should().Be(_otherBatchId);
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
        public class SKMImport_IntakeAndPending : SKMTestBase
        {
            public SKMImport_IntakeAndPending() : base("SKMImportIntakeTests" + Guid.NewGuid()) { }

            private static SKMStudentImportRowDTO Row(int rowNumber, string? studentId, string eduEmail, string nric, string intake, string? status = null) => new SKMStudentImportRowDTO
            {
                RowNumber = rowNumber, Name = "Student " + nric, NRIC = nric, Mobile = "0123456789", EduEmail = eduEmail,
                BatchName = intake, Programme = SKMConstants.Programme_SKM, StudentNumber = studentId, Status = status
            };

            // A row's Intake is the student's batch. Classes (one per course) are filled on the class page, never by the import.
            [Fact]
            public async Task ImportNew_PutsTheStudentInTheIntake_AndInNoClass()
            {
                var batchId = AddBatch("ADI SKM B6");
                AddClass(_instructorId);

                await StudentRepository.ImportNew(new List<SKMStudentImportRowDTO> { Row(2, "A1", "skm_a1@vitrox.edu.my", "050101071001", "adi skm b6") }, _userId);

                using var check = _dbContextFactoryMock.CreateDbContext();
                var enrollment = check.TVETEnrollments.Single();
                using (new AssertionScope())
                {
                    enrollment.CompanyId.Should().Be(batchId);
                    check.SKMClassStudents.Should().BeEmpty();
                }
            }

            [Fact]
            public async Task CheckImport_RefusesAnIntakeThatIsntAnActiveBatchOfTheProgramme_AndAStudentIdOnlyAPendingStudentMayLack()
            {
                AddBatch("ADI SKM B7");
                AddBatch("ADI SKM B8", isActive: false);
                using (var context = _dbContextFactoryMock.CreateDbContext())
                {
                    // A batch of the DKM programme: not one of an SKM row's intakes.
                    context.TVETCompanies.Add(new TVETCompany { Name = "ADI DKM B1", Year = 2026, ProgrammeId = context.Programmes.Single(p => p.Name == DKMConstants.Programme_DKM).Id });
                    context.SaveChanges();
                }
                var rows = new List<SKMStudentImportRowDTO>
                {
                    Row(2, "A1", "skm_a1@vitrox.edu.my", "050101071001", "ADI SKM B9"),                                  // no such intake
                    Row(3, null, "skm_a2@vitrox.edu.my", "050101071002", "ADI SKM B7"),                                  // Active without ID
                    Row(4, null, "skm_a3@vitrox.edu.my", "050101071003", "ADI SKM B7", SKMConstants.StudentStatus_Pending), // an applicant
                    Row(5, "A4", "skm_a4@vitrox.edu.my", "050101071004", "ADI SKM B8"),                                  // retired intake
                    Row(6, "A5", "skm_a5@vitrox.edu.my", "050101071005", "ADI DKM B1"),                                  // a DKM intake
                };

                var result = await StudentRepository.CheckImport(rows, false, new string[0]);

                using (new AssertionScope())
                {
                    result[0].Problems.Should().ContainSingle().Which.Should().Contain("\"ADI SKM B9\" is not an active SKM batch");
                    result[1].Problems.Should().ContainSingle().Which.Should().Contain("only be blank for a Pending student");
                    result[2].Problems.Should().BeEmpty();
                    result[3].Problems.Should().ContainSingle().Which.Should().Contain("\"ADI SKM B8\" is not an active SKM batch");
                    result[4].Problems.Should().ContainSingle().Which.Should().Contain("\"ADI DKM B1\" is not an active SKM batch");
                }
                (await StudentRepository.ImportNew(new List<SKMStudentImportRowDTO> { rows[2] }, _userId)).Should().Be(1);
            }

            // Batch names carry their year since 2026-10-28; a name without it (an older file) is read while only one year has it.
            [Fact]
            public async Task ImportNew_ReadsABatchNameWithoutItsYear_WhileOnlyOneYearHasIt()
            {
                var batchId = AddBatch("ADI SKM B6/26");
                AddBatch("ADI SKM B7/26");
                AddBatch("ADI SKM B7/27");
                var rows = new List<SKMStudentImportRowDTO>
                {
                    Row(2, "A1", "skm_a1@vitrox.edu.my", "050101071001", "adi skm b6"),
                    Row(3, "A2", "skm_a2@vitrox.edu.my", "050101071002", "ADI SKM B7"),
                };

                var result = await StudentRepository.CheckImport(rows, false, new string[0]);

                using (new AssertionScope())
                {
                    result[0].Problems.Should().BeEmpty();
                    result[0].BatchName.Should().Be("ADI SKM B6/26");
                    result[1].Problems.Should().ContainSingle().Which.Should().Be("Batch \"ADI SKM B7\" is in more than one year. Write it with its year: ADI SKM B7/26 or ADI SKM B7/27.");
                }
                (await StudentRepository.ImportNew(new List<SKMStudentImportRowDTO> { Row(2, "A1", "skm_a1@vitrox.edu.my", "050101071001", "ADI SKM B6") }, _userId)).Should().Be(1);
                using var check = _dbContextFactoryMock.CreateDbContext();
                check.TVETEnrollments.Single().CompanyId.Should().Be(batchId);
            }

            // A second SKM programme's batch isn't an intake of the first programme's students.
            [Fact]
            public async Task CheckImport_RefusesABatchOfAnotherSKMProgramme()
            {
                int otherProgrammeId;
                using (var context = _dbContextFactoryMock.CreateDbContext())
                {
                    var other = new Programme { IsActive = true, SchoolId = SKMDKMConstants.ProgrammeSchoolId, ProgrammeType = SKMDKMConstants.Module_SKM, Code = "MEC", Name = "SKM Mechatronics" };
                    context.Programmes.Add(other);
                    context.SaveChanges();
                    otherProgrammeId = other.Id;
                }
                AddBatch("ADI SKM M1", otherProgrammeId);

                var result = await StudentRepository.CheckImport(new List<SKMStudentImportRowDTO> { Row(2, "A1", "skm_a1@vitrox.edu.my", "050101071001", "ADI SKM M1") }, false, new string[0]);

                result[0].Problems.Should().ContainSingle().Which.Should().Contain("is a batch of SKM Mechatronics, not of " + SKMConstants.Programme_SKM);
            }
        }

        // Delete only removes records that carry no history yet; anything with attendance, leave or letters is refused.
        public class SKMDelete_Repository : SKMTestBase
        {
            public SKMDelete_Repository() : base("SKMDeleteRepositoryTests" + Guid.NewGuid()) { }

            [Fact]
            public async Task ClassDelete_RemovesAClassWithoutSessions_WithItsStudentList_ButRefusesOneWithSessions()
            {
                var unused = AddClass(_instructorId);
                var used = AddClass(_instructorId);
                var student = AddStudent(unused);
                AddToClass(used, student);
                await CreateSession(used, ClassDay);

                var deleted = await ClassRepository.Delete(unused);
                var refused = () => ClassRepository.Delete(used);

                using (new AssertionScope())
                {
                    deleted.Should().BeGreaterThan(0);
                    (await ClassRepository.Get(unused)).Id.Should().Be(0);
                    ClassesOf(student).Should().Equal(used);
                    await refused.Should().ThrowAsync<InvalidOperationException>().WithMessage("*attendance sessions*");
                    (await ClassRepository.Get(used)).Id.Should().Be(used);
                    (await ClassRepository.Delete(999)).Should().Be(0);
                }
            }

            [Fact]
            public async Task StudentDelete_RemovesAStudentWithoutHistory_AndTheirPersonWhenNothingElseIsLeft()
            {
                var classId = AddClass(_instructorId);
                var student = AddStudent(classId);
                int personId;
                using (var context = _dbContextFactoryMock.CreateDbContext())
                {
                    var field = new ProgrammeCustomField { ProgrammeId = SKMProgrammeId(), FieldName = "Shirt size" };
                    context.ProgrammeCustomFields.Add(field);
                    context.SaveChanges();
                    context.SKMStudentCustomFieldValues.Add(new SKMStudentCustomFieldValue { SKMStudentId = student, ProgrammeCustomFieldId = field.Id, Value = "M" });
                    context.TVETStudentQualifications.Add(new TVETStudentQualification { TVETStudentId = context.TVETEnrollments.Single(e => e.Id == student).TVETStudentId, SchoolName = "SMK" });
                    context.SaveChanges();
                    personId = context.TVETEnrollments.Single(e => e.Id == student).TVETStudentId;
                }

                await StudentRepository.Delete(student);

                using var check = _dbContextFactoryMock.CreateDbContext();
                using (new AssertionScope())
                {
                    check.TVETEnrollments.Any(e => e.Id == student).Should().BeFalse();
                    check.TVETStudents.Any(p => p.Id == personId).Should().BeFalse();
                    check.SKMClassStudents.Any(cs => cs.SKMStudentId == student).Should().BeFalse();
                    check.SKMStudentCustomFieldValues.Any(v => v.SKMStudentId == student).Should().BeFalse();
                    check.TVETStudentQualifications.Any(q => q.TVETStudentId == personId).Should().BeFalse();
                }
            }

            [Fact]
            public async Task StudentDelete_KeepsAPersonWithAnotherEnrollment_AndRefusesAStudentWithAttendance()
            {
                var classId = AddClass(_instructorId);
                var withKYouth = AddStudent(null);
                var attended = AddStudent(classId);
                int personId;
                using (var context = _dbContextFactoryMock.CreateDbContext())
                {
                    personId = context.TVETEnrollments.Single(e => e.Id == withKYouth).TVETStudentId;
                    context.TVETEnrollments.Add(new TVETEnrollment { TVETStudentId = personId, Status = TVETConstants.EnrollmentStatus_Graduated });
                    context.SaveChanges();
                }
                var session = await CreateSession(classId, ClassDay);
                MarkAttendance(session.Id, attended, SKMConstants.AttendanceStatus_Present);

                await StudentRepository.Delete(withKYouth);
                var refused = () => StudentRepository.Delete(attended);

                using (new AssertionScope())
                {
                    using (var check = _dbContextFactoryMock.CreateDbContext())
                    {
                        check.TVETEnrollments.Any(e => e.Id == withKYouth).Should().BeFalse();
                        check.TVETStudents.Any(p => p.Id == personId).Should().BeTrue();
                    }
                    await refused.Should().ThrowAsync<InvalidOperationException>().WithMessage("*attendance*Change their status*");
                    (await StudentRepository.Get(attended)).Id.Should().Be(attended);
                }
            }
        }

        // A programme's leave quota and attendance-letter days (Programme page): students without a quota of their own and
        // every student's letters follow them; a blank value follows the module's default.
        public class SKMProgrammePolicy_Repository : SKMTestBase
        {
            public SKMProgrammePolicy_Repository() : base("SKMProgrammePolicyTests" + Guid.NewGuid()) { }

            private SKMDKMProgrammePolicyDTO Policy(double? leaveQuota, params (string Type, double Days)[] letters)
            {
                var policy = new SKMDKMProgrammePolicyDTO { ProgrammeId = SKMProgrammeId(), LeaveQuota = leaveQuota, UpdatedByUserId = _userId };
                policy.Letters = SKMConstants.WarningLetters_All.Select(t => new SKMDKMLetterThresholdDTO
                {
                    LetterType = t,
                    Days = letters.Where(l => l.Type == t).Select(l => (double?)l.Days).FirstOrDefault()
                }).ToList();
                return policy;
            }

            // A student who follows the programme's quota (no quota of their own).
            private int StudentFollowingTheProgramme(int? classId = null)
            {
                var id = AddStudent(classId);
                using var context = _dbContextFactoryMock.CreateDbContext();
                context.TVETEnrollments.Single(e => e.Id == id).LeaveQuota = null;
                context.SaveChanges();
                return id;
            }

            [Fact]
            public async Task SavePolicy_KeepsTheProgrammesValues_AndABlankFollowsTheDefault()
            {
                var saved = await ProgrammeRepository.SavePolicy(Policy(12, (SKMConstants.WarningLetter_W1, 5)));

                using (new AssertionScope())
                {
                    saved!.LeaveQuota.Should().Be(12);
                    saved.DefaultLeaveQuota.Should().Be(SKMConstants.DefaultLeaveQuota);
                    saved.Letters.Select(l => l.LetterType).Should().Equal(SKMConstants.WarningLetters_All);
                    saved.Letters.Single(l => l.LetterType == SKMConstants.WarningLetter_W1).EffectiveDays.Should().Be(5);
                    saved.Letters.Single(l => l.LetterType == SKMConstants.WarningLetter_R1).Days.Should().BeNull();
                    saved.Letters.Single(l => l.LetterType == SKMConstants.WarningLetter_R1).EffectiveDays.Should().Be(3);
                    (await ProgrammeRepository.SavePolicy(Policy(null)))!.Letters.Should().OnlyContain(l => l.Days == null);
                }
            }

            [Fact]
            public async Task SavePolicy_RefusesLettersOutOfOrder_AndDaysThatArentHalfDays()
            {
                using (new AssertionScope())
                {
                    await ((Func<Task>)(() => ProgrammeRepository.SavePolicy(Policy(null, (SKMConstants.WarningLetter_W1, 2)))))
                        .Should().ThrowAsync<InvalidOperationException>().WithMessage("*First Warning (2 days) must be due later than the First Reminder (3 days)*");
                    await ((Func<Task>)(() => ProgrammeRepository.SavePolicy(Policy(9.3))))
                        .Should().ThrowAsync<InvalidOperationException>().WithMessage("*whole or half days*");
                    await ((Func<Task>)(() => ProgrammeRepository.SavePolicy(Policy(null, (SKMConstants.WarningLetter_R1, 0)))))
                        .Should().ThrowAsync<InvalidOperationException>().WithMessage("*above 0*");
                    (await ProgrammeRepository.GetPolicy(SKMProgrammeId()))!.LeaveQuota.Should().BeNull();
                }
            }

            [Fact]
            public async Task LeaveQuota_StudentsFollowTheProgramme_UnlessTheyHaveTheirOwn()
            {
                var follower = StudentFollowingTheProgramme();
                var ownQuota = AddStudent(null, leaveQuota: 5);
                await ProgrammeRepository.SavePolicy(Policy(12));

                using (new AssertionScope())
                {
                    (await LeaveRepository.GetLeaveBalance(follower)).LeaveQuota.Should().Be(12);
                    (await LeaveRepository.GetLeaveBalance(ownQuota)).LeaveQuota.Should().Be(5);
                    (await StudentRepository.Get(follower)).LeaveQuota.Should().Be(12);
                    (await StudentRepository.Get(follower)).ProgrammeLeaveQuota.Should().Be(12);
                }
            }

            // Saving a student with the programme's quota keeps them following it; a different number is their own.
            [Fact]
            public async Task Update_StoresAQuotaOnlyWhenItDiffersFromTheProgrammes()
            {
                await ProgrammeRepository.SavePolicy(Policy(12));
                var id = AddStudent(null, leaveQuota: 5);

                var student = await StudentRepository.Get(id);
                student.LeaveQuota = 12;
                student.StudentBadge = "B000000001";
                await StudentRepository.Update(student);
                double? followingNow;
                using (var context = _dbContextFactoryMock.CreateDbContext())
                {
                    followingNow = context.TVETEnrollments.Single(e => e.Id == id).LeaveQuota;
                }

                student.LeaveQuota = 7;
                await StudentRepository.Update(student);
                using var check = _dbContextFactoryMock.CreateDbContext();
                using (new AssertionScope())
                {
                    followingNow.Should().BeNull();
                    check.TVETEnrollments.Single(e => e.Id == id).LeaveQuota.Should().Be(7);
                }
            }

            [Fact]
            public async Task Letters_AreDueAtTheProgrammesDays()
            {
                var classId = AddClass(_instructorId);
                var studentId = AddStudent(classId);
                await AddAbsentSessions(classId, studentId, 2);                                   // 1 day of absence
                var letter = new SKMWarningLetterDTO { SKMStudentId = studentId, LetterType = SKMConstants.WarningLetter_R1, SentByUserId = _userId };
                var tooEarly = () => WarningLetterRepository.Create(letter);
                await tooEarly.Should().ThrowAsync<InvalidOperationException>();                  // the default R1 is at 3 days

                await ProgrammeRepository.SavePolicy(Policy(null, (SKMConstants.WarningLetter_R1, 1)));
                var summary = await WarningLetterRepository.GetAbsenceSummary(studentId);
                var sent = await WarningLetterRepository.Create(letter);

                using (new AssertionScope())
                {
                    summary.LetterThresholds[SKMConstants.WarningLetter_R1].Should().Be(1);
                    summary.LetterThresholds[SKMConstants.WarningLetter_W1].Should().Be(6);
                    summary.NextLetterDue.Should().BeTrue();
                    sent.LetterType.Should().Be(SKMConstants.WarningLetter_R1);
                }
            }
        }

        public class SKMDKMStudent_Service : SKMTestBase
        {
            public SKMDKMStudent_Service() : base("SKMDKMStudentServiceTests" + Guid.NewGuid()) { }

            private CMS_Business.Services.SKMDKMStudentService Service =>
                new CMS_Business.Services.SKMDKMStudentService(StudentRepository, new DKMStudentRepository(_dbContextFactoryMock, _mapper), ProgrammeRepository, _mapper);

            private static Dictionary<int, string?> NoValues() => new Dictionary<int, string?>();

            private static SKMStudentDTO NewForm(string programme, int? batchId = null) => new SKMStudentDTO
            {
                Name = "Aina", NRIC = "010101-07-0101", Mobile = "0123456789", EduEmail = " aina@vitrox.edu.my ",
                Programme = programme, BatchId = batchId, StudentBadge = "B000000001", Company = "ViTrox", IntakeYear = 2026
            };

            [Fact]
            public async Task Create_PutsADKMProgrammesStudentInTheDKMModule_WithItsIntake()
            {
                int dkmProgrammeId;
                using (var context = _dbContextFactoryMock.CreateDbContext())
                {
                    dkmProgrammeId = context.Programmes.Single(p => p.Name == DKMConstants.Programme_DKM).Id;
                }
                var dkmBatchId = AddBatch("ADI DKM B3", dkmProgrammeId);

                var (id, _) = await Service.Create(NewForm(DKMConstants.Programme_DKM, dkmBatchId), NoValues());

                using var check = _dbContextFactoryMock.CreateDbContext();
                var student = DKMEnrollments(check).Include(e => e.TVETStudent).Include(e => e.Programme).Single();
                using (new AssertionScope())
                {
                    student.Id.Should().Be(id);
                    student.TVETStudent!.Name.Should().Be("AINA");   // typed text is stored in capitals
                    student.EduEmail.Should().Be("aina@vitrox.edu.my");
                    student.Programme!.Name.Should().Be(DKMConstants.Programme_DKM);
                    student.CompanyId.Should().Be(dkmBatchId);
                    student.StudentBadge.Should().Be("B000000001");
                    student.Company.Should().Be("VITROX");
                    student.IntakeYear.Should().Be(2026);
                    SKMEnrollments(check).Should().BeEmpty();
                }
            }

            [Fact]
            public async Task Create_PutsAnSKMProgrammesStudentInTheSKMModule()
            {
                var batchId = AddBatch("ADI SKM B6");

                var (id, _) = await Service.Create(NewForm(SKMConstants.Programme_SKM, batchId), NoValues());

                using var check = _dbContextFactoryMock.CreateDbContext();
                using (new AssertionScope())
                {
                    SKMEnrollments(check).Single().Id.Should().Be(id);
                    SKMEnrollments(check).Single().CompanyId.Should().Be(batchId);
                    DKMEnrollments(check).Should().BeEmpty();
                }
            }

            [Fact]
            public async Task Create_RefusesAProgrammeOfNeitherModule_AndSavesNothing()
            {
                var act = () => Service.Create(NewForm("Diploma in Mechatronics"), NoValues());

                await act.Should().ThrowAsync<InvalidOperationException>();
                using var check = _dbContextFactoryMock.CreateDbContext();
                SKMEnrollments(check).Should().BeEmpty();
                DKMEnrollments(check).Should().BeEmpty();
            }

            // The programme's custom fields are filled in on the form too; a bad value stops the student being created.
            [Fact]
            public async Task Create_SavesTheProgrammesCustomFieldValues_AndChecksThemFirst()
            {
                var dkmProgramme = (await ProgrammeRepository.GetAll()).Single(p => p.Name == DKMConstants.Programme_DKM).Id;
                var siteNo = await ProgrammeRepository.CreateField(new SKMDKMProgrammeCustomFieldDTO
                    { ProgrammeId = dkmProgramme, FieldName = "Site No", FieldType = SKMDKMConstants.CustomFieldType_Number });

                var badValue = () => Service.Create(NewForm(DKMConstants.Programme_DKM), new Dictionary<int, string?> { [siteNo.Id] = "north" });
                await badValue.Should().ThrowAsync<InvalidOperationException>();
                using (var check = _dbContextFactoryMock.CreateDbContext())
                {
                    DKMEnrollments(check).Should().BeEmpty();
                }

                var (id, _) = await Service.Create(NewForm(DKMConstants.Programme_DKM), new Dictionary<int, string?> { [siteNo.Id] = "7" });

                var values = await new DKMStudentRepository(_dbContextFactoryMock, _mapper).GetCustomFieldValues(new[] { id });
                values.Single().Value.Should().Be("7");
            }
        }

        public class SKMAccess_Helper
        {
            private static ClaimsPrincipal UserWithRoles(params string[] roles) =>
                new ClaimsPrincipal(new ClaimsIdentity(roles.Select(r => new Claim(ClaimTypes.Role, r)), "TestAuth"));

            // SKM and DKM students and ADI instructors are kept inside the modules; the TVET roles are not (since 2026-10-28).
            [Theory]
            [InlineData(true, "SKMStudent")]
            [InlineData(true, "DKMStudent")]
            [InlineData(true, "SKMStudent", "DKMStudent")]
            [InlineData(true, "ADI_Instructor")]
            [InlineData(false, "ADI_Instructor", "TVETCoordinator")]
            [InlineData(false, "TVETInstructor")]
            [InlineData(false, "TVETCoordinator")]
            [InlineData(false, "TVETRegistry")]
            [InlineData(false, "SKMStudent", "TVETInstructor")]
            [InlineData(false, "DKMStudent", "Customer")]
            [InlineData(false, "SystemAdmin")]
            [InlineData(false, "Student")]
            [InlineData(false)]
            public void IsSKMOnlyUser_IsTrueOnlyWhenEveryRoleIsAnSKMOrDKMStudentOrADIInstructorRole(bool expected, params string[] roles)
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
            [InlineData("dkm", "DKMStudent")]
            [InlineData("skm", "SKMStudent", "DKMStudent")]
            [InlineData("skm", "ADI_Instructor")]
            [InlineData("skm", "ADI_Instructor", "DKMStudent")]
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

            // One hierarchy of roles for both programmes (since 2026-10-28): the registry does everything; a coordinator
            // manages every batch, CU and class and sees every class; an ADI instructor only what is assigned to them. The SKM
            // and DKM roles of before, and the TVET module's TVETInstructor, give nothing here.
            [Theory]
            // sees every class, manages students / programmes, manages batches / CUs / classes
            [InlineData(true, true, true, "TVETRegistry")]
            [InlineData(true, true, true, "SystemAdmin")]
            [InlineData(true, false, true, "TVETCoordinator")]
            [InlineData(true, true, true, "TVETCoordinator", "TVETRegistry")]
            [InlineData(false, false, false, "ADI_Instructor")]
            [InlineData(false, false, false, "TVETInstructor")]
            [InlineData(false, false, false, "SKMInstructor", "DKMRegistry")]
            [InlineData(false, false, false, "SKMStudent", "DKMStudent", "Faculty")]
            public void SKMDKMStaffAccess_FollowsTheTVETRoleHierarchy(bool seesAll, bool managesStudents, bool managesBatches, params string[] roles)
            {
                var access = SKMDKMStaffAccess.For(UserWithRoles(roles));

                using (new AssertionScope())
                {
                    access.SeesAll.Should().Be(seesAll);
                    access.IsRegistry.Should().Be(managesStudents);
                    access.ManagedModules.Should().Equal(managesStudents ? SKMDKMStaffAccess.Modules_All : new List<string>());
                    access.ManagedProgrammeTypes.Should().Equal(managesStudents ? SKMDKMConstants.ProgrammeTypes_All : new List<string>());
                    access.BatchProgrammeTypes.Should().Equal(managesBatches ? SKMDKMConstants.ProgrammeTypes_All : new List<string>());
                }
            }

            // Every member of staff works with both programmes; students and other roles (the TVET module's instructor too) see neither.
            [Theory]
            [InlineData("SKM,DKM", "TVETRegistry")]
            [InlineData("SKM,DKM", "TVETCoordinator")]
            [InlineData("SKM,DKM", "ADI_Instructor")]
            [InlineData("", "TVETInstructor")]
            [InlineData("", "SKMStudent", "DKMStudent", "Faculty")]
            public void SKMDKMStaffAccess_StaffSeeBothProgrammes(string sees, params string[] roles)
            {
                string.Join(",", SKMDKMStaffAccess.For(UserWithRoles(roles)).Modules).Should().Be(sees);
            }

            // Only the registry (or SystemAdmin) is offered the active programmes on the New Student form and the import.
            [Theory]
            [InlineData("S1,D1", "TVETRegistry")]
            [InlineData("S1,D1", "SystemAdmin")]
            [InlineData("", "TVETCoordinator")]
            [InlineData("", "ADI_Instructor")]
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
