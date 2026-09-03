using AutoMapper;
using CMS_Business.Repository.IRepository;
using CMS_DataAccess;
using CMS_DataAccess.Data;
using CMS_Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_Business.Repository
{
    public class EnrollmentRepository : IEnrollmentRepository
    {

        private readonly IDbContextFactory<ApplicationDbContext> _context;
        private readonly IMapper _mapper;

        public EnrollmentRepository(IDbContextFactory<ApplicationDbContext> context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<EnrollmentDTO> Create(EnrollmentDTO objDTO)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = _mapper.Map<EnrollmentDTO, Enrollment>(objDTO);
                obj.CreatedDate = DateTime.UtcNow.AddHours(8);
                var addedObj = _db.Enrollments.Add(obj);
                await _db.SaveChangesAsync();

                return _mapper.Map<Enrollment, EnrollmentDTO>(addedObj.Entity);
            }
        }

        public async Task<int> Delete(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.Enrollments.FirstOrDefaultAsync(u=> u.Id == id);
                if (obj != null)
                {
                    _db.Enrollments.Remove(obj);
                    return await _db.SaveChangesAsync();
                }
                return 0;
            }
        }

        public async Task<EnrollmentDTO> Get(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.Enrollments.FirstOrDefaultAsync(u => u.Id == id);
                if (obj != null)
                {
                    return _mapper.Map<Enrollment, EnrollmentDTO>(obj);
                }
                return new EnrollmentDTO();
            }
        }

        public async Task<Guid> IssueAcceptanceToken(int enrollmentId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.Enrollments.FirstOrDefaultAsync(u => u.Id == enrollmentId);
                if (obj == null)
                {
                    throw new InvalidOperationException($"Enrollment {enrollmentId} not found.");
                }

                var now = DateTime.UtcNow.AddHours(8);
                // Reuse an existing unexpired, unconsumed token so re-sending the email doesn't
                // invalidate a link that's already sitting in the recipient's inbox.
                if (obj.AcceptanceToken == null || obj.AcceptanceTokenConsumedUtc != null
                    || obj.AcceptanceTokenExpiresUtc == null || obj.AcceptanceTokenExpiresUtc < now)
                {
                    obj.AcceptanceToken = Guid.NewGuid();
                    obj.AcceptanceTokenExpiresUtc = now.AddDays(60);
                    obj.AcceptanceTokenConsumedUtc = null;
                    await _db.SaveChangesAsync();
                }

                return obj.AcceptanceToken.Value;
            }
        }

        public async Task<EnrollmentDTO> GetByAcceptanceToken(Guid token)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.Enrollments.FirstOrDefaultAsync(u => u.AcceptanceToken == token);
                if (obj != null)
                {
                    return _mapper.Map<Enrollment, EnrollmentDTO>(obj);
                }
                return new EnrollmentDTO();
            }
        }

        public async Task<EnrollmentDTO> ConsumeAcceptanceToken(Guid token)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.Enrollments.FirstOrDefaultAsync(u => u.AcceptanceToken == token);
                if (obj == null)
                {
                    throw new InvalidOperationException("This acceptance link is invalid.");
                }

                var now = DateTime.UtcNow.AddHours(8);
                if (obj.AcceptanceTokenConsumedUtc != null)
                {
                    throw new InvalidOperationException("This offer has already been accepted.");
                }
                if (obj.AcceptanceTokenExpiresUtc == null || obj.AcceptanceTokenExpiresUtc < now)
                {
                    throw new InvalidOperationException("This acceptance link has expired.");
                }
                if (obj.Status != "Pending")
                {
                    throw new InvalidOperationException("This enrollment is no longer pending acceptance.");
                }

                obj.Status = "Active";
                obj.AcceptanceDate = now;
                obj.AcceptanceTokenConsumedUtc = now;
                await _db.SaveChangesAsync();
                return _mapper.Map<Enrollment, EnrollmentDTO>(obj);
            }
        }

        public async Task<IEnumerable<EnrollmentDTO>> GetAll()
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.Enrollments.ToListAsync();
                return _mapper.Map<IEnumerable<Enrollment>, IEnumerable<EnrollmentDTO>>(data);
            }
        }

        public async Task<IEnumerable<object>> GetAll_WithSemClass()  // Join table for expand details
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var result = from e in _db.Enrollments
                             join s in _db.Semesters on e.SemesterId equals s.Id
                             join c in _db.Classes on e.ClassId equals c.Id
                             select new
                             {
                                 e.Id,
                                 e.StudentId,
                                 e.SchoolId,
                                 e.ProgrammeId,
                                 SemesterId = e.SemesterId,
                                 SemesterName = s.Name,  // From joined Semesters
                                 ClassId = e.ClassId,
                                 ClassName = c.Name,     // From joined Classes
                                 e.Status,
                                 e.Remarks,
                                 e.CreatedDate,
                                 e.CreatedByUserId,
                                 e.UpdatedDate,
                                 e.UpdatedByUserId,
                                 e.AcceptanceDate,
                                 e.ModeOfStudy,
                                 e.Duration,
                                 e.IntakeId,
                                 e.StudentNumber
                             };

                return await result.ToListAsync();
            }
        }

        public async Task<IEnumerable<EnrollmentDTO>> GetAllWithDetails()
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            return await GetWithDetailsInternal(_db, null);
        }

        public async Task<IEnumerable<EnrollmentDTO>> GetAllWithDetailsByStudentId(int studentId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            return await GetWithDetailsInternal(_db, studentId);
        }

        private static async Task<IEnumerable<EnrollmentDTO>> GetWithDetailsInternal(ApplicationDbContext _db, int? studentId)
        {
            // Fetch the basic enrollment information along with associated classes in a flat structure
            var query = from ec in _db.EnrollmentClasses
                        join e in _db.Enrollments on ec.EnrollmentId equals e.Id
                        join c in _db.Classes on ec.ClassId equals c.Id
                        join s in _db.Semesters on c.SemesterId equals s.Id
                        join p in _db.Programmes on e.ProgrammeId equals p.Id
                        join st in _db.Students on e.StudentId equals st.Id
                        join es in _db.Semesters on e.SemesterId equals es.Id into enrollSemGroup
                        from enrollSem in enrollSemGroup.DefaultIfEmpty()
                        join co in _db.Courses on c.CourseId equals co.Id into courseGroup
                        from course in courseGroup.DefaultIfEmpty()
                        select new
                        {
                            EnrollmentId = e.Id,
                            e.StudentId,
                            SchoolId = p.SchoolId,
                            ProgrammeId = e.ProgrammeId,
                            ProgrammeName = p.Name,
                            ProgrammeCode = p.Code,
                            ProgrammeRemark = p.Remark,
                            EnrollmentSemesterId = e.SemesterId,
                            EnrollmentSemesterName = enrollSem != null ? enrollSem.Name : "",
                            ClassSemesterId = c.SemesterId,
                            ClassSemesterName = s.Name,
                            ClassSemesterStartDate = s.StartDate,
                            ClassId = ec.ClassId,
                            ClassName = c.Name,
                            CourseId = course != null ? course.Id : 0,
                            CourseName = course != null ? course.Name : "",
                            CourseCode = course != null ? course.Code : "",
                            CreditHour = course != null ? course.CreditHour : 0,
                            e.Status,
                            e.CreatedDate,
                            e.CreatedByUserId,
                            e.UpdatedDate,
                            e.UpdatedByUserId,
                            e.AcceptanceDate,
                            st.ModeOfStudy,
                            st.Duration,
                            st.IntakeId,
                            StudentNumber = e.StudentNumber,  // Get StudentNumber from Enrollment table
                            st.FormalName
                        };

            if (studentId.HasValue)
            {
                query = query.Where(x => x.StudentId == studentId.Value);
            }

            var enrollmentsWithClasses = await query.ToListAsync();

            // Group and transform the flat structure into EnrollmentDTOs with nested SemesterGroup and ClassInfo
            var enrollmentDTOs = enrollmentsWithClasses
                .GroupBy(x => x.EnrollmentId)
                .Select(g =>
                {
                    var first = g.First();

                    var semesterGroups = g.GroupBy(x => x.ClassSemesterId)
                        .OrderBy(sg => sg.Key)
                        .Select(sg => new SemesterGroup
                        {
                            SemesterId = sg.First().ClassSemesterId,
                            SemesterName = sg.First().ClassSemesterName,
                            SemesterStartDate = sg.First().ClassSemesterStartDate,
                            Classes = sg.Select(cg => new ClassInfo
                            {
                                ClassId = cg.ClassId,
                                ClassName = cg.ClassName,
                                CourseId = cg.CourseId,
                                CourseName = cg.CourseName,
                                CourseCode = cg.CourseCode,
                                CreditHour = cg.CreditHour
                            }).ToList()
                        }).ToList();

                    return new EnrollmentDTO
                    {
                        Id = first.EnrollmentId,
                        StudentId = first.StudentId,
                        SchoolId = first.SchoolId,
                        ProgrammeId = first.ProgrammeId,
                        ProgrammeName = first.ProgrammeName,
                        ProgrammeCode = first.ProgrammeCode,
                        ProgrammeRemark = first.ProgrammeRemark,
                        Status = first.Status,
                        CreatedDate = first.CreatedDate,
                        CreatedByUserId = first.CreatedByUserId,
                        UpdatedDate = first.UpdatedDate,
                        UpdatedByUserId = first.UpdatedByUserId,
                        AcceptanceDate = first.AcceptanceDate,
                        ModeOfStudy = first.ModeOfStudy,
                        //Duration = first.Duration,
                        Duration = double.TryParse(first.Duration, out double durationValue) ? (double?)durationValue : null,
                        IntakeId = first.IntakeId,
                        StudentNumber = first.StudentNumber,
                        FormalName = first.FormalName,
                        ClassId = first.ClassId,
                        ClassName = first.ClassName,
                        SemesterId = first.EnrollmentSemesterId,
                        SemesterName = first.EnrollmentSemesterName,
                        ClassesGroupedBySemester = semesterGroups
                    };
                }).ToList();

            return enrollmentDTOs;
        }

        public async Task<IEnumerable<EnrollmentDTO>> GetAllEnrollmentListByStudentId(int studentId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.Enrollments.Where(x => x.StudentId == studentId).ToListAsync();
                return _mapper.Map<IEnumerable<Enrollment>, IEnumerable<EnrollmentDTO>>(data);
            }
        }

        public async Task<IEnumerable<EnrollmentDTO>> GetByProgrammeId(int programmeId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.Enrollments.Where(x => x.ProgrammeId == programmeId).ToListAsync();
                return _mapper.Map<IEnumerable<Enrollment>, IEnumerable<EnrollmentDTO>>(data);
            }
        }        

        public async Task<IEnumerable<EnrollmentDTO>> GetBySemesterAndProgramme(int semesterId, int programmeId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.Enrollments.Where(x => x.SemesterId == semesterId && x.ProgrammeId == programmeId).ToListAsync();
                return _mapper.Map<IEnumerable<Enrollment>, IEnumerable<EnrollmentDTO>>(data);
            }
        }

        public async Task<IEnumerable<EnrollmentDTO>> GetBySemesterId(int semesterId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.Enrollments.Where(x => x.SemesterId == semesterId).ToListAsync();
                return _mapper.Map<IEnumerable<Enrollment>, IEnumerable<EnrollmentDTO>>(data);
            }
        }

        public async Task<EnrollmentDTO> GetByStudentID(int studentId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.Enrollments.FirstOrDefaultAsync(u => u.StudentId == studentId);
                if (obj != null)
                {
                    return _mapper.Map<Enrollment, EnrollmentDTO>(obj);
                }
                return new EnrollmentDTO();
            }
        }
        
        public async Task<EnrollmentDTO> GetByStudentIDActivePending(int studentId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.Enrollments.Where(x => x.Status == "Active" || x.Status == "Pending").FirstOrDefaultAsync(u => u.StudentId == studentId);
                if (obj != null)
                {
                    return _mapper.Map<Enrollment, EnrollmentDTO>(obj);
                }
                return new EnrollmentDTO();
            }
        }

        public async Task<EnrollmentDTO> GetLatestEnrollmentByStudentID(int studentId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.Enrollments.OrderByDescending(dt => dt.CreatedDate).FirstOrDefaultAsync(u => u.StudentId == studentId);
                if (obj != null)
                {
                    return _mapper.Map<Enrollment, EnrollmentDTO>(obj);
                }
                return new EnrollmentDTO();
            }
        }

        public async Task<EnrollmentDTO> GetLatestActiveEnrollmentByStudentID(int studentId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.Enrollments
                    .Where(u => u.StudentId == studentId && u.Status == "Active")
                    .OrderByDescending(dt => dt.CreatedDate)
                    .FirstOrDefaultAsync();
                if (obj != null)
                {
                    return _mapper.Map<Enrollment, EnrollmentDTO>(obj);
                }
                return new EnrollmentDTO();
            }
        }

        public async Task<EnrollmentDTO> Update(EnrollmentDTO objDTO)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var objFromDb = await _db.Enrollments.FirstOrDefaultAsync(u => u.Id == objDTO.Id);
                if (objFromDb != null)
                {
                    objFromDb.StudentId = objDTO.StudentId;
                    objFromDb.SchoolId = objDTO.SchoolId;
                    objFromDb.ProgrammeId = objDTO.ProgrammeId;
                    objFromDb.SemesterId = objDTO.SemesterId;
                    objFromDb.ClassId = objDTO.ClassId;
                    objFromDb.Status = objDTO.Status;
                    objFromDb.EnrollmentType = objDTO.EnrollmentType;
                    objFromDb.Remarks = objDTO.Remarks;
                    objFromDb.CreatedDate = objDTO.CreatedDate;
                    objFromDb.CreatedByUserId = objDTO.CreatedByUserId;
                    objFromDb.UpdatedDate = objDTO.UpdatedDate;
                    objFromDb.UpdatedByUserId = objDTO.UpdatedByUserId;
                    objFromDb.AcceptanceDate = objDTO.AcceptanceDate;
                    objFromDb.ModeOfStudy = objDTO.ModeOfStudy;
                    objFromDb.Duration = objDTO.Duration;
                    objFromDb.IntakeId = objDTO.IntakeId;
                    objFromDb.StudentNumber = objDTO.StudentNumber;

                    objFromDb.IsVerifyRegistra = objDTO.IsVerifyRegistra;
                    objFromDb.DateVerifyRegsitra = objDTO.DateVerifyRegsitra;
                    objFromDb.IsVerifyFinance = objDTO.IsVerifyFinance;
                    objFromDb.DateVerifyFinance = objDTO.DateVerifyFinance;
                    objFromDb.IsSelfRegistered = objDTO.IsSelfRegistered;
                    objFromDb.RegistrationCode = objDTO.RegistrationCode;
                    objFromDb.PicEAUserId = objDTO.PicEAUserId;
                    objFromDb.IsVerifyEA = objDTO.IsVerifyEA;
                    objFromDb.DateVerifyEA = objDTO.DateVerifyEA;
                    objFromDb.HoldResult = objDTO.HoldResult;
                    objFromDb.RegistrationDate = objDTO.RegistrationDate;
                    objFromDb.GraduatedDate = objDTO.GraduatedDate;
                    objFromDb.SerialNo = objDTO.SerialNo;
                    _db.Enrollments.Update(objFromDb);
                    await _db.SaveChangesAsync();
                    return _mapper.Map<Enrollment, EnrollmentDTO>(objFromDb);
                }
                return objDTO;
            }
        }

        public async Task<IEnumerable<EnrollmentDTO>> GetNonRegisterClassEnrollment()
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var result = await (
                    from enrollment in _db.Enrollments
                    join st in _db.Students on enrollment.StudentId equals st.Id
                    join s in _db.Semesters on enrollment.SemesterId equals s.Id
                    join p in _db.Programmes on enrollment.ProgrammeId equals p.Id
                    join enrollmentClass in _db.EnrollmentClasses on enrollment.Id equals enrollmentClass.EnrollmentId into ecGroup
                    from ec in ecGroup.DefaultIfEmpty()
                    where ec == null
                    orderby enrollment.Id
                    select new EnrollmentDTO
                    {
                        Id = enrollment.Id,
                        StudentId = enrollment.StudentId,
                        ProgrammeId = enrollment.ProgrammeId,
                        FormalName = st.FormalName,
                        SemesterName = s.Name,
                        ProgrammeName = p.Name,
                        ProgrammeCode = p.Code,
                        ProgrammeRemark = p.Remark,
                        IntakeId = st.IntakeId,
                        StudentNumber = enrollment.StudentNumber,
                        Status = enrollment.Status,
                    }
                    ).ToListAsync();

                return result;
            }
        }

        public async Task<IEnumerable<EnrollmentDTO>> GetGraduatedStudent()
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.Enrollments.Where(x => x.Status == "Graduated" && x.SchoolId != 2).ToListAsync();
                return _mapper.Map<IEnumerable<Enrollment>, IEnumerable<EnrollmentDTO>>(data);
            }
        }

        public async Task<EnrollmentDTO?> GetBySerialNo(string serialNo)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.Enrollments.FirstOrDefaultAsync(u => u.SerialNo == serialNo);
                if (obj != null)
                {
                    return _mapper.Map<Enrollment, EnrollmentDTO>(obj);
                }
                return null;
            }
        }

        public async Task<IEnumerable<EnrollmentDTO>> GetListCourseEnrolled(int studentId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();

            var result = await _db.Enrollments
                .Where(e => e.StudentId == studentId)
                .Join(_db.EnrollmentClasses,
                      e => e.Id,
                      ec => ec.EnrollmentId,
                      (e, ec) => new { e, ec })
                .Join(_db.Classes,
                      temp => temp.ec.ClassId,
                      c => c.Id,
                      (temp, c) => new { temp.e, temp.ec, c })
                .Join(_db.Courses,
                      temp => temp.c.CourseId,
                      co => co.Id,
                      (temp, co) => new { temp.e, temp.ec, temp.c, co })
                .Join(_db.FinalResults,
                      temp => new { temp.e.StudentId, ClassId = temp.c.Id },
                      fr => new { fr.StudentId, fr.ClassId },
                      (temp, fr) => new { temp.e, temp.ec, temp.c, temp.co, fr })
                .Join(_db.ResultSlipDatas,
                      temp => new { temp.e.StudentId, temp.c.SemesterId },
                      rs => new { rs.StudentId, rs.SemesterId },
                      (temp, rs) => new EnrollmentDTO
                      {
                          SemesterId = temp.c.SemesterId,
                          ClassId = temp.ec.ClassId,
                          CourseName = temp.co.Name,
                          CourseCode = temp.co.Code,
                          CreditHour = temp.co.CreditHour,
                          Grade = temp.fr.Grade,
                          GradePoint = temp.fr.GradePoint,
                          GPA = rs.GPA,
                          CGPA = (double)rs.CGPA
                      })
                .OrderBy(r => r.SemesterId)
                .ToListAsync();

            return result;
        }

        public async Task<IEnumerable<EnrollmentDTO>> GetListCourseEnrolledByEnrollment(int enrollmentId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();

            var result = await _db.Enrollments
                .Where(e => e.Id == enrollmentId)
                .Join(_db.EnrollmentClasses,
                      e => e.Id,
                      ec => ec.EnrollmentId,
                      (e, ec) => new { e, ec })
                .Join(_db.Classes,
                      temp => temp.ec.ClassId,
                      c => c.Id,
                      (temp, c) => new { temp.e, temp.ec, c })
                .Join(_db.Courses,
                      temp => temp.c.CourseId,
                      co => co.Id,
                      (temp, co) => new { temp.e, temp.ec, temp.c, co })
                .Join(_db.FinalResults,
                      temp => new { temp.e.StudentId, ClassId = temp.c.Id },
                      fr => new { fr.StudentId, fr.ClassId },
                      (temp, fr) => new { temp.e, temp.ec, temp.c, temp.co, fr })
                .Join(_db.ResultSlipDatas,
                      temp => new { temp.e.StudentId, temp.c.SemesterId },
                      rs => new { rs.StudentId, rs.SemesterId },
                      (temp, rs) => new EnrollmentDTO
                      {
                          Id = temp.e.Id,
                          SemesterId = temp.c.SemesterId,
                          ClassId = temp.ec.ClassId,
                          CourseName = temp.co.Name,
                          CourseCode = temp.co.Code,
                          CreditHour = temp.co.CreditHour,
                          Grade = temp.fr.Grade,
                          GradePoint = temp.fr.GradePoint,
                          GPA = rs.GPA,
                          CGPA = (double)rs.CGPA,
                          CreatedDate = temp.ec.CreatedDate,
                          UpdatedDate = temp.e.UpdatedDate
                      })
                .OrderBy(r => r.SemesterId)
                .ThenBy(r => r.CourseCode)
                .ToListAsync();

            return result;
        }

    }
}
