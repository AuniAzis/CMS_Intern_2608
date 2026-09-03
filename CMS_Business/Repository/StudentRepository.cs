using AutoMapper;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMS_Business.Repository.IRepository;
using CMS_DataAccess;
using CMS_DataAccess.Data;
using CMS_Models;
using CMS_DataAccess.Dapper.DataDataAccess;

namespace CMS_Business.Repository
{
    public class StudentRepository : IStudentRepository
    {
        private readonly IDbContextFactory<ApplicationDbContext> _context; // private readonly ApplicationDbContext _db;
        private readonly IMapper _mapper;
        //private readonly ISqlDataAccess _sql;

        //public StudentRepository(IDbContextFactory<ApplicationDbContext> context, IMapper mapper, ISqlDataAccess sql)
        //{
        //    _context = context;
        //    _mapper = mapper;
        //    _sql = sql;
        //}
        
        public StudentRepository(IDbContextFactory<ApplicationDbContext> context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<StudentDTO> Create(StudentDTO objDTO)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = _mapper.Map<StudentDTO, Student>(objDTO);
                var addedObj = _db.Students.Add(obj);
                await _db.SaveChangesAsync();

                return _mapper.Map<Student, StudentDTO>(addedObj.Entity);
            }

        }

        public async Task<int> Delete(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.Students.FirstOrDefaultAsync(u => u.Id == id);
                if (obj != null)
                {
                    _db.Students.Remove(obj);
                    return await _db.SaveChangesAsync();
                }
                return 0;
            }

        }

        public async Task<StudentDTO> Get(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                //var obj = await _db.Students.Include(u=>u.Category).Include(u=>u.ProductPrices).FirstOrDefaultAsync(u => u.Id==id);
                var obj = await _db.Students.Include(u => u.Addresses).FirstOrDefaultAsync(u => u.Id == id);
                if (obj != null)
                {
                    return _mapper.Map<Student, StudentDTO>(obj);
                }
                return new StudentDTO();
            }

        }

        public async Task<int> GetCount()
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                int count = await _db.Students.CountAsync(); //.Include(u => u.Addresses));
                return count;
            }
        }

        public async Task<IEnumerable<StudentDTO>> GetAll()
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.Students.Include(u => u.Addresses).ToListAsync();
                return _mapper.Map<IEnumerable<Student>, IEnumerable<StudentDTO>>(data);
                //_db.Students.Include(u => u.Addresses));
            }
        }

        //public async Task<IEnumerable<StudentDTO>> GetAllStudentEnrollment() => await _sql.LoadDataSQL<StudentDTO>("SELECT s.Id, s.FormalName, s.NRIC, s.Mobile, s.PersonalEmail, s.VitroxEmail, e.StudentNumber, e.IntakeId, e.ProgrammeId, p.Name AS ProgrammeName FROM Students s JOIN Enrollments e ON s.Id = e.StudentId JOIN Programmes p ON e.ProgrammeId = p.Id WHERE e.Id = (SELECT MAX(e2.Id) FROM Enrollments e2 WHERE e2.StudentId = e.StudentId) ORDER BY s.Id;");

        // Unlike GetAllStudentEnrollment (inner join, only students with an enrollment), this includes every
        // Student row and left-joins in the latest enrollment's Student ID/Intake/Programme/Status, falling back
        // to the legacy Student-level fields for students that were never enrolled.
        public async Task<IEnumerable<StudentDTO>> GetAllWithLatestEnrollment()
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.Students
                    .Select(s => new
                    {
                        Student = s,
                        LatestEnrollment = s.Enrollments
                            .OrderByDescending(e => e.Id)
                            .Select(e => new { e.StudentNumber, e.IntakeId, e.ProgrammeId, ProgrammeName = e.Programme.Name, e.Status, e.Programme.EducationLevelId })
                            .FirstOrDefault()
                    })
                    .OrderBy(x => x.Student.Id)
                    .ToListAsync();

                return data.Select(x => new StudentDTO
                {
                    Id = x.Student.Id,
                    FormalName = x.Student.FormalName,
                    NRIC = x.Student.NRIC,
                    Mobile = x.Student.Mobile,
                    PersonalEmail = x.Student.PersonalEmail,
                    VitroxEmail = x.Student.VitroxEmail,
                    StudentNumber = x.LatestEnrollment?.StudentNumber ?? x.Student.StudentNumber,
                    IntakeId = x.LatestEnrollment?.IntakeId ?? x.Student.IntakeId,
                    ProgrammeId = x.LatestEnrollment?.ProgrammeId ?? x.Student.ProgrammeId,
                    ProgrammeName = x.LatestEnrollment?.ProgrammeName,
                    EnrollmentStatus = x.LatestEnrollment?.Status,
                    EducationLevelId = x.LatestEnrollment?.EducationLevelId
                }).ToList();
            }
        }

        public async Task<IEnumerable<StudentDTO>> GetAllStudentEnrollment()
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var result = await (
                from s in _db.Students
                join e in _db.Enrollments on s.Id equals e.StudentId
                join p in _db.Programmes on e.ProgrammeId equals p.Id
                where e.Id == _db.Enrollments
                                .Where(e2 => e2.StudentId == e.StudentId)
                                .OrderByDescending(e2 => e2.Id)
                                .Select(e2 => e2.Id)
                                .FirstOrDefault()
                orderby s.Id
                select new StudentDTO
                {
                    Id = s.Id,
                    FormalName = s.FormalName,
                    NRIC = s.NRIC,
                    Mobile = s.Mobile,
                    PersonalEmail = s.PersonalEmail,
                    VitroxEmail = s.VitroxEmail,
                    StudentNumber = e.StudentNumber,
                    IntakeId = e.IntakeId,
                    ProgrammeId = e.ProgrammeId,
                    ProgrammeName = p.Name,
                    EnrollmentStatus = e.Status
                }).ToListAsync();

                return result;
            }
        }


        //public async Task<IEnumerable<StudentDTO>> GetAllStudentEnrollment() => await _sql.LoadDataSQL<StudentDTO>("SELECT s.Id, s.FormalName, s.NRIC, s.Mobile, s.PersonalEmail, s.VitroxEmail, e.StudentNumber, e.IntakeId, e.ProgrammeId, p.Name AS ProgrammeName FROM Students s LEFT JOIN Enrollments e ON s.Id = e.StudentId AND e.Id = (SELECT MAX(e2.Id) FROM Enrollments e2 WHERE e2.StudentId = e.StudentId) LEFT JOIN Programmes p ON e.ProgrammeId = p.Id WHERE e.ProgrammeId IS NULL OR s.SchoolId <> 2 ORDER BY s.Id;");

        //API
        public async Task<IEnumerable<object>> GetStudentIsActive()   //for internal MIS to get student data
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var result = from s in _db.Students
                             join p in _db.Programmes on s.ProgrammeId equals p.Id
                             where s.IsActive
                             select new 
                             {
                                 FormalName = s.FormalName,
                                 Gender = s.Gender,
                                 Mobile = s.Mobile,
                                 StudentNumber = s.StudentNumber,
                                 ProgrammeName = p.Name
                             };
                return await result.ToListAsync();
            }
        }
        public async Task<IEnumerable<dynamic>> GetStudentDiploma()   //for internal MIS to get student data
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var result = from s in _db.Students
                             join e in _db.Enrollments on s.Id equals e.StudentId
                             join p in _db.Programmes on e.ProgrammeId equals p.Id 
                             join sem in _db.Semesters on e.SemesterId equals sem.Id
                             where p.Name.Contains("Diploma") 
                             select new 
                             {
                                 StudentNumber = e.StudentNumber,
                                 FormalName = s.FormalName,
                                 Badge = s.BadgeId,
                                 Gender = s.Gender,
                                 Mobile = s.Mobile,
                                 ProgrammeName = p.Name,
                                 JoinDate = sem.StartDate,
                                 Status = e.Status,
                                 ProgrammeType = "Diploma"
                             };

                return await result.ToListAsync();
            }
        }
        
        
        public async Task<IEnumerable<dynamic>> GetStudents()   //for internal MIS to get student data
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var result = from s in _db.Students
                             join e in _db.Enrollments on s.Id equals e.StudentId
                             join p in _db.Programmes on e.ProgrammeId equals p.Id 
                             join sem in _db.Semesters on e.SemesterId equals sem.Id
                             where p.SchoolId != 2 && s.FormalName != "TESTDATA"
                             select new 
                             {
                                 StudentNumber = e.StudentNumber,
                                 FormalName = s.FormalName,
                                 Badge = s.BadgeId,
                                 Gender = s.Gender,
                                 Mobile = s.Mobile,
                                 ProgrammeName = p.Name,
                                 JoinDate = sem.StartDate,
                                 Status = e.Status,
                                 ProgrammeType = (p.Name.Contains("Diploma") || p.Name.Contains("Bridging Programme") || p.Name.Contains("Soft Intake"))
                                         ? "Diploma"
                                         : p.Name.Contains("Degree") ? "Degree" : ""
                             };

                return await result.ToListAsync();
            }
        }


        //public async Task<IEnumerable<StudentDTO>> GetLatest(int count)
        //{
        //    return _mapper.Map<IEnumerable<Student>, IEnumerable<StudentDTO>>(_db.Students.Take(count).Include(u => u.Addresses));
        //}


        //public async Task<IEnumerable<StudentDTO>> GetPageData(int skip, int take)
        //{
        //    return _mapper.Map<IEnumerable<Student>, IEnumerable<StudentDTO>>(_db.Students.Skip(skip).Take(take).Include(u => u.Addresses));
        //}

        public async Task<StudentDTO> Update(StudentDTO objDTO)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var objFromDb = await _db.Students.FirstOrDefaultAsync(u => u.Id == objDTO.Id);
                if (objFromDb != null)
                {
                    objFromDb.FormalName = objDTO.FormalName;
                    objFromDb.FirstName = objDTO.FirstName;
                    objFromDb.LastName = objDTO.LastName;
                    objFromDb.NickName = objDTO.NickName;
                    objFromDb.Gender = objDTO.Gender;
                    objFromDb.NRIC = objDTO.NRIC;
                    objFromDb.Passport = objDTO.Passport;
                    objFromDb.Mobile = objDTO.Mobile;
                    objFromDb.SocialMediaIDs = objDTO.SocialMediaIDs;
                    objFromDb.DOB = objDTO.DOB;
                    objFromDb.IsActive = objDTO.IsActive;
                    objFromDb.SchoolId = objDTO.SchoolId;
                    objFromDb.Remarks = objDTO.Remarks;
                    objFromDb.CrmLeadId = objDTO.CrmLeadId;
                    objFromDb.PersonalEmail = objDTO.PersonalEmail;
                    objFromDb.VitroxEmail = objDTO.VitroxEmail;
                    objFromDb.CreatedByUserId = objDTO.CreatedByUserId;
                    objFromDb.CreatedDate = objDTO.CreatedDate;
                    objFromDb.UpdatedDate = objDTO.UpdatedDate;

                    objFromDb.BadgeId = objDTO.BadgeId;
                    objFromDb.ProgrammeId = objDTO.ProgrammeId;
                    objFromDb.IntakeId = objDTO.IntakeId;
                    objFromDb.ImageUrl = objDTO.ImageUrl;

                    objFromDb.IsVerifyRegistra = objDTO.IsVerifyRegistra;
                    objFromDb.DateVerifyRegsitra = objDTO.DateVerifyRegsitra;
                    objFromDb.IsVerifyFinance = objDTO.IsVerifyFinance;
                    objFromDb.DateVerifyFinance = objDTO.DateVerifyFinance;
                    objFromDb.ModeOfStudy = objDTO.ModeOfStudy;
                    objFromDb.Duration = objDTO.Duration;
                    objFromDb.StartSemester = objDTO.StartSemester;
                    objFromDb.CreditTransfer = objDTO.CreditTransfer;
                    objFromDb.StudentNumber = objDTO.StudentNumber;
                    objFromDb.ParentEmail = objDTO.ParentEmail;

                    _db.Students.Update(objFromDb);
                    await _db.SaveChangesAsync();
                    return _mapper.Map<Student, StudentDTO>(objFromDb);
                }
                return objDTO;
            }


        }

        public async Task<StudentDTO> InsertStudent(StudentDTO objDTO)
        {
            var obj = _mapper.Map<StudentDTO, Student>(objDTO);

            // set default values
            obj.CreatedDate = DateTime.UtcNow.AddHours(8);

            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var addedObj = _db.Students.Add(obj);
                await _db.SaveChangesAsync();
                return _mapper.Map<Student, StudentDTO>(addedObj.Entity);
            }
        }

        public async Task<IEnumerable<StudentLookup>> GetLookup()
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.Students.Include(s => s.Enrollments).OrderBy(o => o.FormalName).ToListAsync();
                var lookups = _mapper.Map<IEnumerable<Student>, IEnumerable<StudentLookup>>(data).ToList();

                // Student.StudentNumber is often blank until manually generated on the Student page;
                // the enrollment record holds the number actually assigned and shown elsewhere (e.g. Enrollment List).
                for (int i = 0; i < data.Count; i++)
                {
                    var latestEnrollmentNumber = data[i].Enrollments?
                        .OrderByDescending(e => e.CreatedDate)
                        .Select(e => e.StudentNumber)
                        .FirstOrDefault(n => !string.IsNullOrWhiteSpace(n));
                    if (!string.IsNullOrWhiteSpace(latestEnrollmentNumber))
                    {
                        lookups[i].StudentNumber = latestEnrollmentNumber;
                    }
                }

                return lookups;
            }
        }
        
        public async Task<IEnumerable<StudentLookup>> GetLookupByIntake(int progId, int intakeId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.Students.Include(e => e.Enrollments).Where(x => x.Enrollments.Any(enrol => enrol.IntakeId == intakeId && enrol.ProgrammeId == progId && new[] { "Active", "Pending" }.Contains(enrol.Status))).OrderBy(o => o.FormalName).ToListAsync();
                return _mapper.Map<IEnumerable<Student>, IEnumerable<StudentLookup>>(data);
            }
        }
        
        public async Task<IEnumerable<StudentLookup>> GetLookupByProgramme(int progId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.Students.Include(e => e.Enrollments).Where(x => x.Enrollments.Any(enrol => enrol.ProgrammeId == progId && new[] { "Active", "Pending", "Graduated" }.Contains(enrol.Status))).OrderBy(o => o.FormalName).ToListAsync();
                return _mapper.Map<IEnumerable<Student>, IEnumerable<StudentLookup>>(data);
            }
        }

        public async Task<StudentDTO> GetByStudentPersonalEmail(string studentPersonalEmail)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.Students.FirstOrDefaultAsync(u => u.PersonalEmail == studentPersonalEmail);
                if (obj != null)
                {
                    return _mapper.Map<Student, StudentDTO>(obj);
                }
                return new StudentDTO();
            }
        }

        public async Task<StudentDTO> GetIdByName(string name)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.Students.FirstOrDefaultAsync(u => u.FormalName.ToLower() == name.ToLower());
                if (obj != null)
                {
                    return _mapper.Map<Student, StudentDTO>(obj);
                }
                return new StudentDTO();
            }
        }

        public async Task<IEnumerable<StudentDTO>> GetByProgrammeSem(int id, int semId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.Students.Include(u => u.Addresses).Where(x=>x.ProgrammeId == id && x.StartSemester == semId).ToListAsync();
                return _mapper.Map<IEnumerable<Student>, IEnumerable<StudentDTO>>(data);
            }
        }

        public async Task<StudentDTO> GetByStudentVitroxEmail(string VitroxEmail)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.Students.FirstOrDefaultAsync(u => u.VitroxEmail == VitroxEmail);
                if (obj != null)
                {
                    return _mapper.Map<Student, StudentDTO>(obj);
                }
                else
                {
                    obj = await _db.Students.FirstOrDefaultAsync(u => u.VitroxEmail.Contains(VitroxEmail));

                    return _mapper.Map<Student, StudentDTO>(obj);
                }
                return new StudentDTO();
            }
        }
        
        public async Task<StudentDTO> GetByStudentNRIC(string NRIC)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.Students.FirstOrDefaultAsync(u => u.NRIC == NRIC);
                if (obj != null)
                {
                    return _mapper.Map<Student, StudentDTO>(obj);
                }
                return new StudentDTO();
            }
        }

        public async Task<StudentDTO> GetByStudentBadgeId(string BadgeId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                //var obj = await _db.Students.Include(u=>u.Category).Include(u=>u.ProductPrices).FirstOrDefaultAsync(u => u.Id==id);
                var obj = await _db.Students.Include(u => u.Addresses).FirstOrDefaultAsync(u => u.BadgeId == BadgeId);
                if (obj != null)
                {
                    return _mapper.Map<Student, StudentDTO>(obj);
                }
                return new StudentDTO();
            }
        }

        public async Task<StudentDTO> GetByFormalNameAndNric(string formalName, string nric)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.Students.FirstOrDefaultAsync(s => s.FormalName == formalName && s.NRIC.Replace("-", "") == nric);
                if (obj != null)
                {
                    return _mapper.Map<Student, StudentDTO>(obj);
                }
                return new StudentDTO();
            }
        }


        public async Task<StudentDetailsDTO> GetStudentDetailsByEmail(string email)
        {
            using (var context = _context.CreateDbContext())
            {
                var studentDetails = await context.Students
                    .Where(s => s.VitroxEmail.Equals(email))
                    .Select(s => new StudentDetailsDTO
                    {
                        StudentId = s.Id,
                        Email = s.VitroxEmail,
                        FullName = s.FirstName + " " + s.LastName,
                        ProgrammeName = s.Enrollments.OrderByDescending(e => e.CreatedDate)
                                                     .Select(e => e.Programme.Name)
                                                     .FirstOrDefault(),
                        IntakeName = s.Enrollments.OrderByDescending(e => e.CreatedDate)
                                                  .Select(e => e.Intake.Name)
                                                  .FirstOrDefault(),
                        EnrollmentId = s.Enrollments.OrderByDescending(e => e.CreatedDate)
                                                    .Select(e => e.Id)
                                                    .FirstOrDefault(),
                        ProgrammeId = s.Enrollments.OrderByDescending(e => e.CreatedDate)
                                                   .Select(e => e.ProgrammeId)
                                                   .FirstOrDefault(),
                        IntakeId = s.Enrollments.OrderByDescending(e => e.CreatedDate)
                                                .Select(e => e.IntakeId)
                                                .FirstOrDefault()
                    })
                    .FirstOrDefaultAsync();

                return studentDetails;
            }
        }
             

        public async Task<StudentDetailsDTO> GetStudentDetailsByStudentId(int stdId)
        {

            using (var context = _context.CreateDbContext())
            {
                var studentDetails = await context.Students
                    .Where(s => s.Id.Equals(stdId))
                    .Select(s => new StudentDetailsDTO
                    {
                        StudentId = s.Id,
                        Email = s.VitroxEmail,
                        FullName = s.FirstName + " " + s.LastName,
                        FormalName = s.FormalName,
                        ProgrammeName = s.Enrollments.OrderByDescending(e => e.CreatedDate)
                                                     .Select(e => e.Programme.Name)
                                                     .FirstOrDefault(),
                        IntakeName = s.Enrollments.OrderByDescending(e => e.CreatedDate)
                                                  .Select(e => e.Intake.Name)
                                                  .FirstOrDefault(),
                        EnrollmentId = s.Enrollments.OrderByDescending(e => e.CreatedDate)
                                                    .Select(e => e.Id)
                                                    .FirstOrDefault(),
                        ProgrammeId = s.Enrollments.OrderByDescending(e => e.CreatedDate)
                                                   .Select(e => e.ProgrammeId)
                                                   .FirstOrDefault(),
                        IntakeId = s.Enrollments.OrderByDescending(e => e.CreatedDate)
                                                .Select(e => e.IntakeId)
                                                .FirstOrDefault()
                    })
                    .FirstOrDefaultAsync();

                return studentDetails;
            }
        }

        public async Task<IEnumerable<StudentLookup>> GetLookupByClassId(int classId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var studentIds = await _db.EnrollmentClasses
                    .Where(ec => ec.ClassId == classId)
                    .Join(_db.Enrollments,
                        ec => ec.EnrollmentId,
                        e => e.Id,
                        (ec, e) => new { ec.StudentId, e.Status })
                    .Where(x => x.Status == "Active" || x.Status == "Pending")
                    .Select(x => x.StudentId)
                    .Distinct()
                    .ToListAsync();

                var data = await _db.Students
                    .Where(s => studentIds.Contains(s.Id))
                    .OrderBy(o => o.FormalName)
                    .ToListAsync();

                return _mapper.Map<IEnumerable<Student>, IEnumerable<StudentLookup>>(data);
            }
        }
    }
}
