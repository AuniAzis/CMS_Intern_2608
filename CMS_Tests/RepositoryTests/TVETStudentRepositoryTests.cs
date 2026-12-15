using System.Linq;
using SKMTestBase = CMS_UnitTests.RepositoryTests.SKMRepositoryTests.SKMTestBase;

namespace CMS_UnitTests.RepositoryTests
{
    // The TVET student list since 2026-10: one TVETStudents row per person, one TVETEnrollments row per programme they take
    // (TVET, SKM and DKM alike). Whoever adds a student, nobody is added twice, and only one enrollment is Active.
    public class TVETStudentRepositoryTests
    {
        public class TVETTestBase : SKMTestBase
        {
            protected readonly int _kYouthId;
            protected readonly int _adiId;
            protected readonly int _cohortId;
            protected readonly int _otherCohortId;
            protected readonly int _dkmCohortId;

            public TVETTestBase(string databaseName) : base(databaseName)
            {
                using var context = _dbContextFactoryMock.CreateDbContext();
                var kYouth = new Programme { Code = "KY", Name = "K-Youth", SchoolId = 2, ProgrammeType = SKMDKMConstants.Module_KYouth };   // as SKMDKM_MergeProgrammes_Data.sql leaves it
                var adi = new Programme { Code = "ADI ", Name = "ADI 2026", SchoolId = 2 };   // the stored code has a trailing space
                var cohort = new TVETCompany { Name = "ViTrox K-Youth 7A", Year = 2026 };
                var otherCohort = new TVETCompany { Name = "ADI B6", Year = 2026 };
                var dkmCohort = new TVETCompany { Name = "DKM B3", Year = 2026 };
                context.AddRange(kYouth, adi, cohort, otherCohort, dkmCohort);
                context.SaveChanges();
                _kYouthId = kYouth.Id;
                _adiId = adi.Id;
                _cohortId = cohort.Id;
                _otherCohortId = otherCohort.Id;
                _dkmCohortId = dkmCohort.Id;
            }

            protected int DKMProgrammeId()
            {
                using var context = _dbContextFactoryMock.CreateDbContext();
                return context.Programmes.Single(p => p.Name == DKMConstants.Programme_DKM).Id;
            }

            protected TVETStudentRepository TVETRepository => new TVETStudentRepository(_dbContextFactoryMock, _mapper);

            // A person with one enrollment.
            protected (int PersonId, int EnrollmentId) AddPerson(string name, string nric, string status = TVETConstants.EnrollmentStatus_Active,
                int? programmeId = null, int? cohortId = null, string? number = null, string? badge = null, int? skmdkmProgrammeId = null)
            {
                using var context = _dbContextFactoryMock.CreateDbContext();
                var person = new TVETStudent { Name = name, NRIC = nric, Mobile = "0111111111", Address = "Old address" };
                var enrollment = new TVETEnrollment
                {
                    ProgrammeId = skmdkmProgrammeId ?? programmeId,
                    CompanyId = cohortId,
                    StudentNumber = number,
                    StudentBadge = badge,
                    Status = status
                };
                person.Enrollments.Add(enrollment);
                context.TVETStudents.Add(person);
                context.SaveChanges();
                return (person.Id, enrollment.Id);
            }

            protected int AddEnrollmentTo(int personId, string status, int? programmeId = null, int? cohortId = null, string? number = null, int? skmdkmProgrammeId = null)
            {
                using var context = _dbContextFactoryMock.CreateDbContext();
                var enrollment = new TVETEnrollment
                    { TVETStudentId = personId, ProgrammeId = skmdkmProgrammeId ?? programmeId, CompanyId = cohortId, StudentNumber = number, Status = status };
                context.TVETEnrollments.Add(enrollment);
                context.SaveChanges();
                return enrollment.Id;
            }

            protected string StatusOf(int enrollmentId)
            {
                using var context = _dbContextFactoryMock.CreateDbContext();
                return context.TVETEnrollments.Single(e => e.Id == enrollmentId).Status;
            }

            protected TVETStudentDTO NewStudent(string name, string nric, int programmeId, string? number = null, string status = TVETConstants.EnrollmentStatus_Active) => new TVETStudentDTO
            {
                Name = name,
                NRIC = nric,
                Mobile = "0122222222",
                ProgrammeId = programmeId,
                CompanyId = _otherCohortId,
                StudentId = number,
                Status = status,
                CreatedByUserId = _userId
            };

            protected static TVETStudentDTO Row(int rowCount, string name, string nric, string programme, string? number, string? status = null, string? company = null) => new TVETStudentDTO
            {
                RowCount = rowCount,
                Name = name,
                NRIC = nric,
                Mobile = "0133333333",
                ProgrammeName = programme,
                CompanyName = company,
                StudentId = number,
                Status = status
            };
        }

        public class TVETStudent_Repository : TVETTestBase
        {
            public TVETStudent_Repository() : base("TVETStudentRepositoryTests" + Guid.NewGuid()) { }

            [Fact]
            public async Task Create_WithAnICAlreadyInTheList_AddsTheEnrollmentToThatPerson_IgnoringDashesAndCase()
            {
                var existing = AddPerson("Ali bin Abu", "050101-07-0001", TVETConstants.EnrollmentStatus_Graduated, _kYouthId, _cohortId, "VK25001");

                var saved = await TVETRepository.Create(NewStudent("ALI BIN ABU", "050101070001", _adiId, "ADI001"));

                using var check = _dbContextFactoryMock.CreateDbContext();
                using (new AssertionScope())
                {
                    saved.Id.Should().Be(existing.PersonId);
                    saved.EnrollmentId.Should().NotBe(existing.EnrollmentId);
                    saved.EnrollmentCount.Should().Be(2);
                    saved.Notice.Should().Contain("already in the TVET student list");
                    check.TVETStudents.Count().Should().Be(1);
                    check.TVETStudents.Single().Address.Should().Be("Old address");   // details aren't overwritten
                }
            }

            [Fact]
            public async Task Create_RefusesAnICThatBelongsToSomeoneWithAnotherName()
            {
                AddPerson("Ali bin Abu", "050101-07-0001");

                var act = () => TVETRepository.Create(NewStudent("Chong Wei", "050101-07-0001", _kYouthId));

                await act.Should().ThrowAsync<InvalidOperationException>().WithMessage("*already belongs to Ali bin Abu*");
            }

            [Fact]
            public async Task Create_RefusesAStudentIdAnotherPersonHas()
            {
                AddPerson("Ali bin Abu", "050101-07-0001", number: "VK25001", programmeId: _kYouthId);

                var act = () => TVETRepository.Create(NewStudent("Siti", "060101-07-0002", _kYouthId, " VK25001 "));

                await act.Should().ThrowAsync<InvalidOperationException>().WithMessage("*VK25001 already belongs to Ali bin Abu*");
            }

            [Fact]
            public async Task CreateEnrollment_Active_GraduatesThePersonsOtherActiveEnrollment_AndSaysSo()
            {
                var kYouth = AddPerson("Ali bin Abu", "050101-07-0001", TVETConstants.EnrollmentStatus_Active, _kYouthId, _cohortId);

                var created = await TVETRepository.CreateEnrollment(new TVETEnrollmentDTO
                    { TVETStudentId = kYouth.PersonId, ProgrammeId = _adiId, Status = TVETConstants.EnrollmentStatus_Active, CreatedByUserId = _userId });

                using (new AssertionScope())
                {
                    created.Notice.Should().EndWith("Their other Active enrollment (K-Youth) is now Graduated.");
                    StatusOf(kYouth.EnrollmentId).Should().Be(TVETConstants.EnrollmentStatus_Graduated);
                    StatusOf(created.Id).Should().Be(TVETConstants.EnrollmentStatus_Active);
                }
            }

            // ADI (SLDN before 2026) is SKM and DKM: an ADI enrollment is SKM, or DKM in a DKM cohort. Since 2026-11-11 it is
            // saved with that SKM / DKM programme as its one programme, not with ADI 2026.
            [Theory]
            [InlineData("ADI B6", SKMDKMConstants.Module_SKM, "an SKM enrollment")]
            [InlineData("DKM B3", SKMDKMConstants.Module_DKM, "a DKM enrollment")]
            public async Task CreateEnrollment_InADI_IsAnSKMOrDKMEnrollment_ByItsCohort(string cohort, string module, string said)
            {
                var person = AddPerson("Ali bin Abu", "050101-07-0001", TVETConstants.EnrollmentStatus_Graduated, _kYouthId, _cohortId);
                var cohortId = cohort == "ADI B6" ? _otherCohortId : _dkmCohortId;

                var created = await TVETRepository.CreateEnrollment(new TVETEnrollmentDTO
                    { TVETStudentId = person.PersonId, ProgrammeId = _adiId, CompanyId = cohortId, Status = TVETConstants.EnrollmentStatus_Active, CreatedByUserId = _userId });

                using (new AssertionScope())
                {
                    created.Module.Should().Be(module);
                    created.Level.Should().Be(module);
                    created.ProgrammeName.Should().Be(module == SKMDKMConstants.Module_SKM ? SKMConstants.Programme_SKM : DKMConstants.Programme_DKM);
                    created.ProgrammeId.Should().NotBe(_adiId);
                    created.Notice.Should().Contain(said).And.Contain("ADI students are SKM / DKM students");
                }
            }

            // Since 2026-11-11 SKM II & III and DKM are in the TVET programme dropdown too: choosing one is that enrollment.
            // K-Youth has a ProgrammeType as well, but is never an SKM / DKM enrollment.
            [Fact]
            public async Task CreateEnrollment_InAnSKMProgramme_IsAnSKMEnrollment_AndKYouthNeverIs()
            {
                var person = AddPerson("Ali bin Abu", "050101-07-0001", TVETConstants.EnrollmentStatus_Graduated, _kYouthId, _cohortId);

                var created = await TVETRepository.CreateEnrollment(new TVETEnrollmentDTO
                    { TVETStudentId = person.PersonId, ProgrammeId = SKMProgrammeId(), CompanyId = _otherCohortId, Status = TVETConstants.EnrollmentStatus_Active, CreatedByUserId = _userId });

                using var check = _dbContextFactoryMock.CreateDbContext();
                using (new AssertionScope())
                {
                    created.Module.Should().Be(SKMDKMConstants.Module_SKM);
                    created.ProgrammeId.Should().Be(SKMProgrammeId());
                    created.Notice.Should().StartWith("This is an SKM enrollment");
                    var kYouth = check.TVETEnrollments.Single(e => e.Id == person.EnrollmentId);
                    StudentEnrollmentRules.SKMDKMOnly(check.TVETEnrollments).Select(e => e.Id).Should().Equal(created.Id);
                    StudentEnrollmentRules.NotSKMDKM(check.TVETEnrollments).Select(e => e.Id).Should().Equal(kYouth.Id);
                    (await StudentEnrollmentRules.ModuleOf(check, _kYouthId)).Should().BeNull();
                    SKMEnrollments(check).Select(e => e.Id).Should().Equal(created.Id);
                }
            }

            [Fact]
            public async Task CreateEnrollment_RefusesASecondOpenEnrollmentOfTheSameLevel_ButTakesPastOnesAsHistory()
            {
                var person = AddPerson("Ali bin Abu", "050101-07-0001", TVETConstants.EnrollmentStatus_Active, _kYouthId, _cohortId, "VK25001");
                TVETEnrollmentDTO KYouth(string status, string number) => new TVETEnrollmentDTO
                    { TVETStudentId = person.PersonId, ProgrammeId = _kYouthId, StudentNumber = number, Status = status, CreatedByUserId = _userId };

                var secondActive = () => TVETRepository.CreateEnrollment(KYouth(TVETConstants.EnrollmentStatus_Active, "VK26001"));
                var past = await TVETRepository.CreateEnrollment(KYouth(TVETConstants.EnrollmentStatus_Withdraw, "VK24001"));

                using (new AssertionScope())
                {
                    await secondActive.Should().ThrowAsync<InvalidOperationException>()
                        .WithMessage("They already have a K-Youth enrollment that is Active (student ID VK25001)*");
                    past.Level.Should().Be(TVETConstants.Programme_KYouth);
                    StatusOf(person.EnrollmentId).Should().Be(TVETConstants.EnrollmentStatus_Active);
                }
            }

            [Fact]
            public async Task GetAll_ShowsTheCurrentProgramme_AndTheLowerLevelsTakenBefore()
            {
                var skm = AddPerson("Ali bin Abu", "050101-07-0001", TVETConstants.EnrollmentStatus_Graduated, _kYouthId, _cohortId, "VK25001");
                AddEnrollmentTo(skm.PersonId, TVETConstants.EnrollmentStatus_Active, skmdkmProgrammeId: SKMProgrammeId());
                var dkm = AddPerson("Siti", "060101-07-0002", TVETConstants.EnrollmentStatus_Graduated, _kYouthId, _cohortId, "VK25002");
                AddEnrollmentTo(dkm.PersonId, TVETConstants.EnrollmentStatus_Active, skmdkmProgrammeId: DKMProgrammeId());
                AddEnrollmentTo(dkm.PersonId, TVETConstants.EnrollmentStatus_Graduated, skmdkmProgrammeId: SKMProgrammeId());
                AddPerson("Mei", "070101-07-0003", TVETConstants.EnrollmentStatus_Active, _kYouthId, _cohortId, "VK26003");

                var all = (await TVETRepository.GetAll()).ToDictionary(s => s.Name);
                var enrollments = (await TVETRepository.GetEnrollments(dkm.PersonId)).ToList();

                using (new AssertionScope())
                {
                    all["Ali bin Abu"].CurrentProgramme.Should().Be(TVETConstants.Programme_SKM);
                    all["Ali bin Abu"].PreviousProgrammes.Should().Be("K-Youth");
                    all["Siti"].CurrentProgramme.Should().Be(TVETConstants.Programme_DKM);
                    all["Siti"].PreviousProgrammes.Should().Be("K-Youth, SKM");
                    all["Mei"].CurrentProgramme.Should().Be(TVETConstants.Programme_KYouth);
                    all["Mei"].PreviousProgrammes.Should().BeNull();
                    enrollments.Select(e => e.Level).Should().Equal("K-Youth", "SKM", "DKM");   // the history, lowest level first
                }
            }

            [Theory]
            [InlineData(null, "KY", "K-Youth", 1)]
            [InlineData("SKM", "ADI", "SKM", 2)]
            [InlineData("DKM", null, "DKM", 3)]
            [InlineData(null, "ADI", null, 0)]
            public void Level_PutsAnEnrollmentOnTheLadder(string? module, string? programmeCode, string? level, int rank)
            {
                StudentEnrollmentRules.Level(module, programmeCode).Should().Be(level);
                StudentEnrollmentRules.LevelRank(level).Should().Be(rank);
            }

            [Fact]
            public async Task GetAll_ShowsEachPersonOnce_WithTheirActiveEnrollment_AndHidesApplicantsOnly()
            {
                var twoProgrammes = AddPerson("Ali bin Abu", "050101-07-0001", TVETConstants.EnrollmentStatus_Graduated, _kYouthId, _cohortId, "VK25001");
                var adi = AddEnrollmentTo(twoProgrammes.PersonId, TVETConstants.EnrollmentStatus_Active, _adiId, _otherCohortId, "ADI001");
                AddPerson("Applicant", "060101-07-0002", TVETConstants.EnrollmentStatus_Pending, skmdkmProgrammeId: SKMProgrammeId());
                AddPerson("Left", "070101-07-0003", TVETConstants.EnrollmentStatus_Withdraw, _kYouthId);

                var all = (await TVETRepository.GetAll()).ToList();

                using (new AssertionScope())
                {
                    all.Select(s => s.Name).Should().BeEquivalentTo("Ali bin Abu", "Left");
                    var ali = all.Single(s => s.Name == "Ali bin Abu");
                    ali.EnrollmentId.Should().Be(adi);
                    ali.StudentId.Should().Be("ADI001");
                    ali.ProgrammeName.Should().Be("ADI 2026");
                    ali.CompanyName.Should().Be("ADI B6");
                    ali.Status.Should().Be(TVETConstants.EnrollmentStatus_Active);
                    ali.EnrollmentCount.Should().Be(2);
                    all.Single(s => s.Name == "Left").Status.Should().Be(TVETConstants.EnrollmentStatus_Withdraw);
                }
            }

            [Fact]
            public async Task GetAllByCompanyId_IsTheCohortsActiveEnrollments_WithPersonAndEnrollmentIds()
            {
                var active = AddPerson("Ali bin Abu", "050101-07-0001", TVETConstants.EnrollmentStatus_Active, _kYouthId, _cohortId);
                AddPerson("Left", "060101-07-0002", TVETConstants.EnrollmentStatus_Withdraw, _kYouthId, _cohortId);
                AddPerson("Elsewhere", "070101-07-0003", TVETConstants.EnrollmentStatus_Active, _adiId, _otherCohortId);

                var roster = (await TVETRepository.GetAllByCompanyId(_cohortId)).ToList();

                roster.Should().ContainSingle();
                roster[0].Id.Should().Be(active.PersonId);
                roster[0].EnrollmentId.Should().Be(active.EnrollmentId);
            }

            [Fact]
            public async Task GetByStudentBadgeId_FindsThePersonThroughTheirActiveEnrollmentOnly()
            {
                AddPerson("Graduate", "050101-07-0001", TVETConstants.EnrollmentStatus_Graduated, _kYouthId, badge: "1111111111");
                var active = AddPerson("Ali bin Abu", "060101-07-0002", TVETConstants.EnrollmentStatus_Active, _kYouthId, badge: "2222222222");

                using (new AssertionScope())
                {
                    (await TVETRepository.GetByStudentBadgeId("1111111111")).Id.Should().Be(0);
                    var found = await TVETRepository.GetByStudentBadgeId("2222222222");
                    found.Id.Should().Be(active.PersonId);
                    found.Name.Should().Be("Ali bin Abu");
                }
            }

            [Fact]
            public async Task GetByStudentId_RefusesAStudentIdThatSeveralEnrollmentsShare()
            {
                AddPerson("Ali bin Abu", "050101-07-0001", number: "VK25001");
                AddPerson("Siti", "060101-07-0002", number: "VK25001");

                var act = () => TVETRepository.GetByStudentId("VK25001");

                await act.Should().ThrowAsync<InvalidOperationException>().WithMessage("2 enrollments have the student ID VK25001*");
            }

            [Fact]
            public async Task Delete_RefusesAPersonWithEnrollments()
            {
                var person = AddPerson("Ali bin Abu", "050101-07-0001");

                var act = () => TVETRepository.Delete(person.PersonId);

                await act.Should().ThrowAsync<InvalidOperationException>().WithMessage("*Withdraw*");
                using var check = _dbContextFactoryMock.CreateDbContext();
                check.TVETStudents.Should().ContainSingle();
            }

            [Fact]
            public async Task UpdateEnrollment_OfAnSKMEnrollment_ChangesOnlyItsBadgeAndCohort()
            {
                var person = AddPerson("Ali bin Abu", "050101-07-0001", TVETConstants.EnrollmentStatus_Active, number: "A1", skmdkmProgrammeId: SKMProgrammeId());
                var dto = (await TVETRepository.GetEnrollments(person.PersonId)).Single();
                dto.CompanyId = _otherCohortId;
                dto.StudentBadge = "3333333333";
                dto.UpdatedByUserId = _userId;

                var saved = await TVETRepository.UpdateEnrollment(dto);
                dto.Status = TVETConstants.EnrollmentStatus_Withdraw;
                var changeStatus = () => TVETRepository.UpdateEnrollment(dto);

                using (new AssertionScope())
                {
                    saved.CompanyName.Should().Be("ADI B6");
                    saved.StudentBadge.Should().Be("3333333333");
                    saved.Module.Should().Be(SKMDKMConstants.Module_SKM);
                    await changeStatus.Should().ThrowAsync<InvalidOperationException>().WithMessage("*SKM / DKM student page*");
                    StatusOf(person.EnrollmentId).Should().Be(TVETConstants.EnrollmentStatus_Active);
                }
            }

            [Fact]
            public async Task ImportNew_ReusesPeopleByIC_AndRowsWithOneICAreOnePerson()
            {
                var ali = AddPerson("Ali bin Abu", "050101-07-0001", TVETConstants.EnrollmentStatus_Active, _kYouthId, _cohortId, "VK25001");
                var rows = new List<TVETStudentDTO>
                {
                    Row(2, "Ali bin Abu", "050101070001", "ADI 2026", "ADI001", "active", "ADI B6"),
                    Row(3, "Siti", "060101-07-0002", "k-youth", "VK26001", null, "ViTrox K-Youth 7A"),
                    Row(4, "Siti", "060101-07-0002", "ADI 2026", "ADI002", TVETConstants.EnrollmentStatus_Graduated),
                };

                var notices = await TVETRepository.ImportNew(rows, _userId);

                using var check = _dbContextFactoryMock.CreateDbContext();
                using (new AssertionScope())
                {
                    check.TVETStudents.Count().Should().Be(2);
                    check.TVETEnrollments.Count(e => e.TVETStudentId == ali.PersonId).Should().Be(2);
                    StatusOf(ali.EnrollmentId).Should().Be(TVETConstants.EnrollmentStatus_Graduated);
                    var siti = check.TVETStudents.Single(p => p.Name == "Siti");
                    check.TVETEnrollments.Where(e => e.TVETStudentId == siti.Id).Select(e => e.Status)
                        .Should().BeEquivalentTo(TVETConstants.EnrollmentStatus_Active, TVETConstants.EnrollmentStatus_Graduated);
                    check.TVETEnrollments.Single(e => e.StudentNumber == "VK26001").ProgrammeId.Should().Be(_kYouthId);
                    check.TVETEnrollments.Single(e => e.StudentNumber == "ADI002").CompanyId.Should().BeNull();   // a blank company is no cohort
                    notices.Should().Contain(n => n.StartsWith("Row 2") && n.Contains("already in the list"));
                    notices.Should().Contain(n => n.StartsWith("Row 2") && n.Contains("Graduated"));
                }
            }

            [Fact]
            public async Task CheckImport_ListsEveryProblem_AndImportNewThenSavesNothing()
            {
                AddPerson("Ali bin Abu", "050101-07-0001", number: "VK25001");
                var rows = new List<TVETStudentDTO>
                {
                    Row(2, "Somebody", "080101-07-0004", "Diploma in Cooking", "X1"),
                    Row(3, "Chong Wei", "050101070001", "K-Youth", "X2"),       // Ali's IC
                    Row(4, "Siti", "060101-07-0002", "K-Youth", "VK25001"),     // Ali's student ID
                    Row(5, "Mei", "070101-07-0003", "K-Youth", "X3"),
                    Row(6, "Mei", "070101-07-0003", "ADI 2026", "X3", "Active"), // same student ID, second Active
                };

                var problems = await TVETRepository.CheckImport(rows);
                var act = () => TVETRepository.ImportNew(rows, _userId);

                using (new AssertionScope())
                {
                    problems.Should().Contain(p => p.StartsWith("Row 2:") && p.Contains("Diploma in Cooking"));
                    problems.Should().Contain(p => p.StartsWith("Row 3:") && p.Contains("already belongs to Ali bin Abu"));
                    problems.Should().Contain(p => p.StartsWith("Row 4:") && p.Contains("VK25001 already belongs to Ali bin Abu"));
                    problems.Should().Contain(p => p.StartsWith("Rows 5, 6") && p.Contains("same student ID"));
                    problems.Should().Contain(p => p.StartsWith("Rows 5, 6") && p.Contains("only one enrollment can be Active"));
                    await act.Should().ThrowAsync<InvalidOperationException>().WithMessage("Nothing was imported*");
                    using var check = _dbContextFactoryMock.CreateDbContext();
                    check.TVETStudents.Count().Should().Be(1);
                }
            }

            [Theory]
            [InlineData("M", "Male")]
            [InlineData(" lelaki ", "Male")]
            [InlineData("F", "Female")]
            [InlineData("Perempuan", "Female")]
            [InlineData("", null)]
            [InlineData("Other", "Other")]
            public void GenderValue_StoresMaleOrFemale(string typed, string? stored)
            {
                TVETStudentRepository.GenderValue(typed).Should().Be(stored);
            }
        }

        public class SKMDKM_Enrollments : TVETTestBase
        {
            public SKMDKM_Enrollments() : base("SKMDKMEnrollmentTests" + Guid.NewGuid()) { }

            [Fact]
            public async Task SKMCreate_GivesAPersonInTheTVETListTheSKMEnrollment_AndGraduatesTheirKYouthOne()
            {
                var kYouth = AddPerson("Ali bin Abu", "050101-07-0001", TVETConstants.EnrollmentStatus_Active, _kYouthId, _cohortId, "VK25001");

                var saved = await StudentRepository.Create(new SKMStudentDTO
                {
                    Name = "Ali bin Abu", NRIC = "050101070001", Mobile = "0123456789", EduEmail = "skm_ali@vitrox.edu.my",
                    Programme = SKMConstants.Programme_SKM, Status = SKMConstants.StudentStatus_Active, CreatedByUserId = _userId
                });

                using var check = _dbContextFactoryMock.CreateDbContext();
                using (new AssertionScope())
                {
                    saved.TVETStudentId.Should().Be(kYouth.PersonId);
                    saved.Notice.Should().Be("Their other Active enrollment (K-Youth) is now Graduated.");
                    StatusOf(kYouth.EnrollmentId).Should().Be(TVETConstants.EnrollmentStatus_Graduated);
                    check.TVETStudents.Count().Should().Be(1);
                }
            }

            [Fact]
            public async Task SubmitRegistration_WithTheICOfSomeoneInTheList_ChangesTheirDetailsOnlyWhenApproved()
            {
                var person = AddPerson("Ali bin Abu", "050101-07-0001", TVETConstants.EnrollmentStatus_Graduated, _kYouthId);
                var form = new SKMStudentDTO
                {
                    PhotoFileName = "photo.jpg", ICCopyFileName = "ic.pdf", Name = "Ali bin Abu", NRIC = "050101070001",
                    DateOfBirth = new DateTime(2005, 1, 1), Mobile = "0199999999", Gender = "Male", Address = "New address",
                    EmergencyName = "Abu bin Bakar", EmergencyRelationship = "Father", EmergencyMobile = "0198765432",
                    HasHealthCondition = false, Sponsorship = SKMConstants.Sponsorship_Company, DeclarationAccepted = true,
                    Qualifications = new List<SKMStudentQualificationDTO> { new() { SchoolName = "SMK Satu", Exam = "SPM", Year = 2022 } },
                    Siblings = new List<SKMStudentSiblingDTO>()
                };

                var submitted = await StudentRepository.SubmitRegistration(form, "skm_ali@vitrox.edu.my", _userId);

                using (var check = _dbContextFactoryMock.CreateDbContext())
                {
                    var stored = check.TVETStudents.Single();
                    stored.Id.Should().Be(person.PersonId);
                    stored.Address.Should().Be("Old address");
                    stored.Mobile.Should().Be("0111111111");
                    check.TVETEnrollments.Single(e => e.Id == submitted.Id).RegistrationData.Should().NotBeNull();
                    submitted.Address.Should().Be("NEW ADDRESS");   // the registry reviews what the student typed
                }

                await StudentRepository.DecideRegistration(submitted.Id, true, new SKMStudentDTO { LeaveQuota = SKMConstants.DefaultLeaveQuota }, _userId);

                using (var check = _dbContextFactoryMock.CreateDbContext())
                {
                    check.TVETStudents.Single().Address.Should().Be("NEW ADDRESS");
                    check.TVETEnrollments.Single(e => e.Id == submitted.Id).RegistrationData.Should().BeNull();
                }
            }

            [Fact]
            public async Task SaveDocuments_PutsTheRegistrysUploadsOnThePerson()
            {
                var studentId = AddStudent(null, eduEmail: "skm_x@vitrox.edu.my");
                var documents = await StudentRepository.Get(studentId);
                documents.ICCopyFileName = "skm_reg/1/abc/IC_ALI.pdf";
                documents.OtherDocumentFileName = "skm_reg/1/def/Other_document_ALI.pdf";
                documents.OtherDocumentDescription = "Birth certificate";

                var changed = await StudentRepository.SaveDocuments(studentId, documents, _userId);

                var saved = await StudentRepository.Get(studentId);
                using (new AssertionScope())
                {
                    changed.Should().Be(1);
                    saved.ICCopyFileName.Should().Be("skm_reg/1/abc/IC_ALI.pdf");
                    saved.OtherDocumentFileName.Should().Be("skm_reg/1/def/Other_document_ALI.pdf");
                    saved.OtherDocumentDescription.Should().Be("Birth certificate");
                    (await StudentRepository.SaveDocuments(999, documents, _userId)).Should().Be(0);
                }
            }

            [Fact]
            public async Task SaveDocuments_OnAFormWaitingOverSomeoneInTheList_KeepsThemInTheFormUntilApproved()
            {
                AddPerson("Ali bin Abu", "050101-07-0001", TVETConstants.EnrollmentStatus_Graduated, _kYouthId);
                var form = new SKMStudentDTO
                {
                    PhotoFileName = "photo.jpg", ICCopyFileName = "ic.pdf", Name = "Ali bin Abu", NRIC = "050101070001",
                    DateOfBirth = new DateTime(2005, 1, 1), Mobile = "0199999999", Gender = "Male", Address = "New address",
                    EmergencyName = "Abu bin Bakar", EmergencyRelationship = "Father", EmergencyMobile = "0198765432",
                    HasHealthCondition = false, Sponsorship = SKMConstants.Sponsorship_Company, DeclarationAccepted = true,
                    Qualifications = new List<SKMStudentQualificationDTO> { new() { SchoolName = "SMK Satu", Exam = "SPM", Year = 2022 } },
                    Siblings = new List<SKMStudentSiblingDTO>()
                };
                var submitted = await StudentRepository.SubmitRegistration(form, "skm_ali@vitrox.edu.my", _userId);
                var documents = await StudentRepository.Get(submitted.Id);
                documents.ICCopyFileName = "registry_ic.pdf";

                await StudentRepository.SaveDocuments(submitted.Id, documents, _userId);

                using (var check = _dbContextFactoryMock.CreateDbContext())
                {
                    check.TVETStudents.Single().ICCopyFileName.Should().BeNull();   // not on the person yet
                }
                (await StudentRepository.Get(submitted.Id)).ICCopyFileName.Should().Be("registry_ic.pdf");

                await StudentRepository.DecideRegistration(submitted.Id, true, new SKMStudentDTO { LeaveQuota = SKMConstants.DefaultLeaveQuota }, _userId);

                using (var check = _dbContextFactoryMock.CreateDbContext())
                {
                    var person = check.TVETStudents.Single();
                    person.ICCopyFileName.Should().Be("registry_ic.pdf");
                    person.PhotoFileName.Should().Be("photo.jpg");
                }
            }

            [Fact]
            public async Task GetByEduEmail_FindsOnlyItsOwnModulesEnrollment()
            {
                var skm = AddStudent(null, eduEmail: "skm_x@vitrox.edu.my");
                var dkmRepository = new DKMStudentRepository(_dbContextFactoryMock, _mapper);

                using (new AssertionScope())
                {
                    (await StudentRepository.GetByEduEmail(" SKM_X@vitrox.edu.my ")).Id.Should().Be(skm);
                    (await dkmRepository.GetByEduEmail("skm_x@vitrox.edu.my")).Id.Should().Be(0);
                }
            }
        }
    }
}
