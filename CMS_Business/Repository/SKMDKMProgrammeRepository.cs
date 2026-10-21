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
                if (!SKMDKMConstants.Modules_All.Contains(objDTO.Module))
                {
                    throw new InvalidOperationException("Please choose whether the programme is SKM or DKM.");
                }
                await EnsureValidProgramme(_db, objDTO);

                var obj = _mapper.Map<SKMDKMProgrammeDTO, SKMDKMProgramme>(objDTO);
                obj.Code = objDTO.Code.Trim();
                obj.Name = objDTO.Name.Trim();
                obj.CreatedDate = DateTime.UtcNow.AddHours(8);
                var addedObj = _db.SKMDKMProgrammes.Add(obj);
                await _db.SaveChangesAsync();

                return _mapper.Map<SKMDKMProgramme, SKMDKMProgrammeDTO>(addedObj.Entity);
            }
        }

        // The module never changes: the programme's students and classes are in that module's tables. The name can only
        // change while none of them uses it, because they store the name itself.
        public async Task<SKMDKMProgrammeDTO> Update(SKMDKMProgrammeDTO objDTO)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var objFromDb = await _db.SKMDKMProgrammes.FirstOrDefaultAsync(p => p.Id == objDTO.Id);
                if (objFromDb != null)
                {
                    objDTO.Module = objFromDb.Module;
                    await EnsureValidProgramme(_db, objDTO);
                    var name = objDTO.Name.Trim();
                    if (name != objFromDb.Name && await IsProgrammeNameUsed(_db, objFromDb.Module, objFromDb.Name))
                    {
                        throw new InvalidOperationException($"Students or classes already take \"{objFromDb.Name}\", so its name can't change. Add a new programme instead.");
                    }

                    // Copy every editable field. A field missing here is silently never saved.
                    objFromDb.Code = objDTO.Code.Trim();
                    objFromDb.Name = name;
                    objFromDb.Remark = objDTO.Remark;
                    objFromDb.StudyDuration = objDTO.StudyDuration;
                    objFromDb.Description = objDTO.Description;
                    objFromDb.IsActive = objDTO.IsActive;
                    objFromDb.UpdatedByUserId = objDTO.UpdatedByUserId;
                    objFromDb.UpdatedDate = DateTime.UtcNow.AddHours(8);

                    _db.SKMDKMProgrammes.Update(objFromDb);
                    await _db.SaveChangesAsync();
                    return _mapper.Map<SKMDKMProgramme, SKMDKMProgrammeDTO>(objFromDb);
                }
                return objDTO;
            }
        }

        // A programme needs a code and a name that no other programme of either module has: a student's programme name
        // alone says whether they are SKM or DKM.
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

            var otherNames = await _db.SKMDKMProgrammes.Where(p => p.Id != objDTO.Id).Select(p => p.Name).ToListAsync();
            if (otherNames.Any(n => string.Equals(n.Trim(), name, StringComparison.OrdinalIgnoreCase)))
            {
                throw new InvalidOperationException($"There is already a programme called \"{name}\".");
            }
        }

        private static async Task<bool> IsProgrammeNameUsed(ApplicationDbContext _db, string module, string name)
        {
            if (module == SKMDKMConstants.Module_DKM)
            {
                return await _db.DKMStudents.AnyAsync(s => s.Programme == name) || await _db.DKMClasses.AnyAsync(c => c.Programme == name);
            }
            return await _db.SKMStudents.AnyAsync(s => s.Programme == name) || await _db.SKMClasses.AnyAsync(c => c.Programme == name);
        }

        public async Task<SKMDKMProgrammeDTO> Get(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.SKMDKMProgrammes.FirstOrDefaultAsync(p => p.Id == id);
                if (obj != null)
                {
                    return _mapper.Map<SKMDKMProgramme, SKMDKMProgrammeDTO>(obj);
                }
                return new SKMDKMProgrammeDTO();
            }
        }

        public async Task<IEnumerable<SKMDKMProgrammeDTO>> GetAll()
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.SKMDKMProgrammes
                    .OrderBy(p => p.Module).ThenByDescending(p => p.IsActive).ThenBy(p => p.Name)
                    .ToListAsync();
                return _mapper.Map<IEnumerable<SKMDKMProgramme>, IEnumerable<SKMDKMProgrammeDTO>>(data);
            }
        }

        public async Task<List<string>> GetActiveNames(string module)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                return await _db.SKMDKMProgrammes
                    .Where(p => p.Module == module && p.IsActive)
                    .OrderBy(p => p.Name)
                    .Select(p => p.Name)
                    .ToListAsync();
            }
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
                if (!await _db.SKMDKMProgrammes.AnyAsync(p => p.Id == objDTO.SKMDKMProgrammeId))
                {
                    throw new InvalidOperationException("Programme not found.");
                }
                await EnsureValidField(_db, objDTO);

                var obj = _mapper.Map<SKMDKMProgrammeCustomFieldDTO, SKMDKMProgrammeCustomField>(objDTO);
                obj.FieldName = objDTO.FieldName.Trim();
                obj.CreatedDate = DateTime.UtcNow.AddHours(8);
                var addedObj = _db.SKMDKMProgrammeCustomFields.Add(obj);
                await _db.SaveChangesAsync();

                return _mapper.Map<SKMDKMProgrammeCustomField, SKMDKMProgrammeCustomFieldDTO>(addedObj.Entity);
            }
        }

        // A field never moves to another programme. Its type can't change once students have values, because those
        // values were written for the old type; add a new field instead.
        public async Task<SKMDKMProgrammeCustomFieldDTO> UpdateField(SKMDKMProgrammeCustomFieldDTO objDTO)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var objFromDb = await _db.SKMDKMProgrammeCustomFields.FirstOrDefaultAsync(f => f.Id == objDTO.Id);
                if (objFromDb != null)
                {
                    objDTO.SKMDKMProgrammeId = objFromDb.SKMDKMProgrammeId;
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

                    _db.SKMDKMProgrammeCustomFields.Update(objFromDb);
                    await _db.SaveChangesAsync();
                    return _mapper.Map<SKMDKMProgrammeCustomField, SKMDKMProgrammeCustomFieldDTO>(objFromDb);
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

            var otherNames = await _db.SKMDKMProgrammeCustomFields
                .Where(f => f.SKMDKMProgrammeId == objDTO.SKMDKMProgrammeId && f.Id != objDTO.Id)
                .Select(f => f.FieldName)
                .ToListAsync();
            if (otherNames.Any(n => string.Equals(n.Trim(), name, StringComparison.OrdinalIgnoreCase)))
            {
                throw new InvalidOperationException($"This programme already has a field called \"{name}\".");
            }
        }

        // A field's values are in its programme's module; both are checked so the rule doesn't depend on that.
        private static async Task<bool> HasValues(ApplicationDbContext _db, int fieldId) =>
            await _db.SKMStudentCustomFieldValues.AnyAsync(v => v.SKMDKMProgrammeCustomFieldId == fieldId)
            || await _db.DKMStudentCustomFieldValues.AnyAsync(v => v.SKMDKMProgrammeCustomFieldId == fieldId);

        // Only a field nobody has a value for can be deleted, so a delete never removes captured values.
        public async Task<int> DeleteField(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.SKMDKMProgrammeCustomFields.FirstOrDefaultAsync(f => f.Id == id);
                if (obj == null)
                {
                    return 0;
                }
                if (await HasValues(_db, id))
                {
                    return -1;
                }

                _db.SKMDKMProgrammeCustomFields.Remove(obj);
                return await _db.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<SKMDKMProgrammeCustomFieldDTO>> GetFields(int skmdkmProgrammeId, bool activeOnly = false)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.SKMDKMProgrammeCustomFields
                    .Where(f => f.SKMDKMProgrammeId == skmdkmProgrammeId && (!activeOnly || f.IsActive))
                    .OrderBy(f => f.DisplayOrder).ThenBy(f => f.Id)
                    .ToListAsync();
                return _mapper.Map<IEnumerable<SKMDKMProgrammeCustomField>, IEnumerable<SKMDKMProgrammeCustomFieldDTO>>(data);
            }
        }

        public async Task<IEnumerable<SKMDKMProgrammeCustomFieldDTO>> GetFieldsByProgrammeName(string? programmeName, bool activeOnly = false)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var name = programmeName?.Trim();
                var programme = await _db.SKMDKMProgrammes.FirstOrDefaultAsync(p => p.Name == name);
                if (programme == null)
                {
                    return new List<SKMDKMProgrammeCustomFieldDTO>();
                }
                var data = await _db.SKMDKMProgrammeCustomFields
                    .Where(f => f.SKMDKMProgrammeId == programme.Id && (!activeOnly || f.IsActive))
                    .OrderBy(f => f.DisplayOrder).ThenBy(f => f.Id)
                    .ToListAsync();
                return _mapper.Map<IEnumerable<SKMDKMProgrammeCustomField>, IEnumerable<SKMDKMProgrammeCustomFieldDTO>>(data);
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
