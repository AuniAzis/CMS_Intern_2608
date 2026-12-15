using AutoMapper;
using CMS_Business.Repository.IRepository;
using CMS_DataAccess;
using CMS_DataAccess.Data;
using CMS_Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_Business.Repository
{
    // The TVET programmes of SKM / DKM > Programme (K-Youth, SKM II & III, DKM...): since 2026-11-11 the Programmes rows with a
    // ProgrammeType (SKMDKMProgrammes before). This repository only reads and writes those rows and only their TVET fields;
    // CMS programmes stay with ProgrammeRepository. SKMDKMProgrammeDTO.Module is the ProgrammeType.
    public class SKMDKMProgrammeRepository : ISKMDKMProgrammeRepository
    {
        private readonly IDbContextFactory<ApplicationDbContext> _context;
        private readonly IMapper _mapper;

        // How a Date field's value is stored. Shown as d/M/yyyy (DisplayValue).
        public const string StoredDateFormat = "yyyy-MM-dd";

        public SKMDKMProgrammeRepository(IDbContextFactory<ApplicationDbContext> context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        // ----- Programmes -----

        public async Task<SKMDKMProgrammeDTO> Create(SKMDKMProgrammeDTO objDTO)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                if (!SKMDKMConstants.ProgrammeTypes_All.Contains(objDTO.Module))
                {
                    throw new InvalidOperationException("Please choose the programme type: K-Youth, SKM or DKM.");
                }
                await EnsureValidProgramme(_db, objDTO);

                // The CMS columns a programme needs: the TVET school and the TVET programmes' grade scheme.
                var obj = new Programme
                {
                    ProgrammeType = objDTO.Module,
                    Code = objDTO.Code.Trim(),
                    Name = objDTO.Name.Trim(),
                    Remark = objDTO.Remark,
                    StudyDuration = objDTO.StudyDuration,
                    Description = objDTO.Description,
                    LevelFrom = objDTO.LevelFrom,
                    LevelTo = objDTO.LevelTo,
                    IsActive = objDTO.IsActive,
                    SchoolId = SKMDKMConstants.ProgrammeSchoolId,
                    GradeSchemeId = SKMDKMConstants.ProgrammeGradeSchemeId,
                    CreatedByUserId = objDTO.CreatedByUserId,
                    CreatedDate = DateTime.UtcNow.AddHours(8),
                };
                _db.Programmes.Add(obj);
                await _db.SaveChangesAsync();

                return ToDto(obj);
            }
        }

        private static SKMDKMProgrammeDTO ToDto(Programme p) => new SKMDKMProgrammeDTO
        {
            Id = p.Id,
            Module = p.ProgrammeType!,
            Code = p.Code,
            Name = p.Name,
            Remark = p.Remark,
            StudyDuration = p.StudyDuration,
            Description = p.Description,
            LevelFrom = p.LevelFrom,
            LevelTo = p.LevelTo,
            IsActive = p.IsActive,
            LeaveQuota = p.LeaveQuota,
            CreatedDate = p.CreatedDate ?? default,
            CreatedByUserId = p.CreatedByUserId,
            UpdatedDate = p.UpdatedDate,
            UpdatedByUserId = p.UpdatedByUserId,
        };

        // The TVET programmes: the Programmes rows with a ProgrammeType.
        private static IQueryable<Programme> TVETProgrammes(ApplicationDbContext _db) =>
            _db.Programmes.Where(p => p.ProgrammeType != null);

        // The type never changes: the programme's students and classes are in that module's tables. The name can change,
        // because enrollments, batches, CUs and classes all point at the programme by id (classes stored the name until 2026-11-12).
        public async Task<SKMDKMProgrammeDTO> Update(SKMDKMProgrammeDTO objDTO)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var objFromDb = await TVETProgrammes(_db).FirstOrDefaultAsync(p => p.Id == objDTO.Id);
                if (objFromDb != null)
                {
                    objDTO.Module = objFromDb.ProgrammeType!;
                    await EnsureValidProgramme(_db, objDTO);
                    var name = objDTO.Name.Trim();

                    // Copy every editable field. A field missing here is silently never saved.
                    objFromDb.Code = objDTO.Code.Trim();
                    objFromDb.Name = name;
                    objFromDb.Remark = objDTO.Remark;
                    objFromDb.StudyDuration = objDTO.StudyDuration;
                    objFromDb.Description = objDTO.Description;
                    objFromDb.LevelFrom = objDTO.LevelFrom;
                    objFromDb.LevelTo = objDTO.LevelTo;
                    objFromDb.IsActive = objDTO.IsActive;
                    objFromDb.UpdatedByUserId = objDTO.UpdatedByUserId;
                    objFromDb.UpdatedDate = DateTime.UtcNow.AddHours(8);

                    await _db.SaveChangesAsync();
                    return ToDto(objFromDb);
                }
                return objDTO;
            }
        }

        // A programme needs a code and a name that no other programme has, TVET or CMS: a student's programme name alone
        // says whether they are SKM or DKM.
        private static async Task EnsureValidProgramme(ApplicationDbContext _db, SKMDKMProgrammeDTO objDTO)
        {
            if (string.IsNullOrWhiteSpace(objDTO.Code))
            {
                throw new InvalidOperationException("Please enter the programme code.");
            }
            var name = objDTO.Name?.Trim();
            if (string.IsNullOrEmpty(name))
            {
                throw new InvalidOperationException("Please enter the programme name.");
            }
            if (name.Length > SKMDKMConstants.ProgrammeNameMaxLength)
            {
                throw new InvalidOperationException($"The programme name can be at most {SKMDKMConstants.ProgrammeNameMaxLength} characters.");
            }

            if ((objDTO.LevelFrom == null) != (objDTO.LevelTo == null))
            {
                throw new InvalidOperationException("Please enter both levels (from and to), or neither.");
            }
            if (objDTO.LevelFrom > objDTO.LevelTo)
            {
                throw new InvalidOperationException("The first level can't be higher than the last level.");
            }

            var otherNames = await _db.Programmes.Where(p => p.Id != objDTO.Id).Select(p => p.Name).ToListAsync();
            if (otherNames.Any(n => string.Equals(n.Trim(), name, StringComparison.OrdinalIgnoreCase)))
            {
                throw new InvalidOperationException($"There is already a programme called \"{name}\".");
            }
        }

        // Whether any SKM or DKM class takes the programme. K-Youth has none: its batches point at it directly.
        private static async Task<bool> HasClasses(ApplicationDbContext _db, int programmeId) =>
            await _db.SKMClasses.AnyAsync(c => c.ProgrammeId == programmeId) || await _db.DKMClasses.AnyAsync(c => c.ProgrammeId == programmeId);

        public async Task<SKMDKMProgrammeDTO> Get(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await TVETProgrammes(_db).FirstOrDefaultAsync(p => p.Id == id);
                if (obj != null)
                {
                    return ToDto(obj);
                }
                return new SKMDKMProgrammeDTO();
            }
        }

        public async Task<IEnumerable<SKMDKMProgrammeDTO>> GetAll()
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await TVETProgrammes(_db)
                    .OrderBy(p => p.ProgrammeType).ThenByDescending(p => p.IsActive).ThenBy(p => p.Name)
                    .ToListAsync();
                return data.Select(ToDto).ToList();
            }
        }

        public async Task<List<string>> GetActiveNames(string module)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                return await _db.Programmes
                    .Where(p => p.ProgrammeType == module && p.IsActive)
                    .OrderBy(p => p.Name)
                    .Select(p => p.Name)
                    .ToListAsync();
            }
        }

        // ----- Leave and attendance-letter rules (Programme page) -----

        // An SKM or DKM programme's leave quota and the days of absence at which each of its letters is due, each with the
        // module's default (SKMDKMAttendancePolicy). Null for a programme that isn't found or has no letters (K-Youth).
        public async Task<SKMDKMProgrammePolicyDTO?> GetPolicy(int programmeId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var programme = await _db.Programmes.FirstOrDefaultAsync(p => p.Id == programmeId);
                if (programme == null || !SKMDKMConstants.Modules_All.Contains(programme.ProgrammeType))
                {
                    return null;
                }
                var rows = await _db.SKMDKMProgrammeLetterThresholds.Where(t => t.ProgrammeId == programmeId).ToListAsync();
                return Services.SKMDKMAttendancePolicy.ToPolicy(programme, rows);
            }
        }

        // Saves the rules: a blank value goes back to the module's default. Every student without a quota of their own
        // follows the new quota at once, and the letters' due dates are worked out again from the new days (letters
        // already sent stay sent).
        public async Task<SKMDKMProgrammePolicyDTO?> SavePolicy(SKMDKMProgrammePolicyDTO policy)
        {
            using (ApplicationDbContext _db = _context.CreateDbContext())
            {
                var programme = await TVETProgrammes(_db).FirstOrDefaultAsync(p => p.Id == policy.ProgrammeId);
                if (programme == null)
                {
                    throw new InvalidOperationException("Programme not found.");
                }
                var problems = Services.SKMDKMAttendancePolicy.Problems(programme.ProgrammeType, policy.LeaveQuota, policy.Letters);
                if (problems.Any())
                {
                    throw new InvalidOperationException(string.Join(" ", problems));
                }

                programme.LeaveQuota = policy.LeaveQuota;
                programme.UpdatedByUserId = policy.UpdatedByUserId;
                programme.UpdatedDate = DateTime.UtcNow.AddHours(8);

                var rows = await _db.SKMDKMProgrammeLetterThresholds.Where(t => t.ProgrammeId == programme.Id).ToListAsync();
                foreach (var letterType in Services.SKMDKMAttendancePolicy.LetterTypes(programme.ProgrammeType))
                {
                    var days = policy.Letters.FirstOrDefault(l => l.LetterType == letterType)?.Days;
                    var row = rows.FirstOrDefault(r => r.LetterType == letterType);
                    if (days == null)
                    {
                        if (row != null) _db.SKMDKMProgrammeLetterThresholds.Remove(row);
                    }
                    else if (row == null)
                    {
                        _db.SKMDKMProgrammeLetterThresholds.Add(new SKMDKMProgrammeLetterThreshold { ProgrammeId = programme.Id, LetterType = letterType, Days = days.Value });
                    }
                    else
                    {
                        row.Days = days.Value;
                    }
                }
                await _db.SaveChangesAsync();
            }
            return await GetPolicy(policy.ProgrammeId);
        }

        // Which module a programme name belongs to (SKMDKMConstants.Module_*), from programmes already loaded; null for a
        // name that isn't one of them. Matches the way the import and the forms spell it: ignoring case and spaces around.
        public static string? ModuleOf(IEnumerable<SKMDKMProgrammeDTO> programmes, string? programmeName)
        {
            var name = programmeName?.Trim();
            return programmes.FirstOrDefault(p => string.Equals(p.Name, name, StringComparison.OrdinalIgnoreCase))?.Module;
        }

        // ----- Custom fields -----

        public async Task<SKMDKMProgrammeCustomFieldDTO> CreateField(SKMDKMProgrammeCustomFieldDTO objDTO)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                if (!await TVETProgrammes(_db).AnyAsync(p => p.Id == objDTO.ProgrammeId))
                {
                    throw new InvalidOperationException("Programme not found.");
                }
                if (await _db.Programmes.AnyAsync(p => p.Id == objDTO.ProgrammeId && p.ProgrammeType == SKMDKMConstants.Module_KYouth))
                {
                    throw new InvalidOperationException("Custom fields are filled in on the SKM and DKM student forms, so only SKM and DKM programmes have them.");
                }
                await EnsureValidField(_db, objDTO);

                var obj = _mapper.Map<SKMDKMProgrammeCustomFieldDTO, ProgrammeCustomField>(objDTO);
                obj.FieldName = objDTO.FieldName.Trim();
                obj.CreatedDate = DateTime.UtcNow.AddHours(8);
                var addedObj = _db.ProgrammeCustomFields.Add(obj);
                await _db.SaveChangesAsync();

                return _mapper.Map<ProgrammeCustomField, SKMDKMProgrammeCustomFieldDTO>(addedObj.Entity);
            }
        }

        // A field never moves to another programme. Its type can't change once students have values, because those
        // values were written for the old type; add a new field instead.
        public async Task<SKMDKMProgrammeCustomFieldDTO> UpdateField(SKMDKMProgrammeCustomFieldDTO objDTO)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var objFromDb = await _db.ProgrammeCustomFields.FirstOrDefaultAsync(f => f.Id == objDTO.Id);
                if (objFromDb != null)
                {
                    objDTO.ProgrammeId = objFromDb.ProgrammeId;
                    await EnsureValidField(_db, objDTO);
                    if (objDTO.FieldType != objFromDb.FieldType && await HasValues(_db, objFromDb.Id))
                    {
                        throw new InvalidOperationException($"Students already have values for \"{objFromDb.FieldName}\", so its type can't change. Add a new field instead.");
                    }

                    // Copy every editable field. A field missing here is silently never saved.
                    objFromDb.FieldName = objDTO.FieldName.Trim();
                    objFromDb.FieldType = objDTO.FieldType;
                    objFromDb.DisplayOrder = objDTO.DisplayOrder;
                    objFromDb.IsActive = objDTO.IsActive;
                    objFromDb.UpdatedByUserId = objDTO.UpdatedByUserId;
                    objFromDb.UpdatedDate = DateTime.UtcNow.AddHours(8);

                    _db.ProgrammeCustomFields.Update(objFromDb);
                    await _db.SaveChangesAsync();
                    return _mapper.Map<ProgrammeCustomField, SKMDKMProgrammeCustomFieldDTO>(objFromDb);
                }
                return objDTO;
            }
        }

        // A field needs a name that no other field of the programme has, and one of SKMDKMConstants.CustomFieldTypes_All.
        private static async Task EnsureValidField(ApplicationDbContext _db, SKMDKMProgrammeCustomFieldDTO objDTO)
        {
            var name = objDTO.FieldName?.Trim();
            if (string.IsNullOrEmpty(name))
            {
                throw new InvalidOperationException("Please enter the field name.");
            }
            if (!SKMDKMConstants.CustomFieldTypes_All.Contains(objDTO.FieldType))
            {
                throw new InvalidOperationException("Please select the field type: " + string.Join(", ", SKMDKMConstants.CustomFieldTypes_All) + ".");
            }

            var otherNames = await _db.ProgrammeCustomFields
                .Where(f => f.ProgrammeId == objDTO.ProgrammeId && f.Id != objDTO.Id)
                .Select(f => f.FieldName)
                .ToListAsync();
            if (otherNames.Any(n => string.Equals(n.Trim(), name, StringComparison.OrdinalIgnoreCase)))
            {
                throw new InvalidOperationException($"This programme already has a field called \"{name}\".");
            }
        }

        // Only a programme nothing uses yet can be deleted (e.g. one added by mistake), with its custom fields, which have no
        // values while no student takes it. One with students, intakes, courses or classes is retired (Active) instead.
        // Programmes cascades a delete into some CMS tables (Courses, TuitionFees...), so any CMS record refuses it too.
        public async Task<int> Delete(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await TVETProgrammes(_db).FirstOrDefaultAsync(p => p.Id == id);
                if (obj == null)
                {
                    return 0;
                }
                var uses = new List<string>();
                if (await _db.TVETEnrollments.AnyAsync(e => e.ProgrammeId == id)) uses.Add("students");
                if (await _db.TVETCompanies.AnyAsync(b => b.ProgrammeId == id)) uses.Add("batches");
                if (await _db.SKMDKMCourses.AnyAsync(c => c.ProgrammeId == id)) uses.Add("competency units");
                if (await HasClasses(_db, id)) uses.Add("classes");
                if (await _db.Enrollments.AnyAsync(e => e.ProgrammeId == id) || await _db.Students.AnyAsync(s => s.ProgrammeId == id)
                    || await _db.Courses.AnyAsync(c => c.ProgrammeId == id) || await _db.TuitionFees.AnyAsync(t => t.ProgrammeId == id)
                    || await _db.ProgrammePlans.AnyAsync(p => p.ProgrammeId == id)
                    || await _db.FinDocsLists.AnyAsync(f => f.ProgrammeId == id))
                {
                    uses.Add("CMS records");
                }
                var fields = await _db.ProgrammeCustomFields.Where(f => f.ProgrammeId == id).ToListAsync();
                foreach (var field in fields)
                {
                    if (await HasValues(_db, field.Id))
                    {
                        uses.Add("custom field values");
                        break;
                    }
                }
                if (uses.Any())
                {
                    throw new InvalidOperationException($"{obj.Name} has {string.Join(", ", uses)}, so it can't be deleted. Untick Active to retire it instead.");
                }

                _db.ProgrammeCustomFields.RemoveRange(fields);
                _db.SKMDKMProgrammeLetterThresholds.RemoveRange(await _db.SKMDKMProgrammeLetterThresholds.Where(t => t.ProgrammeId == id).ToListAsync());
                _db.Programmes.Remove(obj);
                return await _db.SaveChangesAsync();
            }
        }

        // A field's values are in its programme's module, or in EnrollmentCustomFieldValues for a CMS enrollment (the field is a
        // ProgrammeCustomFields row, like a CMS programme's); all three are checked so the rule doesn't depend on that.
        private static async Task<bool> HasValues(ApplicationDbContext _db, int fieldId) =>
            await _db.SKMStudentCustomFieldValues.AnyAsync(v => v.ProgrammeCustomFieldId == fieldId)
            || await _db.DKMStudentCustomFieldValues.AnyAsync(v => v.ProgrammeCustomFieldId == fieldId)
            || await _db.EnrollmentCustomFieldValues.AnyAsync(v => v.ProgrammeCustomFieldId == fieldId);

        // Only a field nobody has a value for can be deleted, so a delete never removes captured values.
        public async Task<int> DeleteField(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.ProgrammeCustomFields.FirstOrDefaultAsync(f => f.Id == id);
                if (obj == null)
                {
                    return 0;
                }
                if (await HasValues(_db, id))
                {
                    return -1;
                }

                _db.ProgrammeCustomFields.Remove(obj);
                return await _db.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<SKMDKMProgrammeCustomFieldDTO>> GetFields(int programmeId, bool activeOnly = false)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.ProgrammeCustomFields
                    .Where(f => f.ProgrammeId == programmeId && (!activeOnly || f.IsActive))
                    .OrderBy(f => f.DisplayOrder).ThenBy(f => f.Id)
                    .ToListAsync();
                return _mapper.Map<IEnumerable<ProgrammeCustomField>, IEnumerable<SKMDKMProgrammeCustomFieldDTO>>(data);
            }
        }

        public async Task<IEnumerable<SKMDKMProgrammeCustomFieldDTO>> GetFieldsByProgrammeName(string? programmeName, bool activeOnly = false)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var name = programmeName?.Trim();
                var programme = await TVETProgrammes(_db).FirstOrDefaultAsync(p => p.Name == name);
                if (programme == null)
                {
                    return new List<SKMDKMProgrammeCustomFieldDTO>();
                }
                var data = await _db.ProgrammeCustomFields
                    .Where(f => f.ProgrammeId == programme.Id && (!activeOnly || f.IsActive))
                    .OrderBy(f => f.DisplayOrder).ThenBy(f => f.Id)
                    .ToListAsync();
                return _mapper.Map<IEnumerable<ProgrammeCustomField>, IEnumerable<SKMDKMProgrammeCustomFieldDTO>>(data);
            }
        }

        // ----- Custom field values (saved by each module's student repository) -----

        // Null when the stored value suits the field's type (a blank value always does).
        public static string? ValueProblem(string fieldName, string fieldType, string? value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return null;
            }
            value = value.Trim();
            if (fieldType == SKMDKMConstants.CustomFieldType_Date
                && !DateTime.TryParseExact(value, StoredDateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out _))
            {
                return $"{fieldName} must be a date.";
            }
            if (fieldType == SKMDKMConstants.CustomFieldType_Number
                && !double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out _))
            {
                return $"{fieldName} must be a number.";
            }
            return null;
        }

        // The stored text for a value typed into the box that suits the field's type.
        public static string? ToStoredValue(string fieldType, string? text, DateTime? date, double? number)
        {
            if (fieldType == SKMDKMConstants.CustomFieldType_Date)
            {
                return date?.ToString(StoredDateFormat, CultureInfo.InvariantCulture);
            }
            if (fieldType == SKMDKMConstants.CustomFieldType_Number)
            {
                return number?.ToString(CultureInfo.InvariantCulture);
            }
            return text;
        }

        public static DateTime? StoredDate(string? value) =>
            DateTime.TryParseExact(value, StoredDateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out var date) ? date : null;

        public static double? StoredNumber(string? value) =>
            double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out var number) ? number : null;

        // How a stored value is shown: a date as d/M/yyyy, anything else as it was typed.
        public static string DisplayValue(string? fieldType, string? value)
        {
            if (fieldType == SKMDKMConstants.CustomFieldType_Date && StoredDate(value) is DateTime date)
            {
                return date.ToString("d/M/yyyy", CultureInfo.InvariantCulture);
            }
            return value ?? "";
        }
    }
}
