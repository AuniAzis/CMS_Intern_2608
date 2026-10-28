using CMS_Business.Repository.IRepository;
using CMS_DataAccess;
using CMS_Models;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace CMS_Business.Services
{
    // The combined New Class form (Pages/SKMDKM/SKMDKMClassCreate) is laid out like the CMS New Class page, with the batch
    // in place of the semester: a class is one competency unit (a course, SKMDKMCourseId) taught to the students of one
    // batch (TVETCompanyId). The batch's programme decides the module (SKMDKMProgrammes.Module): a DKM programme's class is
    // created by the DKM class repository, an SKM programme's by the SKM one. A K-Youth batch has no SKM / DKM classes.
    // The registry adds classes to any batch of its programmes; an instructor only to a batch they head or are a buddy of.
    public interface ISKMDKMClassService
    {
        // Creates the class with every Active or Pending student of the batch in it, and returns its module
        // (SKMDKMConstants.Module_*), id and number of students, for the page to open it. byRegistry: the user
        // (form.CreatedByUserId) is the registry of the batch's programme; otherwise the batch must be assigned to them.
        Task<(string Module, int Id, int Students)> Create(SKMClassDTO form, bool byRegistry);
    }

    public class SKMDKMClassService : ISKMDKMClassService
    {
        private readonly ISKMClassRepository _SKMClassRepository;
        private readonly IDKMClassRepository _DKMClassRepository;
        private readonly ISKMStudentRepository _SKMStudentRepository;
        private readonly IDKMStudentRepository _DKMStudentRepository;
        private readonly ISKMDKMProgrammeRepository _SKMDKMProgrammeRepository;
        private readonly ITVETBatchRepository _TVETBatchRepository;
        private readonly ISKMDKMCourseRepository _SKMDKMCourseRepository;

        public SKMDKMClassService(ISKMClassRepository skmClassRepository, IDKMClassRepository dkmClassRepository,
                                  ISKMStudentRepository skmStudentRepository, IDKMStudentRepository dkmStudentRepository,
                                  ISKMDKMProgrammeRepository skmdkmProgrammeRepository, ITVETBatchRepository tvetBatchRepository,
                                  ISKMDKMCourseRepository skmdkmCourseRepository)
        {
            _SKMClassRepository = skmClassRepository;
            _DKMClassRepository = dkmClassRepository;
            _SKMStudentRepository = skmStudentRepository;
            _DKMStudentRepository = dkmStudentRepository;
            _SKMDKMProgrammeRepository = skmdkmProgrammeRepository;
            _TVETBatchRepository = tvetBatchRepository;
            _SKMDKMCourseRepository = skmdkmCourseRepository;
        }

        // A new class's name: its batch, then its competency unit, e.g. "ADI SKM B6 - MC-091-2:2016-C01 Technical Drawing".
        public static string ClassName(string? intake, string? courseCode, string? courseName) =>
            $"{intake?.Trim()} - {courseCode?.Trim()} {courseName?.Trim()}".Trim();

        public async Task<(string Module, int Id, int Students)> Create(SKMClassDTO form, bool byRegistry)
        {
            var batch = form.TVETCompanyId == null ? null : await _TVETBatchRepository.Get(form.TVETCompanyId.Value);
            if (batch == null || batch.Id == 0 || !batch.IsActive)
            {
                throw new InvalidOperationException("Please select an active batch.");
            }
            if (!byRegistry && batch.HeadInstructorId != form.CreatedByUserId && !batch.BuddyIds.Contains(form.CreatedByUserId))
            {
                throw new InvalidOperationException($"You can only add classes to the batches you head or are a buddy of, and {batch.Name} isn't one of them.");
            }
            var programme = (await _SKMDKMProgrammeRepository.GetAll()).FirstOrDefault(p => p.Id == batch.SKMDKMProgrammeId);
            if (programme == null || !SKMDKMConstants.Modules_All.Contains(programme.Module))
            {
                throw new InvalidOperationException($"{batch.Name} is not an SKM or DKM batch, so it has no classes here.");
            }
            var course = form.SKMDKMCourseId == null ? null : await _SKMDKMCourseRepository.Get(form.SKMDKMCourseId.Value);
            if (course == null || course.Id == 0 || !course.IsActive)
            {
                throw new InvalidOperationException("Please select an active competency unit (CU).");
            }
            if (course.SKMDKMProgrammeId != programme.Id)
            {
                throw new InvalidOperationException($"{course.Code} is a competency unit of {course.ProgrammeName}, not of {programme.Name}.");
            }
            if (form.InstructorId == Guid.Empty)
            {
                throw new InvalidOperationException("Please select an instructor.");
            }
            if (form.SecondInstructorId == Guid.Empty || form.SecondInstructorId == form.InstructorId)
            {
                form.SecondInstructorId = null;
            }

            var isDkm = programme.Module == SKMDKMConstants.Module_DKM;
            var existing = isDkm
                ? (await _DKMClassRepository.GetAll()).Where(c => c.IsActive && c.TVETCompanyId == batch.Id && c.SKMDKMCourseId == course.Id).Select(c => c.Name)
                : (await _SKMClassRepository.GetAll()).Where(c => c.IsActive && c.TVETCompanyId == batch.Id && c.SKMDKMCourseId == course.Id).Select(c => c.Name);
            var duplicate = existing.FirstOrDefault();
            if (duplicate != null)
            {
                throw new InvalidOperationException($"{batch.Name} already has a class for {course.Code}: {duplicate}. Edit that class instead.");
            }

            var name = ClassName(batch.Name, course.Code, course.Name);
            if (isDkm)
            {
                var created = await _DKMClassRepository.Create(new DKMClassDTO
                {
                    Name = name,
                    Programme = programme.Name,
                    InstructorId = form.InstructorId,
                    SecondInstructorId = form.SecondInstructorId,
                    TVETCompanyId = batch.Id,
                    SKMDKMCourseId = course.Id,
                    IsActive = form.IsActive,
                    CreatedByUserId = form.CreatedByUserId,
                });
                var ids = (await _DKMStudentRepository.GetAllByBatchId(batch.Id))
                    .Where(s => Repository.DKMStudentRepository.CanChangeClass(s.Status)).Select(s => s.Id).ToList();
                var added = await _DKMStudentRepository.SetClassStudents(created.Id, ids, ids, form.CreatedByUserId);
                return (SKMDKMConstants.Module_DKM, created.Id, added);
            }
            else
            {
                form.Name = name;
                form.Programme = programme.Name;
                form.TVETCompanyId = batch.Id;
                form.SKMDKMCourseId = course.Id;
                var created = await _SKMClassRepository.Create(form);
                var ids = (await _SKMStudentRepository.GetAllByBatchId(batch.Id))
                    .Where(s => Repository.SKMStudentRepository.CanChangeClass(s.Status)).Select(s => s.Id).ToList();
                var added = await _SKMStudentRepository.SetClassStudents(created.Id, ids, ids, form.CreatedByUserId);
                return (SKMDKMConstants.Module_SKM, created.Id, added);
            }
        }
    }
}
