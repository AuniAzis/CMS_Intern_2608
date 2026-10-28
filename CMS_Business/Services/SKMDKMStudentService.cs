using AutoMapper;
using CMS_Business.Repository;
using CMS_Business.Repository.IRepository;
using CMS_DataAccess;
using CMS_Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CMS_Business.Services
{
    // The combined New Student form (Pages/SKMDKM/SKMDKMStudentCreate) fills one SKMStudentDTO for either module. The
    // programme picked on it decides the module (SKMDKMProgrammes.Module): a DKM programme's student is copied into a
    // DKMStudentDTO (the same fields, SKMClassId as DKMClassId) and created by the DKM repository, an SKM programme's by
    // the SKM repository. Each repository's Create still makes its own checks (unique login email, student badge...).
    public interface ISKMDKMStudentService
    {
        // Creates the student, then saves their values for the programme's custom fields (field id -> stored value).
        // The values are checked first, so a bad value never leaves a student created without them. Returns the new
        // enrollment id, and what else the save changed for the page to tell the user (e.g. a K-Youth enrollment graduated).
        Task<(int Id, string? Notice)> Create(SKMStudentDTO form, Dictionary<int, string?> customFieldValues);
    }

    public class SKMDKMStudentService : ISKMDKMStudentService
    {
        private readonly ISKMStudentRepository _SKMStudentRepository;
        private readonly IDKMStudentRepository _DKMStudentRepository;
        private readonly ISKMDKMProgrammeRepository _SKMDKMProgrammeRepository;
        private readonly IMapper _mapper;

        public SKMDKMStudentService(ISKMStudentRepository skmStudentRepository, IDKMStudentRepository dkmStudentRepository,
                                    ISKMDKMProgrammeRepository skmdkmProgrammeRepository, IMapper mapper)
        {
            _SKMStudentRepository = skmStudentRepository;
            _DKMStudentRepository = dkmStudentRepository;
            _SKMDKMProgrammeRepository = skmdkmProgrammeRepository;
            _mapper = mapper;
        }

        public async Task<(int Id, string? Notice)> Create(SKMStudentDTO form, Dictionary<int, string?> customFieldValues)
        {
            var programme = (await _SKMDKMProgrammeRepository.GetAll())
                .FirstOrDefault(p => p.IsActive && string.Equals(p.Name, form.Programme?.Trim(), StringComparison.OrdinalIgnoreCase));
            if (programme == null)
            {
                throw new InvalidOperationException("Please select the programme: it says whether the student is SKM or DKM.");
            }
            form.Programme = programme.Name;

            var fields = (await _SKMDKMProgrammeRepository.GetFields(programme.Id, activeOnly: true)).ToList();
            if (customFieldValues.Keys.Any(id => fields.All(f => f.Id != id)))
            {
                throw new InvalidOperationException("These fields aren't for the chosen programme. Reload the page and try again.");
            }
            var problems = fields
                .Where(f => customFieldValues.ContainsKey(f.Id))
                .Select(f => SKMDKMProgrammeRepository.ValueProblem(f.FieldName, f.FieldType, customFieldValues[f.Id]))
                .Where(p => p != null)
                .ToList();
            if (problems.Any())
            {
                throw new InvalidOperationException(string.Join(" ", problems));
            }

            if (programme.Module == SKMDKMConstants.Module_DKM)
            {
                var created = await _DKMStudentRepository.Create(_mapper.Map<SKMStudentDTO, DKMStudentDTO>(form));
                await _DKMStudentRepository.SaveCustomFieldValues(created.Id, customFieldValues, form.CreatedByUserId);
                return (created.Id, created.Notice);
            }
            else
            {
                var created = await _SKMStudentRepository.Create(form);
                await _SKMStudentRepository.SaveCustomFieldValues(created.Id, customFieldValues, form.CreatedByUserId);
                return (created.Id, created.Notice);
            }
        }
    }
}
