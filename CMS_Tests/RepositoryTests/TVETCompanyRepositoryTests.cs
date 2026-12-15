using System.Linq;
using SKMTestBase = CMS_UnitTests.RepositoryTests.SKMRepositoryTests.SKMTestBase;

namespace CMS_UnitTests.RepositoryTests
{
    // The TVET Company Partner List (/tvetcompany) changes the older TVET cohorts only. A batch of a TVET programme is the
    // same kind of row (TVETCompanies with a ProgrammeId), but only SKM / DKM > Batch (TVETBatchRepository) changes it, with
    // its own rules for names and for who may change it.
    public class TVETCompanyRepositoryTests : SKMTestBase
    {
        private readonly int _batchId;
        private readonly int _cohortId;

        public TVETCompanyRepositoryTests() : base(nameof(TVETCompanyRepositoryTests) + Guid.NewGuid())
        {
            using var context = _dbContextFactoryMock.CreateDbContext();
            var skmProgrammeId = context.Programmes.Single(p => p.Name == SKMConstants.Programme_SKM).Id;
            var batch = new TVETCompany { Name = "ADI SKM B6/26", Batch = 6, Year = 2026, ProgrammeId = skmProgrammeId, IsActive = true };
            var cohort = new TVETCompany { Name = "ViTrox K-Youth 7A", Year = 2026 };
            context.AddRange(batch, cohort);
            context.SaveChanges();
            _batchId = batch.Id;
            _cohortId = cohort.Id;
        }

        private TVETCompanyRepository Repository => new TVETCompanyRepository(_dbContextFactoryMock, _mapper);

        [Fact]
        public async Task ABatchOfATVETProgramme_IsNeverChangedOrDeletedHere()
        {
            var batch = await Repository.Get(_batchId);
            batch.ProgrammeId.Should().NotBeNull("the page needs it to know the row is a batch");

            batch.Name = "Renamed";
            await FluentActions.Invoking(() => Repository.Update(batch)).Should().ThrowAsync<InvalidOperationException>()
                .WithMessage("*SKM / DKM > Batch*");
            await FluentActions.Invoking(() => Repository.Delete(_batchId)).Should().ThrowAsync<InvalidOperationException>();

            using var context = _dbContextFactoryMock.CreateDbContext();
            context.TVETCompanies.Single(c => c.Id == _batchId).Name.Should().Be("ADI SKM B6/26");
        }

        [Fact]
        public async Task AnOlderTVETCohort_IsStillChangedAndDeletedHere()
        {
            var cohort = await Repository.Get(_cohortId);
            cohort.Name = "ViTrox K-Youth 7B";
            (await Repository.Update(cohort)).Name.Should().Be("ViTrox K-Youth 7B");

            (await Repository.Delete(_cohortId)).Should().Be(1);
        }
    }
}
