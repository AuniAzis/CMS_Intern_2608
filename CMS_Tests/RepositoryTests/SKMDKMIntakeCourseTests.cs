using System.Linq;
using System.Security.Claims;
using CMSWeb_Server.Helper;
using SKMTestBase = CMS_UnitTests.RepositoryTests.SKMRepositoryTests.SKMTestBase;

namespace CMS_UnitTests.RepositoryTests
{
    // The SKM / DKM Programme, Intake and Course tabs: K-Youth as a programme type, batches (intakes) that are the cohorts
    // students enroll in, and courses whose codes carry their level.
    public class SKMDKMIntakeCourseTests
    {
        public class IntakeCourseTestBase : SKMTestBase
        {
            protected readonly int _skmProgrammeId;
            protected readonly int _dkmProgrammeId;
            protected readonly int _kYouthProgrammeId;
            protected readonly Guid _head = Guid.NewGuid();
            protected readonly Guid _buddy1 = Guid.NewGuid();
            protected readonly Guid _buddy2 = Guid.NewGuid();
            protected readonly Guid _buddy3 = Guid.NewGuid();

            public IntakeCourseTestBase(string databaseName) : base(databaseName)
            {
                using var context = _dbContextFactoryMock.CreateDbContext();
                var skm = context.Programmes.Single(p => p.ProgrammeType == SKMDKMConstants.Module_SKM);
                var dkm = context.Programmes.Single(p => p.ProgrammeType == SKMDKMConstants.Module_DKM);
                skm.LevelFrom = 2; skm.LevelTo = 3;
                dkm.LevelFrom = 4; dkm.LevelTo = 4;
                var kYouth = new Programme { IsActive = true, SchoolId = SKMDKMConstants.ProgrammeSchoolId, ProgrammeType = SKMDKMConstants.Module_KYouth, Code = "KY", Name = "K-Youth" };
                context.Programmes.Add(kYouth);
                context.SaveChanges();
                _skmProgrammeId = skm.Id;
                _dkmProgrammeId = dkm.Id;
                _kYouthProgrammeId = kYouth.Id;
            }

            protected TVETBatchRepository BatchRepository => new TVETBatchRepository(_dbContextFactoryMock, _mapper);
            protected SKMDKMCourseRepository CourseRepository => new SKMDKMCourseRepository(_dbContextFactoryMock, _mapper);

            protected TVETBatchDTO NewBatch(int programmeId, int number, params Guid[] buddies) => new TVETBatchDTO
            {
                ProgrammeId = programmeId,
                Batch = number,
                Year = 2026,
                OrientationDate = new DateTime(2026, 10, 10),
                StartDate = new DateTime(2026, 10, 17),
                EndDate = new DateTime(2028, 3, 31),
                HeadInstructorId = _head,
                BuddyIds = (buddies.Any() ? buddies : new[] { _buddy1, _buddy2 }).ToList(),
                CreatedByUserId = _userId
            };

            protected SKMDKMCourseDTO NewCourse(int programmeId, int? level, string? unitCode, string name, string? code = null) => new SKMDKMCourseDTO
            {
                ProgrammeId = programmeId, Level = level, UnitCode = unitCode, Code = code, Name = name, DurationMonths = 1, CreatedByUserId = _userId
            };
        }

        public class TVETBatch_Repository : IntakeCourseTestBase
        {
            public TVETBatch_Repository() : base("TVETBatchRepositoryTests" + Guid.NewGuid()) { }

            [Theory]
            [InlineData(SKMDKMConstants.Module_SKM, 6, "ADI SKM B6/26")]
            [InlineData(SKMDKMConstants.Module_DKM, 3, "ADI DKM B3/26")]
            [InlineData(SKMDKMConstants.Module_KYouth, 8, "K-Youth B8/26")]
            public async Task Create_NamesTheBatchAfterItsProgrammeTypeNumberAndYear_AndKeepsItsInstructors(string type, int number, string name)
            {
                var programmeId = type == SKMDKMConstants.Module_SKM ? _skmProgrammeId : type == SKMDKMConstants.Module_DKM ? _dkmProgrammeId : _kYouthProgrammeId;

                var saved = await BatchRepository.Create(NewBatch(programmeId, number));

                using (new AssertionScope())
                {
                    saved.Name.Should().Be(name);
                    saved.ProgrammeType.Should().Be(type);
                    saved.HeadInstructorId.Should().Be(_head);
                    saved.BuddyIds.Should().BeEquivalentTo(new[] { _buddy1, _buddy2 });
                    saved.IsActive.Should().BeTrue();
                    (await BatchRepository.NextBatchNumber(programmeId, 2026)).Should().Be(number + 1);
                    (await BatchRepository.NextBatchNumber(programmeId, 2027)).Should().Be(1);
                }
            }

            [Fact]
            public async Task Create_TakesNoneOrOneBuddy()
            {
                var noBuddies = NewBatch(_skmProgrammeId, 6);
                noBuddies.BuddyIds = new List<Guid>();

                var savedNone = await BatchRepository.Create(noBuddies);
                var savedOne = await BatchRepository.Create(NewBatch(_skmProgrammeId, 7, _buddy1));

                using (new AssertionScope())
                {
                    savedNone.BuddyIds.Should().BeEmpty();
                    savedOne.BuddyIds.Should().BeEquivalentTo(new[] { _buddy1 });
                }
            }

            [Fact]
            public async Task Create_RefusesABatchNumberTheProgrammeAlreadyHasThatYear()
            {
                await BatchRepository.Create(NewBatch(_skmProgrammeId, 6));

                var act = () => BatchRepository.Create(NewBatch(_skmProgrammeId, 6));

                await act.Should().ThrowAsync<InvalidOperationException>().WithMessage("ADI SKM B6/26 already exists. Use the next batch number for 2026.");
            }

            // Each year's batches start again at B1: B1/26 and B1/27 are different batches.
            [Fact]
            public async Task Create_TakesTheSameBatchNumberInAnotherYear()
            {
                var nextYear = NewBatch(_skmProgrammeId, 1);
                nextYear.Year = 2027;

                var first = await BatchRepository.Create(NewBatch(_skmProgrammeId, 1));
                var second = await BatchRepository.Create(nextYear);

                using (new AssertionScope())
                {
                    first.Name.Should().Be("ADI SKM B1/26");
                    second.Name.Should().Be("ADI SKM B1/27");
                    (await BatchRepository.NextBatchNumber(_skmProgrammeId, 2027)).Should().Be(2);
                }
            }

            [Fact]
            public async Task Create_TakesAtMostTwoBuddiesOtherThanTheHeadInstructor_AndDatesInOrder()
            {
                var threeBuddies = NewBatch(_skmProgrammeId, 6, _buddy1, _buddy2, _buddy3);
                var headAsBuddy = NewBatch(_skmProgrammeId, 6, _buddy1, _head);
                var endBeforeStart = NewBatch(_skmProgrammeId, 6);
                endBeforeStart.EndDate = endBeforeStart.StartDate!.Value.AddDays(-1);

                using (new AssertionScope())
                {
                    await ((Func<Task>)(() => BatchRepository.Create(threeBuddies))).Should().ThrowAsync<InvalidOperationException>().WithMessage("*at most 2 buddies*");
                    await ((Func<Task>)(() => BatchRepository.Create(headAsBuddy))).Should().ThrowAsync<InvalidOperationException>().WithMessage("*head instructor can't also be*");
                    await ((Func<Task>)(() => BatchRepository.Create(endBeforeStart))).Should().ThrowAsync<InvalidOperationException>().WithMessage("*end date can't be before*");
                }
            }

            [Fact]
            public async Task Update_ReplacesTheBuddies_AndRenamesTheBatchWithItsNumberAndYear()
            {
                var saved = await BatchRepository.Create(NewBatch(_skmProgrammeId, 6));
                saved.Batch = 7;
                saved.Year = 2027;
                saved.BuddyIds = new List<Guid> { _buddy2, _buddy3 };
                saved.UpdatedByUserId = _userId;

                var updated = await BatchRepository.Update(saved);

                using (new AssertionScope())
                {
                    updated.Name.Should().Be("ADI SKM B7/27");
                    updated.BuddyIds.Should().BeEquivalentTo(new[] { _buddy2, _buddy3 });
                }
            }

            [Fact]
            public async Task Update_KeepsTheProgrammeOnceStudentsAreEnrolled()
            {
                var saved = await BatchRepository.Create(NewBatch(_skmProgrammeId, 6));
                using (var context = _dbContextFactoryMock.CreateDbContext())
                {
                    var person = new TVETStudent { Name = "Ali", NRIC = NewNric(), Mobile = "0123456789" };
                    person.Enrollments.Add(new TVETEnrollment { ProgrammeId = _skmProgrammeId, CompanyId = saved.Id, Status = TVETConstants.EnrollmentStatus_Active });
                    context.TVETStudents.Add(person);
                    context.SaveChanges();
                }
                saved.ProgrammeId = _dkmProgrammeId;

                var act = () => BatchRepository.Update(saved);

                using (new AssertionScope())
                {
                    await act.Should().ThrowAsync<InvalidOperationException>().WithMessage("*programme can't change*");
                    (await BatchRepository.Get(saved.Id)).StudentCount.Should().Be(1);
                }
            }

            [Fact]
            public async Task GetHeadedProgrammeIds_IsTheProgrammesOfTheActiveBatchesTheyHead()
            {
                await BatchRepository.Create(NewBatch(_skmProgrammeId, 6));
                var retired = NewBatch(_dkmProgrammeId, 3);
                retired.IsActive = false;
                await BatchRepository.Create(retired);

                using (new AssertionScope())
                {
                    (await BatchRepository.GetHeadedProgrammeIds(_head)).Should().Equal(_skmProgrammeId);
                    (await BatchRepository.GetHeadedProgrammeIds(_buddy1)).Should().BeEmpty();
                }
            }

            // ADI enrollments made on the TVET pages take their batch's programme; an unlinked cohort is DKM by its name.
            [Fact]
            public async Task SKMDKMProgrammeFor_UsesTheBatchProgramme_ElseTheWordDKMInTheCohortName()
            {
                var dkmBatch = await BatchRepository.Create(NewBatch(_dkmProgrammeId, 3));
                int adiId, unlinkedId;
                using (var context = _dbContextFactoryMock.CreateDbContext())
                {
                    var adi = new Programme { Code = "ADI ", Name = "ADI 2026", SchoolId = 2 };
                    var unlinked = new TVETCompany { Name = "ADI DKM B9", Year = 2026 };
                    context.AddRange(adi, unlinked);
                    context.SaveChanges();
                    adiId = adi.Id;
                    unlinkedId = unlinked.Id;
                }

                using var check = _dbContextFactoryMock.CreateDbContext();
                using (new AssertionScope())
                {
                    (await StudentEnrollmentRules.SKMDKMProgrammeFor(check, adiId, dkmBatch.Id)).Should().Be(_dkmProgrammeId);
                    (await StudentEnrollmentRules.SKMDKMProgrammeFor(check, adiId, unlinkedId)).Should().Be(_dkmProgrammeId);
                    (await StudentEnrollmentRules.SKMDKMProgrammeFor(check, adiId, null)).Should().Be(_skmProgrammeId);
                }
            }
        }

        public class SKMDKMCourse_Repository : IntakeCourseTestBase
        {
            public SKMDKMCourse_Repository() : base("SKMDKMCourseRepositoryTests" + Guid.NewGuid()) { }

            [Theory]
            [InlineData(2, "c01", "MC-091-2:2016-C01")]
            [InlineData(3, "C07", "MC-091-3:2016-C07")]
            public async Task Create_MakesTheCodeFromTheLevelAndUnitCode(int level, string unit, string code)
            {
                var saved = await CourseRepository.Create(NewCourse(_skmProgrammeId, level, unit, "Technical Drawing"));

                using (new AssertionScope())
                {
                    saved.Code.Should().Be(code);
                    saved.UnitCode.Should().Be(unit.ToUpperInvariant());
                    saved.ProgrammeName.Should().Be(SKMConstants.Programme_SKM);
                }
            }

            [Fact]
            public async Task Create_RefusesALevelTheProgrammeDoesntHave_ABadUnitCode_AndAUsedCode()
            {
                await CourseRepository.Create(NewCourse(_dkmProgrammeId, 4, "C01", "Drawing"));

                using (new AssertionScope())
                {
                    await ((Func<Task>)(() => CourseRepository.Create(NewCourse(_dkmProgrammeId, 3, "C02", "Integration"))))
                        .Should().ThrowAsync<InvalidOperationException>().WithMessage("*competency units are level 4*");
                    await ((Func<Task>)(() => CourseRepository.Create(NewCourse(_dkmProgrammeId, 4, "Unit 2", "Integration"))))
                        .Should().ThrowAsync<InvalidOperationException>().WithMessage("*C and two digits*");
                    await ((Func<Task>)(() => CourseRepository.Create(NewCourse(_dkmProgrammeId, 4, "C01", "Drawing again"))))
                        .Should().ThrowAsync<InvalidOperationException>().WithMessage("*MC-091-4:2016-C01 is already used by Drawing*");
                }
            }

            [Fact]
            public async Task Create_ForAProgrammeWithoutLevels_TakesTheTypedCode()
            {
                var noCode = () => CourseRepository.Create(NewCourse(_kYouthProgrammeId, null, null, "Safety"));
                var saved = await CourseRepository.Create(NewCourse(_kYouthProgrammeId, 2, null, "Safety", " KY-01 "));

                using (new AssertionScope())
                {
                    await noCode.Should().ThrowAsync<InvalidOperationException>().WithMessage("*CU) code*");
                    saved.Code.Should().Be("KY-01");
                    saved.Level.Should().BeNull();
                }
            }

            [Fact]
            public async Task Delete_RemovesTheCourse()
            {
                var saved = await CourseRepository.Create(NewCourse(_skmProgrammeId, 2, "C03", "Fabrication"));

                (await CourseRepository.Delete(saved.Id)).Should().Be(1);
                (await CourseRepository.Get(saved.Id)).Id.Should().Be(0);
            }
        }

        public class TVETProgramme_Repository : IntakeCourseTestBase
        {
            public TVETProgramme_Repository() : base("TVETProgrammeRepositoryTests" + Guid.NewGuid()) { }

            [Fact]
            public async Task Create_TakesKYouthAsAProgrammeType_ButNoCustomFieldsForIt()
            {
                var saved = await ProgrammeRepository.Create(new SKMDKMProgrammeDTO
                    { Module = SKMDKMConstants.Module_KYouth, Code = "KY2", Name = "K-Youth Plus", CreatedByUserId = _userId });
                var field = () => ProgrammeRepository.CreateField(new SKMDKMProgrammeCustomFieldDTO
                    { ProgrammeId = saved.Id, FieldName = "Site", FieldType = SKMDKMConstants.CustomFieldType_Text });

                using (new AssertionScope())
                {
                    saved.Module.Should().Be(SKMDKMConstants.Module_KYouth);
                    await field.Should().ThrowAsync<InvalidOperationException>().WithMessage("*only SKM and DKM programmes*");
                    (await ProgrammeRepository.GetActiveNames(SKMDKMConstants.Module_SKM)).Should().NotContain("K-Youth Plus");
                }
            }

            [Fact]
            public async Task Create_NeedsBothLevelsInOrder()
            {
                SKMDKMProgrammeDTO Programme(int? from, int? to) => new SKMDKMProgrammeDTO
                    { Module = SKMDKMConstants.Module_SKM, Code = "S2", Name = $"SKM {from}-{to}", LevelFrom = from, LevelTo = to, CreatedByUserId = _userId };

                using (new AssertionScope())
                {
                    await ((Func<Task>)(() => ProgrammeRepository.Create(Programme(2, null)))).Should().ThrowAsync<InvalidOperationException>().WithMessage("*both levels*");
                    await ((Func<Task>)(() => ProgrammeRepository.Create(Programme(3, 2)))).Should().ThrowAsync<InvalidOperationException>().WithMessage("*can't be higher*");
                    (await ProgrammeRepository.Create(Programme(2, 2))).LevelTo.Should().Be(2);
                }
            }
        }

        // The one New Class form, laid out like the CMS one with the intake in place of the semester: a class is one course
        // taught to the students of one intake, and the intake's programme decides whether the class is SKM or DKM.
        public class SKMDKMClass_Service : IntakeCourseTestBase
        {
            public SKMDKMClass_Service() : base("SKMDKMClassServiceTests" + Guid.NewGuid()) { }

            private CMS_Business.Services.SKMDKMClassService Service => new CMS_Business.Services.SKMDKMClassService(
                ClassRepository, new DKMClassRepository(_dbContextFactoryMock, _mapper),
                StudentRepository, new DKMStudentRepository(_dbContextFactoryMock, _mapper),
                ProgrammeRepository, BatchRepository, CourseRepository);

            private SKMClassDTO Form(int batchId, int courseId) => new SKMClassDTO
            {
                TVETCompanyId = batchId, SKMDKMCourseId = courseId, InstructorId = _instructorId, SecondInstructorId = _instructorId,
                IsActive = true, CreatedByUserId = _userId
            };

            // An SKM student who joined the intake.
            private int StudentOf(int batchId, string status = SKMConstants.StudentStatus_Active)
            {
                var id = AddStudent(null, status);
                using var context = _dbContextFactoryMock.CreateDbContext();
                context.TVETEnrollments.Single(e => e.Id == id).CompanyId = batchId;
                context.SaveChanges();
                return id;
            }

            [Fact]
            public async Task Create_MakesTheCourseClassOfTheIntake_WithTheIntakesActiveAndPendingStudents()
            {
                var skmBatch = AddBatch("ADI SKM B6", _skmProgrammeId);
                var otherBatch = AddBatch("ADI SKM B7", _skmProgrammeId);
                var dkmBatch = AddBatch("ADI DKM B3", _dkmProgrammeId);
                var c01 = await CourseRepository.Create(NewCourse(_skmProgrammeId, 2, "C01", "Technical Drawing"));
                var d01 = await CourseRepository.Create(NewCourse(_dkmProgrammeId, 4, "C01", "Automation"));
                var active = StudentOf(skmBatch);
                var pending = StudentOf(skmBatch, SKMConstants.StudentStatus_Pending);
                var withdrawn = StudentOf(skmBatch, SKMConstants.StudentStatus_Withdraw);
                var otherIntake = StudentOf(otherBatch);

                var (skmModule, skmId, skmStudents) = await Service.Create(Form(skmBatch, c01.Id), anyBatch: true);
                var (dkmModule, dkmId, dkmStudents) = await Service.Create(Form(dkmBatch, d01.Id), anyBatch: true);

                using var check = _dbContextFactoryMock.CreateDbContext();
                var skmClass = check.SKMClasses.Single(c => c.Id == skmId);
                using (new AssertionScope())
                {
                    skmModule.Should().Be(SKMDKMConstants.Module_SKM);
                    skmClass.Name.Should().Be("ADI SKM B6 - MC-091-2:2016-C01 Technical Drawing");
                    skmClass.ProgrammeId.Should().Be(_skmProgrammeId);
                    skmClass.TVETCompanyId.Should().Be(skmBatch);
                    skmClass.SKMDKMCourseId.Should().Be(c01.Id);
                    skmClass.SecondInstructorId.Should().BeNull();     // the same person as the instructor
                    skmStudents.Should().Be(2);
                    ClassesOf(active).Should().Equal(skmId);
                    ClassesOf(pending).Should().Equal(skmId);
                    ClassesOf(withdrawn).Should().BeEmpty();
                    ClassesOf(otherIntake).Should().BeEmpty();
                    dkmModule.Should().Be(SKMDKMConstants.Module_DKM);
                    check.DKMClasses.Single(c => c.Id == dkmId).ProgrammeId.Should().Be(_dkmProgrammeId);
                    dkmStudents.Should().Be(0);
                    check.SKMClasses.Count().Should().Be(1);
                    (await ClassRepository.Get(skmId)).IntakeName.Should().Be("ADI SKM B6");
                    (await ClassRepository.Get(skmId)).Programme.Should().Be(SKMConstants.Programme_SKM);
                    (await ClassRepository.Get(skmId)).StudentCount.Should().Be(1);   // Active students only
                }
            }

            [Fact]
            public async Task Create_RefusesAnotherProgrammesCourse_AKYouthIntake_ASecondClassForTheCourse_AndNoInstructor()
            {
                var skmBatch = AddBatch("ADI SKM B6", _skmProgrammeId);
                var kYouthBatch = AddBatch("K-Youth B8", _kYouthProgrammeId);
                var c01 = await CourseRepository.Create(NewCourse(_skmProgrammeId, 2, "C01", "Technical Drawing"));
                var d01 = await CourseRepository.Create(NewCourse(_dkmProgrammeId, 4, "C01", "Automation"));
                var noInstructor = Form(skmBatch, c01.Id);
                noInstructor.InstructorId = Guid.Empty;

                using (new AssertionScope())
                {
                    await ((Func<Task>)(() => Service.Create(Form(skmBatch, d01.Id), anyBatch: true))).Should().ThrowAsync<InvalidOperationException>().WithMessage("*not of*");
                    await ((Func<Task>)(() => Service.Create(Form(kYouthBatch, c01.Id), anyBatch: true))).Should().ThrowAsync<InvalidOperationException>().WithMessage("*not an SKM or DKM batch*");
                    await ((Func<Task>)(() => Service.Create(noInstructor, anyBatch: true))).Should().ThrowAsync<InvalidOperationException>().WithMessage("*instructor*");
                    using (var check = _dbContextFactoryMock.CreateDbContext())
                    {
                        check.SKMClasses.Should().BeEmpty();
                        check.DKMClasses.Should().BeEmpty();
                    }

                    await Service.Create(Form(skmBatch, c01.Id), anyBatch: true);
                    await ((Func<Task>)(() => Service.Create(Form(skmBatch, c01.Id), anyBatch: true))).Should().ThrowAsync<InvalidOperationException>().WithMessage("*already has a class for*");
                }
            }

            // An instructor's classes are the ones they teach and every class of a batch they head or are a buddy of; their
            // students are those classes' students and their batches' students.
            [Fact]
            public async Task HeadInstructorAndBuddies_ReachTheirBatchsClassesAndStudents_OtherInstructorsDont()
            {
                var batch = await BatchRepository.Create(NewBatch(_skmProgrammeId, 6));            // head _head, buddies _buddy1, _buddy2
                var c01 = await CourseRepository.Create(NewCourse(_skmProgrammeId, 2, "C01", "Technical Drawing"));
                var (_, classId, _) = await Service.Create(Form(batch.Id, c01.Id), anyBatch: true);
                var notInAClass = StudentOf(batch.Id);

                using (new AssertionScope())
                {
                    (await ClassRepository.GetAllByInstructor(_head)).Select(c => c.Id).Should().Contain(classId);
                    (await ClassRepository.GetAllByInstructor(_instructorId)).Select(c => c.Id).Should().Contain(classId);   // teaches it
                    (await ClassRepository.IsAssignedTo(classId, _buddy1)).Should().BeTrue();
                    (await ClassRepository.IsAssignedTo(classId, _buddy3)).Should().BeFalse();
                    (await StudentRepository.GetAllByInstructor(_buddy2)).Select(s => s.Id).Should().Contain(notInAClass);
                    (await StudentRepository.GetAllByInstructor(_buddy3)).Should().BeEmpty();
                    (await BatchRepository.GetAllAssignedTo(_buddy1)).Select(b => b.Id).Should().Equal(batch.Id);
                    (await BatchRepository.GetAllAssignedTo(_buddy3)).Should().BeEmpty();
                }
            }

            // Leave is decided by the class's instructors and the head instructor of its batch (and the registry); a buddy sees
            // and marks the class but doesn't decide its leave (since 2026-10-28). The same in both modules.
            [Fact]
            public async Task GetLeaveClassIds_AreTheClassesTheyTeachAndOfTheBatchesTheyHead_NotOfTheBatchesTheyAreABuddyOf()
            {
                var skmBatch = await BatchRepository.Create(NewBatch(_skmProgrammeId, 6));      // head _head, buddies _buddy1, _buddy2
                var dkmBatch = await BatchRepository.Create(NewBatch(_dkmProgrammeId, 3));
                var c01 = await CourseRepository.Create(NewCourse(_skmProgrammeId, 2, "C01", "Technical Drawing"));
                var d01 = await CourseRepository.Create(NewCourse(_dkmProgrammeId, 4, "C01", "Automation"));
                SKMClassDTO WithSecondInstructor(int batchId, int courseId) { var form = Form(batchId, courseId); form.SecondInstructorId = _buddy3; return form; }
                var (_, skmClassId, _) = await Service.Create(WithSecondInstructor(skmBatch.Id, c01.Id), anyBatch: true);
                var (_, dkmClassId, _) = await Service.Create(WithSecondInstructor(dkmBatch.Id, d01.Id), anyBatch: true);
                var dkmClassRepository = new DKMClassRepository(_dbContextFactoryMock, _mapper);

                using (new AssertionScope())
                {
                    (await ClassRepository.GetLeaveClassIds(_instructorId)).Should().Equal(skmClassId);
                    (await ClassRepository.GetLeaveClassIds(_buddy3)).Should().Equal(skmClassId);           // the second instructor
                    (await ClassRepository.GetLeaveClassIds(_head)).Should().Equal(skmClassId);
                    (await ClassRepository.IsAssignedTo(skmClassId, _buddy1)).Should().BeTrue();            // sees and marks it,
                    (await ClassRepository.GetLeaveClassIds(_buddy1)).Should().BeEmpty();                   // but doesn't decide its leave
                    (await dkmClassRepository.GetLeaveClassIds(_instructorId)).Should().Equal(dkmClassId);
                    (await dkmClassRepository.GetLeaveClassIds(_buddy3)).Should().Equal(dkmClassId);
                    (await dkmClassRepository.GetLeaveClassIds(_head)).Should().Equal(dkmClassId);
                    (await dkmClassRepository.IsAssignedTo(dkmClassId, _buddy2)).Should().BeTrue();
                    (await dkmClassRepository.GetLeaveClassIds(_buddy2)).Should().BeEmpty();
                }
            }

            // The registry and coordinators add classes to any batch; an instructor only to a batch they head or are a buddy of.
            [Fact]
            public async Task Create_AnInstructorAddsClassesOnlyToTheirOwnBatches()
            {
                var mine = await BatchRepository.Create(NewBatch(_skmProgrammeId, 6));             // _buddy1 is a buddy
                var other = await BatchRepository.Create(NewBatch(_skmProgrammeId, 7, _buddy3));   // _buddy1 isn't
                var c01 = await CourseRepository.Create(NewCourse(_skmProgrammeId, 2, "C01", "Technical Drawing"));
                SKMClassDTO AsBuddy(int batchId) { var form = Form(batchId, c01.Id); form.CreatedByUserId = _buddy1; return form; }

                var (module, _, _) = await Service.Create(AsBuddy(mine.Id), anyBatch: false);
                var refused = () => Service.Create(AsBuddy(other.Id), anyBatch: false);

                using (new AssertionScope())
                {
                    module.Should().Be(SKMDKMConstants.Module_SKM);
                    await refused.Should().ThrowAsync<InvalidOperationException>().WithMessage("*only add classes to the batches you head or are a buddy of*");
                }
            }

            // A course that a class teaches can't be deleted: it is retired instead.
            [Fact]
            public async Task CourseDelete_RefusesACourseWithClasses()
            {
                var skmBatch = AddBatch("ADI SKM B6", _skmProgrammeId);
                var c01 = await CourseRepository.Create(NewCourse(_skmProgrammeId, 2, "C01", "Technical Drawing"));
                var c02 = await CourseRepository.Create(NewCourse(_skmProgrammeId, 2, "C02", "Electrical"));
                await Service.Create(Form(skmBatch, c01.Id), anyBatch: true);

                using (new AssertionScope())
                {
                    await ((Func<Task>)(() => CourseRepository.Delete(c01.Id))).Should().ThrowAsync<InvalidOperationException>().WithMessage("*has classes*");
                    (await CourseRepository.Delete(c02.Id)).Should().Be(1);
                }
            }
        }

        // Delete on the Programme and Intake tabs only removes what nothing uses yet.
        public class ProgrammeAndBatch_Delete : IntakeCourseTestBase
        {
            public ProgrammeAndBatch_Delete() : base("ProgrammeAndBatchDeleteTests" + Guid.NewGuid()) { }

            [Fact]
            public async Task ProgrammeDelete_RemovesAnUnusedProgrammeWithItsFields_ButRefusesOneWithAnIntake()
            {
                var unused = await ProgrammeRepository.Create(new SKMDKMProgrammeDTO { Module = SKMDKMConstants.Module_SKM, Code = "S9", Name = "SKM Test", CreatedByUserId = _userId });
                await ProgrammeRepository.CreateField(new SKMDKMProgrammeCustomFieldDTO { ProgrammeId = unused.Id, FieldName = "Shirt size", CreatedByUserId = _userId });
                AddBatch("ADI SKM B6", _skmProgrammeId);

                await ProgrammeRepository.Delete(unused.Id);
                var refused = () => ProgrammeRepository.Delete(_skmProgrammeId);

                using (new AssertionScope())
                {
                    (await ProgrammeRepository.Get(unused.Id)).Id.Should().Be(0);
                    (await ProgrammeRepository.GetFields(unused.Id)).Should().BeEmpty();
                    await refused.Should().ThrowAsync<InvalidOperationException>().WithMessage("*batches*Untick Active*");
                    (await ProgrammeRepository.Get(_skmProgrammeId)).Id.Should().Be(_skmProgrammeId);
                }
            }

            [Fact]
            public async Task BatchDelete_RemovesAnUnusedBatchWithItsBuddies_ButRefusesOneWithStudentsOrClasses()
            {
                var unused = await BatchRepository.Create(NewBatch(_skmProgrammeId, 6));
                var withStudent = await BatchRepository.Create(NewBatch(_skmProgrammeId, 7));
                var withClass = await BatchRepository.Create(NewBatch(_skmProgrammeId, 8));
                var student = AddStudent(null);
                using (var context = _dbContextFactoryMock.CreateDbContext())
                {
                    context.TVETEnrollments.Single(e => e.Id == student).CompanyId = withStudent.Id;
                    context.SKMClasses.Add(new SKMClass { Name = "ADI SKM B8 - C01", ProgrammeId = _skmProgrammeId, InstructorId = _instructorId, TVETCompanyId = withClass.Id });
                    context.SaveChanges();
                }

                await BatchRepository.Delete(unused.Id);

                using (new AssertionScope())
                {
                    (await BatchRepository.Get(unused.Id)).Id.Should().Be(0);
                    using (var check = _dbContextFactoryMock.CreateDbContext())
                    {
                        check.TVETCompanyBuddies.Any(b => b.TVETCompanyId == unused.Id).Should().BeFalse();
                    }
                    await ((Func<Task>)(() => BatchRepository.Delete(withStudent.Id))).Should().ThrowAsync<InvalidOperationException>().WithMessage("*students*");
                    await ((Func<Task>)(() => BatchRepository.Delete(withClass.Id))).Should().ThrowAsync<InvalidOperationException>().WithMessage("*classes*");
                }
            }
        }

        // Who is emailed when a student applies for leave and when it is decided (since 2026-10-29): the class's instructors
        // and the head instructor and buddies of its batch. The same in both modules.
        public class LeaveApplication_Notify : IntakeCourseTestBase
        {
            public LeaveApplication_Notify() : base("LeaveNotifyTests" + Guid.NewGuid()) { }

            // A login (AspNetUsers) with an email of its own for each user.
            private Dictionary<Guid, string> AddUsers(params Guid[] userIds)
            {
                using var context = _dbContextFactoryMock.CreateDbContext();
                var emails = userIds.ToDictionary(id => id, id => $"{id:N}@vitrox.edu.my");
                foreach (var (id, email) in emails)
                {
                    context.Users.Add(new Microsoft.AspNetCore.Identity.IdentityUser { Id = id.ToString(), UserName = email, Email = email });
                }
                context.SaveChanges();
                return emails;
            }

            [Fact]
            public async Task GetNotifyEmails_AreTheClassInstructorsAndTheHeadInstructorAndBuddiesOfItsBatch()
            {
                var skmBatch = await BatchRepository.Create(NewBatch(_skmProgrammeId, 6));      // head _head, buddies _buddy1, _buddy2
                var dkmBatch = await BatchRepository.Create(NewBatch(_dkmProgrammeId, 3, _buddy1));
                var emails = AddUsers(_instructorId, _buddy3, _head, _buddy1, _buddy2, _otherInstructorId);
                var skmStudent = AddStudent(null);
                var skmClass = new SKMClass { Name = "ADI SKM B6/26 - C01", ProgrammeId = _skmProgrammeId, InstructorId = _instructorId, SecondInstructorId = _buddy3, TVETCompanyId = skmBatch.Id };
                var dkmClass = new DKMClass { Name = "ADI DKM B3/26 - C01", ProgrammeId = _dkmProgrammeId, InstructorId = _instructorId, TVETCompanyId = dkmBatch.Id };
                var dkmStudent = new TVETEnrollment { ProgrammeId = _dkmProgrammeId, Status = DKMConstants.StudentStatus_Active, CompanyId = dkmBatch.Id };
                using (var context = _dbContextFactoryMock.CreateDbContext())
                {
                    context.SKMClasses.Add(skmClass);
                    context.DKMClasses.Add(dkmClass);
                    context.TVETEnrollments.Single(e => e.Id == skmStudent).CompanyId = skmBatch.Id;
                    var dkmPerson = new TVETStudent { Name = "DKM Student", NRIC = NewNric(), Mobile = "0123456789" };
                    dkmPerson.Enrollments.Add(dkmStudent);
                    context.TVETStudents.Add(dkmPerson);
                    context.SaveChanges();
                }
                var skmLeave = new SKMLeaveApplication { SKMStudentId = skmStudent, SKMClassId = skmClass.Id, LeaveDate = new DateTime(2026, 11, 2), Session = SKMConstants.LeaveSession_AM, Days = 0.5, LeaveType = SKMConstants.LeaveType_Medical };
                var skmLeaveWithoutClass = new SKMLeaveApplication { SKMStudentId = skmStudent, LeaveDate = new DateTime(2026, 11, 3), Session = SKMConstants.LeaveSession_AM, Days = 0.5, LeaveType = SKMConstants.LeaveType_Medical };
                var dkmLeave = new DKMLeaveApplication { DKMStudentId = dkmStudent.Id, DKMClassId = dkmClass.Id, LeaveDate = new DateTime(2026, 11, 2), Session = DKMConstants.LeaveSession_AM, Days = 0.5, LeaveType = DKMConstants.LeaveType_Medical };
                using (var context = _dbContextFactoryMock.CreateDbContext())
                {
                    context.SKMLeaveApplications.AddRange(skmLeave, skmLeaveWithoutClass);
                    context.DKMLeaveApplications.Add(dkmLeave);
                    context.SaveChanges();
                }
                var dkmLeaveRepository = new DKMLeaveApplicationRepository(_dbContextFactoryMock, _mapper);

                using (new AssertionScope())
                {
                    (await LeaveRepository.GetNotifyEmails(skmLeave.Id)).Should().BeEquivalentTo(
                        emails[_instructorId], emails[_buddy3], emails[_head], emails[_buddy1], emails[_buddy2]);   // _buddy3 is the second instructor
                    (await LeaveRepository.GetNotifyEmails(skmLeaveWithoutClass.Id)).Should().BeEquivalentTo(  // the student's batch
                        emails[_head], emails[_buddy1], emails[_buddy2]);
                    (await LeaveRepository.GetNotifyEmails(0)).Should().BeEmpty();
                    (await dkmLeaveRepository.GetNotifyEmails(dkmLeave.Id)).Should().BeEquivalentTo(
                        emails[_instructorId], emails[_head], emails[_buddy1]);
                }
            }
        }

        public class TVETProgramme_Access
        {
            private static ClaimsPrincipal UserWithRoles(params string[] roles) =>
                new ClaimsPrincipal(new ClaimsIdentity(roles.Select(r => new Claim(ClaimTypes.Role, r)), "TestAuth"));

            // Since 2026-10-28 the TVET registry looks after all three programme types, and a coordinator their batches and CUs.
            [Fact]
            public void KYouthIsManagedByTheTVETRegistry_AndIsNeverAnSKMOrDKMModule()
            {
                var registry = SKMDKMStaffAccess.For(UserWithRoles("TVETRegistry"));
                var coordinator = SKMDKMStaffAccess.For(UserWithRoles("TVETCoordinator"));
                var admin = SKMDKMStaffAccess.For(UserWithRoles("SystemAdmin"));
                var programmes = new[]
                {
                    new SKMDKMProgrammeDTO { Name = "SKM II & III", Module = SKMDKMConstants.Module_SKM, IsActive = true },
                    new SKMDKMProgrammeDTO { Name = "K-Youth", Module = SKMDKMConstants.Module_KYouth, IsActive = true },
                };

                using (new AssertionScope())
                {
                    registry.ManagedProgrammeTypes.Should().Equal(SKMDKMConstants.ProgrammeTypes_All);
                    registry.Manages(SKMDKMConstants.Module_KYouth).Should().BeFalse();             // K-Youth has no SKM / DKM student pages
                    registry.ManagedModules.Should().Equal(SKMDKMConstants.Module_SKM, SKMDKMConstants.Module_DKM);
                    registry.ManagedProgrammes(programmes).Should().Equal("SKM II & III");          // New Student never offers K-Youth
                    coordinator.ManagesBatches(SKMDKMConstants.Module_KYouth).Should().BeTrue();
                    coordinator.ManagedProgrammeTypes.Should().BeEmpty();
                    admin.ManagedProgrammeTypes.Should().Equal(SKMDKMConstants.ProgrammeTypes_All);
                }
            }
        }
    }
}
