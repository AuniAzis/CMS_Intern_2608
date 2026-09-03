using AutoMapper;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CMS_Business.Repository.IRepository;
using CMS_DataAccess;
using CMS_DataAccess.Data;
using CMS_Models;

namespace CMS_Business.Repository
{
    public class StudentScholarshipRepository : IStudentScholarshipRepository
    {
        private readonly IDbContextFactory<ApplicationDbContext> _context;
        private readonly IMapper _mapper;

        public StudentScholarshipRepository(IDbContextFactory<ApplicationDbContext> context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<StudentScholarshipDTO> Create(StudentScholarshipDTO objDTO)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = new StudentScholarship
                {
                    StudentId = objDTO.StudentId,
                    ScholarshipTypeId = objDTO.ScholarshipTypeId,
                    AcademicPoints = objDTO.AcademicPoints,
                    DiscountValue = objDTO.DiscountValue,
                    OverrideDiscountValue = objDTO.OverrideDiscountValue,
                    Remarks = objDTO.Remarks,
                    ActiveSemesters = objDTO.ActiveSemesters,
                    FixedAmountDistribution = objDTO.FixedAmountDistribution,
                    OneTimeDeductionSemesters = objDTO.OneTimeDeductionSemesters,
                    IsActive = objDTO.IsActive,
                    CreatedDate = DateTime.UtcNow.AddHours(8),
                    CreatedByUserId = objDTO.CreatedByUserId
                };
                var addedObj = _db.StudentScholarships.Add(obj);
                await _db.SaveChangesAsync();
                return await Get(addedObj.Entity.Id);
            }
        }

        public async Task<int> Delete(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.StudentScholarships.FirstOrDefaultAsync(u => u.Id == id);
                if (obj != null)
                {
                    _db.StudentScholarships.Remove(obj);
                    return await _db.SaveChangesAsync();
                }
                return 0;
            }
        }

        public async Task<StudentScholarshipDTO> Get(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.StudentScholarships
                    .Include(s => s.Student)
                    .Include(s => s.ScholarshipType)
                    .FirstOrDefaultAsync(u => u.Id == id);
                if (obj != null)
                {
                    return MapToDTO(obj);
                }
                return new StudentScholarshipDTO();
            }
        }

        public async Task<IEnumerable<StudentScholarshipDTO>> GetAll()
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.StudentScholarships
                    .Include(s => s.Student)
                    .Include(s => s.ScholarshipType)
                    .OrderBy(s => s.Student.FormalName)
                    .ToListAsync();
                return data.Select(MapToDTO);
            }
        }

        public async Task<IEnumerable<StudentScholarshipDTO>> GetByStudentId(int studentId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.StudentScholarships
                    .Include(s => s.Student)
                    .Include(s => s.ScholarshipType)
                    .Where(s => s.StudentId == studentId)
                    .OrderBy(s => s.ScholarshipType.Name)
                    .ToListAsync();
                return data.Select(MapToDTO);
            }
        }

        public async Task<IEnumerable<StudentScholarshipDTO>> GetActiveByStudentId(int studentId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.StudentScholarships
                    .Include(s => s.Student)
                    .Include(s => s.ScholarshipType)
                    .Where(s => s.StudentId == studentId && s.IsActive && s.ScholarshipType.IsActive)
                    .OrderBy(s => s.ScholarshipType.Name)
                    .ToListAsync();
                return data.Select(MapToDTO);
            }
        }

        public async Task<StudentScholarshipDTO> Update(StudentScholarshipDTO objDTO)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var objFromDb = await _db.StudentScholarships.FirstOrDefaultAsync(u => u.Id == objDTO.Id);
                if (objFromDb != null)
                {
                    objFromDb.StudentId = objDTO.StudentId;
                    objFromDb.ScholarshipTypeId = objDTO.ScholarshipTypeId;
                    objFromDb.AcademicPoints = objDTO.AcademicPoints;
                    objFromDb.DiscountValue = objDTO.DiscountValue;
                    objFromDb.OverrideDiscountValue = objDTO.OverrideDiscountValue;
                    objFromDb.Remarks = objDTO.Remarks;
                    objFromDb.ActiveSemesters = objDTO.ActiveSemesters;
                    objFromDb.FixedAmountDistribution = objDTO.FixedAmountDistribution;
                    objFromDb.OneTimeDeductionSemesters = objDTO.OneTimeDeductionSemesters;
                    objFromDb.IsActive = objDTO.IsActive;
                    objFromDb.UpdatedDate = DateTime.UtcNow.AddHours(8);
                    objFromDb.UpdatedByUserId = objDTO.UpdatedByUserId;

                    _db.StudentScholarships.Update(objFromDb);
                    await _db.SaveChangesAsync();
                    return await Get(objFromDb.Id);
                }
                return objDTO;
            }
        }

        public async Task<IEnumerable<StudentFinanceSummaryDTO>> GetStudentFinanceSummary()
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var students = await _db.Students
                    //.Where(s => s.IsActive)
                    .ToListAsync();

                var enrollments = await _db.Enrollments
                    .Include(e => e.Programme)
                    .Include(e => e.Intake)
                    .ToListAsync();

                var programmes = await _db.Programmes.ToListAsync();
                var intakes = await _db.Intakes.ToListAsync();
                var semesters = await _db.Semesters.ToListAsync();
                var tuitionFees = await _db.TuitionFees
                    .Include(t => t.StartingSemester)
                    .Where(t => t.IsActive)
                    .ToListAsync();
                var studentScholarships = await _db.StudentScholarships
                    .Include(s => s.ScholarshipType)
                    .Where(s => s.IsActive && s.ScholarshipType.IsActive)
                    .ToListAsync();

                var result = new List<StudentFinanceSummaryDTO>();

                foreach (var student in students)
                {
                    // Get ALL enrollments for the student (one row per enrollment, like Enrollment List)
                    var studentEnrollments = enrollments
                        .Where(e => e.StudentId == student.Id)
                        .OrderByDescending(e => e.Id)
                        .ToList();

                    // If student has no enrollments, create one row using student data only
                    if (!studentEnrollments.Any())
                    {
                        var programmeId = student.ProgrammeId;
                        var programme = programmes.FirstOrDefault(p => p.Id == programmeId);
                        
                        // Filter: Only include diploma students
                        if (programme == null || !programme.Name.Contains("Diploma", StringComparison.OrdinalIgnoreCase))
                            continue;

                        var intakeId = student.IntakeId;
                        var intake = intakes.FirstOrDefault(i => i.Id == intakeId);

                        var scholarships = studentScholarships.Where(s => s.StudentId == student.Id).ToList();
                        var scholarshipNames = string.Join(", ", scholarships.Select(s => s.ScholarshipType.Name));
                        var tuitionFeeAmount = GetTuitionFeeForStudent(tuitionFees, semesters, programmeId, null, null);
                        decimal scholarshipAmount = 0;
                        var scholarshipDetails = new List<string>();

                        foreach (var scholarship in scholarships)
                        {
                            var discountValue = scholarship.OverrideDiscountValue ?? scholarship.DiscountValue;
                            decimal amount = 0;
                            if (scholarship.ScholarshipType.DiscountType == "Percentage")
                            {
                                amount = tuitionFeeAmount * (discountValue / 100);
                                scholarshipDetails.Add($"{scholarship.ScholarshipType.Name}: {discountValue}% = RM {amount:N2}");
                            }
                            else
                            {
                                amount = discountValue;
                                scholarshipDetails.Add($"{scholarship.ScholarshipType.Name}: RM {amount:N2}");
                            }
                            scholarshipAmount += amount;
                        }

                        var academicPoints = scholarships.Where(s => s.AcademicPoints.HasValue)
                            .Select(s => s.AcademicPoints.Value)
                            .DefaultIfEmpty(0)
                            .Average();

                        result.Add(new StudentFinanceSummaryDTO
                        {
                            StudentId = student.Id,
                            StudentNumber = student.StudentNumber,
                            StudentName = student.FormalName,
                            VitroxEmail = student.VitroxEmail,
                            IntakeId = intakeId,
                            IntakeName = intake?.Name,
                            ProgrammeId = programmeId,
                            ProgrammeName = programme?.Name,
                            ProgrammeCode = programme?.Code,
                            EnrollmentId = null,
                            StartingSemesterId = null,
                            EnrollmentStatus = null,
                            ModeOfStudy = student.ModeOfStudy,
                            TuitionFeeAmount = tuitionFeeAmount,
                            AcademicPoints = academicPoints > 0 ? (decimal?)academicPoints : null,
                            EntitledScholarships = scholarshipNames,
                            ScholarshipAmount = scholarshipAmount,
                            ScholarshipDetails = string.Join("; ", scholarshipDetails)
                        });
                        continue;
                    }

                    // Create one row per enrollment (so students with multiple programmes show multiple rows)
                    foreach (var enrollment in studentEnrollments)
                    {
                        var programmeId = enrollment.ProgrammeId;
                        var programme = programmes.FirstOrDefault(p => p.Id == programmeId);

                        // Filter: Only include diploma students
                        if (programme == null || !programme.Name.Contains("Diploma", StringComparison.OrdinalIgnoreCase))
                            continue;

                        var intakeId = enrollment.IntakeId ?? student.IntakeId;
                        var intake = intakes.FirstOrDefault(i => i.Id == intakeId);

                        // Get tuition fee based on programme, enrollment starting semester, and registration date
                        var enrollmentStartingSemesterId = enrollment.SemesterId;
                        var tuitionFeeAmount = GetTuitionFeeForStudent(tuitionFees, semesters, programmeId, enrollmentStartingSemesterId, enrollment.RegistrationDate);

                        // Get scholarships for the student
                        var scholarships = studentScholarships.Where(s => s.StudentId == student.Id).ToList();
                        var scholarshipNames = string.Join(", ", scholarships.Select(s => s.ScholarshipType.Name));

                        // Calculate scholarship amount
                        decimal scholarshipAmount = 0;
                        var scholarshipDetails = new List<string>();

                        foreach (var scholarship in scholarships)
                        {
                            var discountValue = scholarship.OverrideDiscountValue ?? scholarship.DiscountValue;
                            decimal amount = 0;

                            if (scholarship.ScholarshipType.DiscountType == "Percentage")
                            {
                                amount = tuitionFeeAmount * (discountValue / 100);
                                scholarshipDetails.Add($"{scholarship.ScholarshipType.Name}: {discountValue}% = RM {amount:N2}");
                            }
                            else
                            {
                                amount = discountValue;
                                scholarshipDetails.Add($"{scholarship.ScholarshipType.Name}: RM {amount:N2}");
                            }

                            scholarshipAmount += amount;
                        }

                        // Get academic points
                        var academicPoints = scholarships.Where(s => s.AcademicPoints.HasValue)
                            .Select(s => s.AcademicPoints.Value)
                            .DefaultIfEmpty(0)
                            .Average();

                        // Get student number from Enrollment table, fallback to Student table
                        var studentNumber = enrollment.StudentNumber ?? student.StudentNumber;

                        result.Add(new StudentFinanceSummaryDTO
                        {
                            StudentId = student.Id,
                            StudentNumber = studentNumber,
                            StudentName = student.FormalName,
                            VitroxEmail = student.VitroxEmail,
                            IntakeId = intakeId,
                            IntakeName = intake?.Name,
                            ProgrammeId = programmeId,
                            ProgrammeName = programme?.Name,
                            ProgrammeCode = programme?.Code,
                            EnrollmentId = enrollment.Id,
                            StartingSemesterId = enrollment.SemesterId,
                            EnrollmentStatus = enrollment.Status,
                            ModeOfStudy = enrollment.ModeOfStudy ?? student.ModeOfStudy,
                            RegistrationDate = enrollment.RegistrationDate,
                            TuitionFeeAmount = tuitionFeeAmount,
                            AcademicPoints = academicPoints > 0 ? (decimal?)academicPoints : null,
                            EntitledScholarships = scholarshipNames,
                            ScholarshipAmount = scholarshipAmount,
                            ScholarshipDetails = string.Join("; ", scholarshipDetails)
                        });
                    }
                }

                // Sort by Starting Semester ID, then by Student Name
                return result.OrderBy(r => r.StartingSemesterId ?? int.MaxValue).ThenBy(r => r.StudentName);
            }
        }

        public async Task<StudentFinanceSummaryDTO> GetStudentFinanceSummaryById(int studentId)
        {
            var allSummaries = await GetStudentFinanceSummary();
            // Pick the latest enrollment (highest EnrollmentId) for the student
            return allSummaries
                .Where(s => s.StudentId == studentId)
                .OrderByDescending(s => s.EnrollmentId ?? 0)
                .FirstOrDefault() ?? new StudentFinanceSummaryDTO();
        }

        /// <summary>
        /// Gets the appropriate tuition fee for a student based on their programme, starting semester, and registration date.
        /// Logic:
        /// 1. First, if student has a registration date, try EffectiveDate-based matching:
        ///    find tuition fees where EffectiveDate is on or before the student's registration date (most recent first)
        /// 2. If no EffectiveDate match, try to find an exact semester match (programme + starting semester)
        /// 3. If no exact match, find the most recent semester-based tuition fee for the programme 
        ///    where the tuition fee's starting semester is before or equal to the student's starting semester
        /// 4. If still no match, get the EARLIEST tuition fee for the programme
        /// </summary>
        private decimal GetTuitionFeeForStudent(List<TuitionFee> tuitionFees, List<Semester> semesters, int? programmeId, int? enrollmentStartingSemesterId, DateTime? registrationDate)
        {
            if (programmeId == null)
                return 0;

            // Get all tuition fees for this programme
            var programmeTuitionFees = tuitionFees.Where(t => t.ProgrammeId == programmeId).ToList();
            
            if (!programmeTuitionFees.Any())
                return 0;

            // If student has a registration date, try EffectiveDate-based matching FIRST
            // EffectiveDate-based fees represent updated fee schedules and should take precedence
            if (registrationDate.HasValue)
            {
                // Find tuition fees that have an EffectiveDate on or before the student's registration date
                var effectiveDateFee = programmeTuitionFees
                    .Where(t => t.EffectiveDate.HasValue && t.EffectiveDate.Value <= registrationDate.Value)
                    .OrderByDescending(t => t.EffectiveDate.Value)
                    .FirstOrDefault();

                if (effectiveDateFee != null)
                    return effectiveDateFee.FeeAmount;
            }

            // If student has a starting semester, try to find the appropriate tuition fee (semester-based)
            if (enrollmentStartingSemesterId.HasValue)
            {
                // Get the student's starting semester
                var studentStartingSemester = semesters.FirstOrDefault(s => s.Id == enrollmentStartingSemesterId.Value);
                
                if (studentStartingSemester != null)
                {
                    // Try exact match first
                    var exactMatch = programmeTuitionFees.FirstOrDefault(t => t.StartingSemesterId == enrollmentStartingSemesterId.Value);
                    if (exactMatch != null)
                        return exactMatch.FeeAmount;

                    // Find the most recent tuition fee where the starting semester is before or equal to student's starting semester
                    // We compare with semester start date
                    var applicableFees = programmeTuitionFees
                        .Where(t => 
                        {
                            var feeSemester = semesters.FirstOrDefault(s => s.Id == t.StartingSemesterId);
                            return feeSemester != null && feeSemester.StartDate <= studentStartingSemester.StartDate;
                        })
                        .OrderByDescending(t => 
                        {
                            var feeSemester = semesters.FirstOrDefault(s => s.Id == t.StartingSemesterId);
                            return feeSemester?.StartDate ?? DateTime.MinValue;
                        })
                        .FirstOrDefault();

                    if (applicableFees != null)
                        return applicableFees.FeeAmount;
                }
            }

            // Fallback: Get the EARLIEST tuition fee for the programme (by semester start date or effective date)
            // This handles cases where student has no semester assigned yet
            var earliestFee = programmeTuitionFees
                .OrderBy(t => 
                {
                    var feeSemester = semesters.FirstOrDefault(s => s.Id == t.StartingSemesterId);
                    return feeSemester?.StartDate ?? t.EffectiveDate ?? DateTime.MaxValue;
                })
                .FirstOrDefault();

            return earliestFee?.FeeAmount ?? 0;
        }

        private StudentScholarshipDTO MapToDTO(StudentScholarship obj)
        {
            return new StudentScholarshipDTO
            {
                Id = obj.Id,
                StudentId = obj.StudentId,
                StudentName = obj.Student?.FormalName,
                StudentNumber = obj.Student?.StudentNumber,
                ScholarshipTypeId = obj.ScholarshipTypeId,
                ScholarshipName = obj.ScholarshipType?.Name,
                ScholarshipCode = obj.ScholarshipType?.Code,
                DiscountType = obj.ScholarshipType?.DiscountType,
                DiscountValue = obj.DiscountValue,
                AcademicPoints = obj.AcademicPoints,
                OverrideDiscountValue = obj.OverrideDiscountValue,
                Remarks = obj.Remarks,
                ActiveSemesters = obj.ActiveSemesters,
                FixedAmountDistribution = obj.FixedAmountDistribution,
                OneTimeDeductionSemesters = obj.OneTimeDeductionSemesters,
                IsGpaBased = obj.ScholarshipType?.IsGpaBased ?? false,
                MinimumGpa = obj.ScholarshipType?.MinimumGpa,
                IsActive = obj.IsActive,
                CreatedDate = obj.CreatedDate,
                CreatedByUserId = obj.CreatedByUserId,
                UpdatedDate = obj.UpdatedDate,
                UpdatedByUserId = obj.UpdatedByUserId
            };
        }
    }
}
