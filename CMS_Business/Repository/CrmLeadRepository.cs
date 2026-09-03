using AutoMapper;
using CMS_Business.Repository.IRepository;
using CMS_DataAccess;
using CMS_DataAccess.Dapper.DataDataAccess;
using CMS_DataAccess.Data;
using CMS_Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Stripe;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_Business.Repository
{
    public class CrmLeadRepository : ICrmLeadRepository
    {
        private readonly IDbContextFactory<ApplicationDbContext> _context; // private readonly ApplicationDbContext _db;
        private readonly ISqlDataAccess _db;
        private readonly IMapper _mapper;

        public CrmLeadRepository(IDbContextFactory<ApplicationDbContext> context, ISqlDataAccess db, IMapper mapper)
        {
            _context = context;
            _db = db;
            _mapper = mapper;
        }

        public async Task<CrmLeadDTO> Create(CrmLeadDTO objDTO)
        {
            var obj = _mapper.Map<CrmLeadDTO, CrmLead>(objDTO);

            // set default values
            obj.Nationality = "Malaysian";
            obj.CreatedDate = DateTime.UtcNow.AddHours(8);

            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var addedObj = _db.CrmLeads.Add(obj);
                await _db.SaveChangesAsync();
                return _mapper.Map<CrmLead, CrmLeadDTO>(addedObj.Entity);
            }
        }

        public async Task<int> Delete(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.CrmLeads.FirstOrDefaultAsync(u => u.Id == id);
                if (obj != null)
                {
                    _db.CrmLeads.Remove(obj);
                    return await _db.SaveChangesAsync();
                }
                return 0;
            }
        }

        public async Task<CrmLeadDTO> Get(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {

                var obj = await _db.CrmLeads.FirstOrDefaultAsync(u => u.Id == id);
                if (obj != null)
                {
                    return _mapper.Map<CrmLead, CrmLeadDTO>(obj);
                }
                return new CrmLeadDTO();
            }
        }

        //public async Task<IEnumerable<CrmLeadDTO>> GetAll()
        //{
        //    using ApplicationDbContext _db = _context.CreateDbContext();
        //    {
        //        var data = await _db.CrmLeads.ToListAsync();
        //        return _mapper.Map<IEnumerable<CrmLead>, IEnumerable<CrmLeadDTO>>(data);
        //    }
        //}



        public async Task<IEnumerable<CrmLeadDTO>> GetAllWithEventId(int eventId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.CrmLeads.Where(p => p.CrmEventId == eventId).ToListAsync();

                return _mapper.Map<IEnumerable<CrmLead>, IEnumerable<CrmLeadDTO>>(data);
            }
        }

        public async Task<IEnumerable<CrmLeadLookup>> GetLookup()
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.CrmLeads
                    .OrderBy(o => o.FormalName)
                    .ToListAsync();
                return _mapper.Map<IEnumerable<CrmLead>, IEnumerable<CrmLeadLookup>>(data);
            }
        }

        public async Task<CrmLeadDTO> Update(CrmLeadDTO objDTO)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var objFromDb = await _db.CrmLeads.FirstOrDefaultAsync(u => u.Id == objDTO.Id);
                if (objFromDb != null)
                {

                    objFromDb.Market = objDTO.Market;
                    objFromDb.FormalName = objDTO.FormalName;
                    objFromDb.FirstName = objDTO.FirstName;
                    objFromDb.LastName = objDTO.LastName;
                    objFromDb.FullName = objDTO.FullName;
                    objFromDb.NickName = objDTO.NickName;
                    objFromDb.ChineseName = objDTO.ChineseName;
                    objFromDb.Religion = objDTO.Religion;
                    objFromDb.Gender = objDTO.Gender;
                    objFromDb.NRIC = objDTO.NRIC;
                    objFromDb.Nationality = objDTO.Nationality;
                    objFromDb.Passport = objDTO.Passport;
                    objFromDb.Mobile = objDTO.Mobile;
                    objFromDb.SocialMediaIDs = objDTO.SocialMediaIDs;
                    objFromDb.DOB = objDTO.DOB;
                    objFromDb.Email = objDTO.Email;
                    objFromDb.IsActive = objDTO.IsActive;
                    objFromDb.IsClosed = objDTO.IsClosed;
                    objFromDb.Status = objDTO.Status;
                    objFromDb.LastAttendedBy = objDTO.LastAttendedBy;
                    objFromDb.LastAttendedDate = objDTO.LastAttendedDate;
                    objFromDb.ParentsName = objDTO.ParentsName;
                    objFromDb.ParentsContact = objDTO.ParentsContact;
                    objFromDb.CrmSchoolId = objDTO.CrmSchoolId;
                    objFromDb.CrmEventId = objDTO.CrmEventId;
                    objFromDb.Remarks = objDTO.Remarks;
                    objFromDb.QuickAddress = objDTO.QuickAddress;
                    objFromDb.AssignedToUserId = objDTO.AssignedToUserId;
                    objFromDb.OwnedByUserId = objDTO.OwnedByUserId;
                    objFromDb.CreatedByUserId = objDTO.CreatedByUserId;
                    objFromDb.CreatedDate = objDTO.CreatedDate;
                    objFromDb.UpdatedDate = objDTO.UpdatedDate;
                    objFromDb.StudentId = objDTO.StudentId;
                    objFromDb.AcademicAchievements = objDTO.AcademicAchievements;
                    objFromDb.AreaOfInterest = objDTO.AreaOfInterest;
                    objFromDb.Category = objDTO.Category;

                    _db.Update(objFromDb);
                    await _db.SaveChangesAsync();
                    return _mapper.Map<CrmLead, CrmLeadDTO>(objFromDb);
                }
                return objDTO;
            }
        }

        public Task<IEnumerable<CrmLeadDTO>> GetAllWithIssueCount2() =>
            _db.LoadData<CrmLeadDTO, dynamic>("dbo.spCrmLeadWithIssueCount", new { });

        //        private string leadWithIssueCountSQL = @"SELECT 
        //    dbo.CrmLeads.Id,
        //    dbo.CrmLeads.NRIC,
        //    dbo.CrmLeads.FormalName,
        //    dbo.CrmLeads.NickName,
        //    dbo.CrmLeads.Nationality,
        //    dbo.CrmLeads.Mobile,
        //    dbo.CrmLeads.IsClosed,
        //    dbo.CrmLeads.Status,
        //    dbo.CrmLeads.ParentsName,
        //    dbo.CrmLeads.ParentsContact,
        //    dbo.CrmLeads.Email,
        //    dbo.CrmLeads.IsActive,
        //    dbo.CrmLeads.Remarks,
        //    dbo.CrmLeads.CreatedDate,
        //    dbo.CrmLeads.UpdatedDate,
        //    dbo.CrmLeads.Market,
        //    COUNT(dbo.CrmIssues.Id) AS CrmIssueCount,
        //    dbo.CrmLeads.CrmSchoolId,
        //    dbo.CrmLeads.CrmEventId,
        //    dbo.CrmLeads.DOB,
        //    dbo.CrmLeads.Passport,
        //    dbo.CrmLeads.Gender,
        //    dbo.CrmEvents.Name + ' on ' + FORMAT(dbo.CrmEvents.EventDate, 'dd/M/yyyy') AS CrmEventName,
        //    FORMAT(dbo.CrmLeads.DOB, 'd/M/yyyy') AS DOBString,
        //    FORMAT(dbo.CrmLeads.CreatedDate, 'd/M/yyyy') AS CreatedDateString,
        //    FORMAT(dbo.CrmLeads.UpdatedDate, 'd/M/yyyy') AS UpdatedDateString,
        //    dbo.CrmSchools.Name AS CrmSchoolName,

        //    -- Safe NRIC date conversion
        //    CASE 
        //        WHEN LEN(dbo.CrmLeads.NRIC) >= 12 
        //        THEN TRY_CONVERT(datetime, CONVERT(char(8), CAST(REPLACE(LEFT(CONCAT('20', dbo.CrmLeads.NRIC), 8), '-', '') AS int)))
        //        ELSE NULL 
        //    END AS ICYEAR,

        //    -- Age calculation with fallback
        //    ISNULL(
        //        DATEDIFF(yy, dbo.CrmLeads.DOB, GETDATE()) +
        //            CASE 
        //                WHEN DATEPART(MM, GETDATE()) < DATEPART(MM, dbo.CrmLeads.DOB) OR 
        //                     (DATEPART(MM, GETDATE()) = DATEPART(MM, dbo.CrmLeads.DOB) AND DATEPART(DD, GETDATE()) < DATEPART(DD, dbo.CrmLeads.DOB)) 
        //                THEN -1 
        //                ELSE 0 
        //            END,
        //        DATEDIFF(
        //            yy,
        //            CASE 
        //                WHEN LEN(dbo.CrmLeads.NRIC) >= 12 
        //                THEN TRY_CONVERT(datetime, CONVERT(char(8), CAST(REPLACE(LEFT(CONCAT('20', dbo.CrmLeads.NRIC), 8), '-', '') AS int))) 
        //                ELSE NULL 
        //            END,
        //            GETDATE()
        //        ) + 
        //        CASE 
        //            WHEN DATEPART(MM, GETDATE()) < DATEPART(MM, 
        //                CASE 
        //                    WHEN LEN(dbo.CrmLeads.NRIC) >= 12 
        //                    THEN TRY_CONVERT(datetime, CONVERT(char(8), CAST(REPLACE(LEFT(CONCAT('20', dbo.CrmLeads.NRIC), 8), '-', '') AS int))) 
        //                    ELSE NULL 
        //                END) 
        //            OR 
        //                (DATEPART(MM, GETDATE()) = DATEPART(MM, 
        //                    CASE 
        //                        WHEN LEN(dbo.CrmLeads.NRIC) >= 12 
        //                        THEN TRY_CONVERT(datetime, CONVERT(char(8), CAST(REPLACE(LEFT(CONCAT('20', dbo.CrmLeads.NRIC), 8), '-', '') AS int))) 
        //                        ELSE NULL 
        //                    END) 
        //                 AND 
        //                 DATEPART(DD, GETDATE()) < DATEPART(DD, 
        //                    CASE 
        //                        WHEN LEN(dbo.CrmLeads.NRIC) >= 12 
        //                        THEN TRY_CONVERT(datetime, CONVERT(char(8), CAST(REPLACE(LEFT(CONCAT('20', dbo.CrmLeads.NRIC), 8), '-', '') AS int))) 
        //                        ELSE NULL 
        //                    END)) 
        //            THEN -1 ELSE 0 
        //        END
        //    ) AS CrmAge,

        //    -- Flag if conversion failed
        //    CASE 
        //        WHEN LEN(dbo.CrmLeads.NRIC) >= 12 AND
        //             TRY_CONVERT(datetime, CONVERT(char(8), CAST(REPLACE(LEFT(CONCAT('20', dbo.CrmLeads.NRIC), 8), '-', '') AS int))) IS NULL
        //        THEN 1 ELSE 0 
        //    END AS HasInvalidNRICDate

        //FROM dbo.CrmLeads
        //LEFT OUTER JOIN dbo.CrmEvents ON dbo.CrmLeads.CrmEventId = dbo.CrmEvents.Id
        //LEFT OUTER JOIN dbo.CrmIssues ON dbo.CrmLeads.Id = dbo.CrmIssues.CrmLeadId
        //LEFT OUTER JOIN dbo.CrmSchools ON dbo.CrmLeads.CrmSchoolId = dbo.CrmSchools.Id

        //GROUP BY 
        //    dbo.CrmLeads.Id,
        //    dbo.CrmLeads.NRIC,
        //    dbo.CrmLeads.FormalName,
        //    dbo.CrmLeads.NickName,
        //    dbo.CrmLeads.Nationality,
        //    dbo.CrmLeads.Mobile,
        //    dbo.CrmLeads.IsClosed,
        //    dbo.CrmLeads.Status,
        //    dbo.CrmLeads.ParentsName,
        //    dbo.CrmLeads.ParentsContact,
        //    dbo.CrmLeads.Email,
        //    dbo.CrmLeads.IsActive,
        //    dbo.CrmLeads.Remarks,
        //    dbo.CrmLeads.CreatedDate,
        //    dbo.CrmLeads.UpdatedDate,
        //    dbo.CrmLeads.Market,
        //    dbo.CrmLeads.CrmSchoolId,
        //    dbo.CrmLeads.CrmEventId,
        //    dbo.CrmLeads.DOB,
        //    dbo.CrmLeads.Passport,
        //    dbo.CrmLeads.Gender,
        //    dbo.CrmEvents.Name,
        //    dbo.CrmEvents.EventDate,
        //    dbo.CrmSchools.Name

        //        ";

        // 12 Jan 2066 - Revised SQL with better NRIC date conversion and age calculation
        private string leadWithIssueCountSQL = @"SELECT dbo.CrmLeads.Id, dbo.CrmLeads.NRIC, dbo.CrmLeads.FormalName, dbo.CrmLeads.NickName, dbo.CrmLeads.Nationality, dbo.CrmLeads.Mobile,
    dbo.CrmLeads.IsClosed, dbo.CrmLeads.Status, dbo.CrmLeads.ParentsName, dbo.CrmLeads.ParentsContact,
    dbo.CrmLeads.Email, dbo.CrmLeads.IsActive, dbo.CrmLeads.Remarks, dbo.CrmLeads.CreatedDate, dbo.CrmLeads.UpdatedDate, dbo.CrmLeads.Market, COUNT(dbo.CrmIssues.Id) AS CrmIssueCount,
    dbo.CrmLeads.CrmSchoolId, dbo.CrmLeads.CrmEventId, dbo.CrmLeads.DOB, dbo.CrmLeads.Passport, dbo.CrmLeads.Gender, dbo.CrmEvents.Name + ' on ' + FORMAT(dbo.CrmEvents.EventDate, 'dd/M/yyyy') AS CrmEventName, FORMAT(dbo.CrmLeads.DOB, 'd/M/yyyy') AS DOBString, FORMAT(dbo.CrmLeads.CreatedDate, 'd/M/yyyy') AS CreatedDateString, FORMAT(dbo.CrmLeads.UpdatedDate, 'd/M/yyyy') AS UpdatedDateString,
    dbo.CrmSchools.Name AS CrmSchoolName, 
    -- Safe NRIC date conversion
    CASE WHEN LEN(dbo.CrmLeads.NRIC) >= 12 THEN TRY_CONVERT(datetime, CONVERT(char(8), CAST(REPLACE(LEFT(CONCAT('20', dbo.CrmLeads.NRIC), 8), '-', '') AS int))) ELSE NULL END AS ICYEAR,
    -- Simplified age calculation (year only)
    ISNULL( DATEDIFF(yy, dbo.CrmLeads.DOB, GETDATE()),
        DATEDIFF(yy, CASE WHEN LEN(dbo.CrmLeads.NRIC) >= 12 
                THEN TRY_CONVERT(datetime, CONVERT(char(8), CAST(REPLACE(LEFT(CONCAT('20', dbo.CrmLeads.NRIC), 8), '-', '') AS int))) 
                ELSE NULL END,
            GETDATE())) AS CrmAge, 
    -- Flag if conversion failed
    CASE WHEN LEN(dbo.CrmLeads.NRIC) >= 12 AND TRY_CONVERT(datetime, CONVERT(char(8), CAST(REPLACE(LEFT(CONCAT('20', dbo.CrmLeads.NRIC), 8), '-', '') AS int))) IS NULL
        THEN 1 ELSE 0 END AS HasInvalidNRICDate FROM dbo.CrmLeads LEFT OUTER JOIN dbo.CrmEvents ON dbo.CrmLeads.CrmEventId = dbo.CrmEvents.Id LEFT OUTER JOIN dbo.CrmIssues ON dbo.CrmLeads.Id = dbo.CrmIssues.CrmLeadId LEFT OUTER JOIN dbo.CrmSchools ON dbo.CrmLeads.CrmSchoolId = dbo.CrmSchools.Id GROUP BY dbo.CrmLeads.Id, dbo.CrmLeads.NRIC, dbo.CrmLeads.FormalName,
    dbo.CrmLeads.NickName, dbo.CrmLeads.Nationality, dbo.CrmLeads.Mobile, dbo.CrmLeads.IsClosed,
    dbo.CrmLeads.Status, dbo.CrmLeads.ParentsName, dbo.CrmLeads.ParentsContact, dbo.CrmLeads.Email,
    dbo.CrmLeads.IsActive, dbo.CrmLeads.Remarks, dbo.CrmLeads.CreatedDate, dbo.CrmLeads.UpdatedDate,
    dbo.CrmLeads.Market, dbo.CrmLeads.CrmSchoolId, dbo.CrmLeads.CrmEventId, dbo.CrmLeads.DOB,
    dbo.CrmLeads.Passport, dbo.CrmLeads.Gender, dbo.CrmEvents.Name, dbo.CrmEvents.EventDate,
    dbo.CrmSchools.Name ";

        //        private string leadWithIssueCountSQL = @"
        //            SELECT TOP 100 PERCENT dbo.CrmLeads.Id, dbo.CrmLeads.NRIC, dbo.CrmLeads.FormalName, dbo.CrmLeads.NickName, dbo.CrmLeads.Nationality, dbo.CrmLeads.Mobile, dbo.CrmLeads.IsClosed, dbo.CrmLeads.Status, 
        //		            dbo.CrmLeads.ParentsName, dbo.CrmLeads.ParentsContact, dbo.CrmLeads.NickName, 
        //                    dbo.CrmLeads.Email, dbo.CrmLeads.IsActive, dbo.CrmLeads.Remarks, dbo.CrmLeads.CreatedDate, dbo.CrmLeads.UpdatedDate, dbo.CrmLeads.Market, dbo.CrmLeads.FormalName, COUNT(dbo.CrmIssues.Id) AS CrmIssueCount, 
        //                    dbo.CrmLeads.CrmSchoolId, dbo.CrmLeads.CrmEventId, dbo.CrmLeads.DOB, dbo.CrmLeads.Nationality,  dbo.CrmLeads.Passport, dbo.CrmLeads.Gender,
        //                    dbo.CrmEvents.Name  + ' on ' + FORMAT(dbo.CrmEvents.EventDate, 'dd/M/yyyy') As CrmEventName,
        //		            FORMAT(dbo.CrmLeads.DOB, 'd/M/yyyy') As DOBString, 
        //		            FORMAT(dbo.CrmLeads.CreatedDate, 'd/M/yyyy') As CreatedDateString,
        //		            FORMAT(dbo.CrmLeads.UpdatedDate, 'd/M/yyyy') As UpdatedDateString,
        //		            dbo.CrmLeads.ParentsName, dbo.CrmLeads.ParentsContact,
        //		            dbo.CrmSchools.Name As CrmSchoolName,
        //                    ISNULL(DATEDIFF(yy, dbo.CrmLeads.DOB, GETDATE()) + (CASE WHEN DATEPART(YEAR, GETDATE()) - DATEPART(YEAR, dbo.CrmLeads.DOB) < 0 THEN -1 ELSE 0 END),
        //					DATEDIFF(yy, CASE WHEN(LEN(dbo.CrmLeads.NRIC))>=12 THEN convert(datetime,convert(char(8),cast(replace(Left(Concat(20,dbo.CrmLeads.NRIC),8), '-', '')as int))) ELSE NULL END, GETDATE()) + 
        //					(CASE WHEN DATEPART(YEAR, GETDATE()) - DATEPART(YEAR, CASE WHEN(LEN(dbo.CrmLeads.NRIC))>=12 THEN convert(datetime,convert(char(8),cast(replace(Left(Concat(20,dbo.CrmLeads.NRIC),8), '-', '')as int))) ELSE NULL END) < 0 THEN -1 ELSE 0 END)) AS CrmAge,
        //CASE WHEN(LEN(dbo.CrmLeads.NRIC))>=12 THEN convert(datetime,convert(char(8),cast(replace(Left(Concat(20,dbo.CrmLeads.NRIC),8), '-', '')as int))) ELSE NULL END as ICYEAR
        //            FROM  dbo.CrmLeads LEFT OUTER JOIN
        //                    dbo.CrmEvents ON dbo.CrmLeads.CrmEventId = dbo.CrmEvents.Id LEFT OUTER JOIN
        //                    dbo.CrmIssues ON dbo.CrmLeads.Id = dbo.CrmIssues.CrmLeadId LEFT OUTER JOIN
        //                    dbo.CrmSchools ON dbo.CrmLeads.CrmSchoolId =dbo.CrmSchools.Id
        //            GROUP BY dbo.CrmLeads.Id, dbo.CrmLeads.NRIC, dbo.CrmLeads.FormalName, dbo.CrmLeads.NickName, dbo.CrmLeads.Nationality, dbo.CrmLeads.Mobile, 
        //		            dbo.CrmLeads.IsClosed, dbo.CrmLeads.Status, dbo.CrmLeads.ParentsName, dbo.CrmLeads.ParentsContact, dbo.CrmLeads.NickName, 
        //                    dbo.CrmLeads.Email, dbo.CrmLeads.IsActive, dbo.CrmLeads.Remarks, dbo.CrmLeads.CreatedDate, dbo.CrmLeads.UpdatedDate, dbo.CrmLeads.Market, dbo.CrmLeads.FormalName, 
        //		            dbo.CrmLeads.CrmSchoolId, dbo.CrmLeads.CrmEventId, dbo.CrmLeads.DOB, dbo.CrmLeads.Nationality, dbo.CrmLeads.Passport, dbo.CrmLeads.Gender, dbo.CrmEvents.Name, 
        //		            dbo.CrmEvents.EventDate, dbo.CrmSchools.Name, dbo.CrmLeads.ParentsName, dbo.CrmLeads.ParentsContact, dbo.CrmLeads.Category
        //        ";

        //private string leadWithIssueCountSQL = @"
        //    SELECT TOP 100 PERCENT dbo.CrmLeads.Id, dbo.CrmLeads.NRIC, dbo.CrmLeads.FormalName, dbo.CrmLeads.NickName, dbo.CrmLeads.Nationality, dbo.CrmLeads.Mobile, dbo.CrmLeads.IsClosed, dbo.CrmLeads.Status, 
        //      dbo.CrmLeads.ParentsName, dbo.CrmLeads.ParentsContact, dbo.CrmLeads.NickName, 
        //            dbo.CrmLeads.Email, dbo.CrmLeads.IsActive, dbo.CrmLeads.Remarks, dbo.CrmLeads.CreatedDate, dbo.CrmLeads.UpdatedDate, dbo.CrmLeads.Market, dbo.CrmLeads.FormalName, COUNT(dbo.CrmIssues.Id) AS CrmIssueCount, 
        //            dbo.CrmLeads.CrmSchoolId, dbo.CrmLeads.CrmEventId, dbo.CrmLeads.DOB, dbo.CrmLeads.Nationality,  dbo.CrmLeads.Passport, dbo.CrmLeads.Gender,
        //            dbo.CrmEvents.Name  + ' on ' + FORMAT(dbo.CrmEvents.EventDate, 'dd/M/yyyy') As CrmEventName,
        //      FORMAT(dbo.CrmLeads.DOB, 'd/M/yyyy') As DOBString, 
        //      FORMAT(dbo.CrmLeads.CreatedDate, 'd/M/yyyy') As CreatedDateString,
        //      FORMAT(dbo.CrmLeads.UpdatedDate, 'd/M/yyyy') As UpdatedDateString,
        //      dbo.CrmLeads.ParentsName, dbo.CrmLeads.ParentsContact,
        //      dbo.CrmSchools.Name As CrmSchoolName,
        //            DATEDIFF(yy, dbo.CrmLeads.DOB, GETDATE()) + (CASE WHEN DATEPART(YEAR, GETDATE()) - DATEPART(YEAR, dbo.CrmLeads.DOB) < 0 THEN -1 ELSE 0 END) AS CrmAge
        //    FROM  dbo.CrmLeads LEFT OUTER JOIN
        //            dbo.CrmEvents ON dbo.CrmLeads.CrmEventId = dbo.CrmEvents.Id LEFT OUTER JOIN
        //            dbo.CrmIssues ON dbo.CrmLeads.Id = dbo.CrmIssues.CrmLeadId LEFT OUTER JOIN
        //            dbo.CrmSchools ON dbo.CrmLeads.CrmSchoolId =dbo.CrmSchools.Id
        //    GROUP BY dbo.CrmLeads.Id, dbo.CrmLeads.NRIC, dbo.CrmLeads.FormalName, dbo.CrmLeads.NickName, dbo.CrmLeads.Nationality, dbo.CrmLeads.Mobile, 
        //      dbo.CrmLeads.IsClosed, dbo.CrmLeads.Status, dbo.CrmLeads.ParentsName, dbo.CrmLeads.ParentsContact, dbo.CrmLeads.NickName, 
        //            dbo.CrmLeads.Email, dbo.CrmLeads.IsActive, dbo.CrmLeads.Remarks, dbo.CrmLeads.CreatedDate, dbo.CrmLeads.UpdatedDate, dbo.CrmLeads.Market, dbo.CrmLeads.FormalName, 
        //      dbo.CrmLeads.CrmSchoolId, dbo.CrmLeads.CrmEventId, dbo.CrmLeads.DOB, dbo.CrmLeads.Nationality, dbo.CrmLeads.Passport, dbo.CrmLeads.Gender, dbo.CrmEvents.Name, 
        //      dbo.CrmEvents.EventDate, dbo.CrmSchools.Name, dbo.CrmLeads.ParentsName, dbo.CrmLeads.ParentsContact
        //";


        public Task<IEnumerable<CrmLeadDTO>> GetAllWithIssueCount3() =>
            _db.LoadDataSQL<CrmLeadDTO>(
                leadWithIssueCountSQL
        );
        
        public Task<IEnumerable<CrmLeadDTO>> GetAllWithIssueCountByStatus(string status) =>
            _db.LoadDataSQL<CrmLeadDTO>(
                leadWithIssueCountSQL + "HAVING (dbo.CrmLeads.Status = '" + status + "' AND dbo.CrmLeads.IsClosed = " +0+ ")"
        );

        public Task<IEnumerable<CrmLeadDTO>> GetAllWithIssueCountByAge(string age) =>
            _db.LoadDataSQL<CrmLeadDTO>(
                leadWithIssueCountSQL + "HAVING ISNULL(DATEDIFF(yy, dbo.CrmLeads.DOB, GETDATE()) + (CASE WHEN DATEPART(YEAR, GETDATE()) - DATEPART(YEAR, dbo.CrmLeads.DOB) < 0 THEN -1 ELSE 0 END),                    DATEDIFF(yy, CASE WHEN(LEN(dbo.CrmLeads.NRIC)) >= 12 THEN convert(datetime, convert(char(8), cast(replace(Left(Concat(20, dbo.CrmLeads.NRIC), 8), '-', '') as int))) ELSE NULL END, GETDATE()) +        (CASE WHEN DATEPART(YEAR, GETDATE()) - DATEPART(YEAR, CASE WHEN(LEN(dbo.CrmLeads.NRIC)) >= 12 THEN convert(datetime, convert(char(8), cast(replace(Left(Concat(20, dbo.CrmLeads.NRIC), 8), '-', '') as int))) ELSE NULL END) < 0 THEN - 1 ELSE 0 END)) = '" + age + "' AND dbo.CrmLeads.IsClosed = 0 AND dbo.CrmLeads.DOB IS NOT NULL "
        );

        public Task<IEnumerable<CrmLeadDTO>> GetAllWithIssueCountBySchool(int schoolId) =>
            _db.LoadDataSQL<CrmLeadDTO>(
                leadWithIssueCountSQL + "HAVING (dbo.CrmLeads.CrmSchoolId = " + schoolId.ToString() + ")"
        );
        
        public Task<IEnumerable<CrmLeadDTO>> GetAllWithIssueCountBySchoolStatus(int schoolId, string status) =>
            _db.LoadDataSQL<CrmLeadDTO>(
                leadWithIssueCountSQL + "HAVING (dbo.CrmLeads.CrmSchoolId = " + schoolId.ToString() + " AND dbo.CrmLeads.Status = '"+status+ "' AND dbo.CrmLeads.IsClosed = " +0+ ")"
        );
        
        public Task<IEnumerable<CrmLeadDTO>> GetAllWithIssueCountBySchoolAge(int schoolId, string age) =>
            _db.LoadDataSQL<CrmLeadDTO>(
                leadWithIssueCountSQL + "HAVING ISNULL(DATEDIFF(yy, dbo.CrmLeads.DOB, GETDATE()) + (CASE WHEN DATEPART(YEAR, GETDATE()) - DATEPART(YEAR, dbo.CrmLeads.DOB) < 0 THEN -1 ELSE 0 END), DATEDIFF(yy, CASE WHEN LEN(dbo.CrmLeads.NRIC) >= 12 THEN CONVERT(datetime, CONVERT(char(8), CAST(REPLACE(LEFT(CONCAT(20, dbo.CrmLeads.NRIC), 8), '-', '') AS INT))) ELSE NULL END, GETDATE()\r\n        ) + (CASE WHEN DATEPART(YEAR, GETDATE()) - DATEPART(YEAR, CASE WHEN LEN(dbo.CrmLeads.NRIC) >= 12 THEN CONVERT(datetime, CONVERT(char(8), CAST(REPLACE(LEFT(CONCAT(20, dbo.CrmLeads.NRIC), 8), '-', '') AS INT))) ELSE NULL END) < 0 THEN -1 ELSE 0 END)) = '" + age + "' and dbo.CrmLeads.CrmSchoolId = " + schoolId + " AND dbo.CrmLeads.IsClosed = 0"
        );
        
       

        public async Task<IEnumerable<CrmLeadDTO>> GetAll() =>
            await _db.LoadDataSQL<CrmLeadDTO>(
                leadWithIssueCountSQL
        );
        
        public async Task<IEnumerable<CrmLeadDTO>> GetAllActive() =>
        await _db.LoadDataSQL<CrmLeadDTO>(
                leadWithIssueCountSQL + "HAVING (dbo.CrmLeads.Status != 'Closed' AND dbo.CrmLeads.Status != 'Obsolete' AND dbo.CrmLeads.Category != 'Teacher' AND dbo.CrmLeads.Category != 'Walkin Adult' AND dbo.CrmLeads.Category != 'Working Adult' AND dbo.CrmLeads.Category != 'Parent' AND dbo.CrmLeads.Category != 'Parents' )"
        );

        public async Task<IEnumerable<CrmLeadDTO>> GetTop(int top) => 
            await _db.LoadDataSQL<CrmLeadDTO>(leadWithIssueCountSQL.Replace("TOP 100 PERCENT", "TOP " + top.ToString() + " ")
        );

        public Task<IEnumerable<CrmLeadDTO>> GetAllWithIssueCountByEventAndSchool(int eventId, int schoolId) =>
            _db.LoadDataSQL<CrmLeadDTO>(
                leadWithIssueCountSQL + "HAVING (dbo.CrmLeads.CrmEventId = " + eventId.ToString() + 
                        ") AND (dbo.CrmLeads.CrmSchoolId = " + schoolId.ToString() +  ")"
        );

        public Task<IEnumerable<CrmLeadDTO>> GetAllWithIssueCountByEventAndSchoolStatus(int eventId, int schoolId, string status) =>
            _db.LoadDataSQL<CrmLeadDTO>(
                leadWithIssueCountSQL + "HAVING (dbo.CrmLeads.CrmEventId = " + eventId.ToString() +
                        ") AND (dbo.CrmLeads.CrmSchoolId = " + schoolId.ToString() + " AND dbo.CrmLeads.Status = '" + status + "' AND dbo.CrmLeads.IsClosed = " +0+ ")"
        );
        
        public Task<IEnumerable<CrmLeadDTO>> GetAllWithIssueCountByEventAndSchoolAge(int eventId, int schoolId, string age) =>
            _db.LoadDataSQL<CrmLeadDTO>(
                leadWithIssueCountSQL + "HAVING ISNULL(DATEDIFF(yy, dbo.CrmLeads.DOB, GETDATE()) + (CASE WHEN DATEPART(YEAR, GETDATE()) - DATEPART(YEAR, dbo.CrmLeads.DOB) < 0 THEN -1 ELSE 0 END), DATEDIFF(yy, CASE WHEN LEN(dbo.CrmLeads.NRIC) >= 12 THEN CONVERT(datetime, CONVERT(char(8), CAST(REPLACE(LEFT(CONCAT(20, dbo.CrmLeads.NRIC), 8), '-', '') AS INT))) ELSE NULL END, GETDATE()\r\n        ) + (CASE WHEN DATEPART(YEAR, GETDATE()) - DATEPART(YEAR, CASE WHEN LEN(dbo.CrmLeads.NRIC) >= 12 THEN CONVERT(datetime, CONVERT(char(8), CAST(REPLACE(LEFT(CONCAT(20, dbo.CrmLeads.NRIC), 8), '-', '') AS INT))) ELSE NULL END) < 0 THEN -1 ELSE 0 END)) = '" + age + "' and dbo.CrmLeads.CrmSchoolId = " + schoolId + " AND  dbo.CrmLeads.CrmEventId = "+ eventId.ToString() +" AND dbo.CrmLeads.IsClosed = 0"
        );

        public Task<IEnumerable<CrmLeadDTO>> GetAllWithIssueCountByEvent(int eventId) =>
            _db.LoadDataSQL<CrmLeadDTO>(
                 leadWithIssueCountSQL + "HAVING (dbo.CrmLeads.CrmEventId = " + eventId.ToString() + ")"
        );
        
        public Task<IEnumerable<CrmLeadDTO>> GetAllWithIssueCountByEventStatus(int eventId,string status) =>
            _db.LoadDataSQL<CrmLeadDTO>(
                 leadWithIssueCountSQL + "HAVING (dbo.CrmLeads.CrmEventId = " + eventId.ToString() + "AND dbo.CrmLeads.Status = '"+status+ "' AND dbo.CrmLeads.IsClosed = " +0+ ")"
        );
        
        public Task<IEnumerable<CrmLeadDTO>> GetAllWithIssueCountByEventAge(int eventId,string age) =>
            _db.LoadDataSQL<CrmLeadDTO>(
                 leadWithIssueCountSQL + "HAVING ISNULL(DATEDIFF(yy, dbo.CrmLeads.DOB, GETDATE()) + (CASE WHEN DATEPART(YEAR, GETDATE()) - DATEPART(YEAR, dbo.CrmLeads.DOB) < 0 THEN -1 ELSE 0 END), DATEDIFF(yy, CASE WHEN LEN(dbo.CrmLeads.NRIC) >= 12 THEN CONVERT(datetime, CONVERT(char(8), CAST(REPLACE(LEFT(CONCAT(20, dbo.CrmLeads.NRIC), 8), '-', '') AS INT))) ELSE NULL END, GETDATE()\r\n        ) + (CASE WHEN DATEPART(YEAR, GETDATE()) - DATEPART(YEAR, CASE WHEN LEN(dbo.CrmLeads.NRIC) >= 12 THEN CONVERT(datetime, CONVERT(char(8), CAST(REPLACE(LEFT(CONCAT(20, dbo.CrmLeads.NRIC), 8), '-', '') AS INT))) ELSE NULL END) < 0 THEN -1 ELSE 0 END)) = '" + age + "' AND  dbo.CrmLeads.CrmEventId = " + eventId.ToString() + " AND dbo.CrmLeads.IsClosed = 0"
        );
        
        public Task<IEnumerable<CrmLeadDTO>> GetAllWithIssueCountByAge(int age) =>
            _db.LoadDataSQL<CrmLeadDTO>(
                 leadWithIssueCountSQL + "HAVING (dbo.CrmLeads.CrmAge = " + age + ")"
        );

        public async Task<IEnumerable<CrmLeadDTO>> GetAllWithIssueCount()
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {

                var outerJoinedData = await(
                    from l in _db.CrmLeads
                    join i in _db.CrmIssues on l.Id equals i.CrmLeadId into temp
                    from i in temp.DefaultIfEmpty()
                    select new { l, i }
                ).ToListAsync();

                IEnumerable<CrmLeadDTO> groupedData =
                    outerJoinedData
                    .GroupBy(d => d.l.Id)
                    .Select(dto => new CrmLeadDTO
                    {
                        Id = dto.Select(x => x.l.Id).FirstOrDefault(),
                        Market = dto.Select(x => x.l.Market).FirstOrDefault(),
                        FormalName = dto.Select(x => x.l.FormalName).FirstOrDefault(),
                        FirstName = dto.Select(x => x.l.FirstName).FirstOrDefault(),
                        LastName = dto.Select(x => x.l.LastName).FirstOrDefault(),
                        FullName = dto.Select(x => x.l.FullName).FirstOrDefault(),
                        ChineseName = dto.Select(x => x.l.ChineseName).FirstOrDefault(),
                        Religion = dto.Select(x => x.l.Religion).FirstOrDefault(),
                        NickName = dto.Select(x => x.l.NickName).FirstOrDefault(),
                        Gender = dto.Select(x => x.l.Gender).FirstOrDefault(),
                        NRIC = dto.Select(x => x.l.NRIC).FirstOrDefault(),
                        Nationality = dto.Select(x => x.l.Nationality).FirstOrDefault(),
                        Passport = dto.Select(x => x.l.Passport).FirstOrDefault(),
                        Mobile = dto.Select(x => x.l.Mobile).FirstOrDefault(),
                        SocialMediaIDs = dto.Select(x => x.l.SocialMediaIDs).FirstOrDefault(),
                        DOB = dto.Select(x => x.l.DOB).FirstOrDefault(),
                        Email = dto.Select(x => x.l.Email).FirstOrDefault(),
                        IsActive = dto.Select(x => x.l.IsActive).FirstOrDefault(),
                        IsClosed = dto.Select(x => x.l.IsClosed).FirstOrDefault(),
                        Status = dto.Select(x => x.l.Status).FirstOrDefault(),
                        LastAttendedBy = dto.Select(x => x.l.LastAttendedBy).FirstOrDefault(),
                        LastAttendedDate = dto.Select(x => x.l.LastAttendedDate).FirstOrDefault(),
                        ParentsName = dto.Select(x => x.l.ParentsName).FirstOrDefault(),
                        ParentsContact = dto.Select(x => x.l.ParentsContact).FirstOrDefault(),
                        CrmSchoolId = dto.Select(x => x.l.CrmSchoolId).FirstOrDefault(),
                        CrmEventId = dto.Select(x => x.l.CrmEventId).FirstOrDefault(),
                        AcademicAchievements = dto.Select(x => x.l.AcademicAchievements).FirstOrDefault(),
                        Remarks = dto.Select(x => x.l.Remarks).FirstOrDefault(),
                        QuickAddress = dto.Select(x => x.l.QuickAddress).FirstOrDefault(),

                        AssignedToUserId = dto.Select(x => x.l.AssignedToUserId).FirstOrDefault(),
                        OwnedByUserId = dto.Select(x => x.l.OwnedByUserId).FirstOrDefault(),
                        CreatedByUserId = dto.Select(x => x.l.CreatedByUserId).FirstOrDefault(),
                        
                        CreatedDate = dto.Select(x => x.l.CreatedDate).FirstOrDefault(),
                        UpdatedDate = dto.Select(x => x.l.UpdatedDate).FirstOrDefault(),
                        StudentId = dto.Select(x => x.l.StudentId).FirstOrDefault(),

                        CrmIssueCount = dto.Count(x => x.i != null),
                    }
                    ).ToList();

                return groupedData;
            }

        }

        public async Task<IEnumerable<CrmLeadDTO>> GetAllWithIssueCountWithEventId(int eventId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var outerJoinedData = await (
                    from l in _db.CrmLeads
                    join i in _db.CrmIssues on l.Id equals i.CrmLeadId into temp
                    from i in temp.DefaultIfEmpty()
                    where l.CrmEventId == eventId
                    select new { l, i }
                ).ToListAsync();

                IEnumerable<CrmLeadDTO> groupedData =
                    outerJoinedData
                    .GroupBy(d => d.l.Id)
                    .Select(dto => new CrmLeadDTO
                    {
                        Id = dto.Select(x => x.l.Id).FirstOrDefault(),
                        Market = dto.Select(x => x.l.Market).FirstOrDefault(),
                        FirstName = dto.Select(x => x.l.FirstName).FirstOrDefault(),
                        LastName = dto.Select(x => x.l.LastName).FirstOrDefault(),
                        FullName = dto.Select(x => x.l.FullName).FirstOrDefault(),
                        ChineseName = dto.Select(x => x.l.ChineseName).FirstOrDefault(),
                        Religion = dto.Select(x => x.l.Religion).FirstOrDefault(),
                        NickName = dto.Select(x => x.l.NickName).FirstOrDefault(),
                        Gender = dto.Select(x => x.l.Gender).FirstOrDefault(),
                        NRIC = dto.Select(x => x.l.NRIC).FirstOrDefault(),
                        Nationality = dto.Select(x => x.l.Nationality).FirstOrDefault(),
                        Passport = dto.Select(x => x.l.Passport).FirstOrDefault(),
                        Mobile = dto.Select(x => x.l.Mobile).FirstOrDefault(),
                        SocialMediaIDs = dto.Select(x => x.l.SocialMediaIDs).FirstOrDefault(),
                        DOB = dto.Select(x => x.l.DOB).FirstOrDefault(),
                        Email = dto.Select(x => x.l.Email).FirstOrDefault(),
                        IsActive = dto.Select(x => x.l.IsActive).FirstOrDefault(),
                        IsClosed = dto.Select(x => x.l.IsClosed).FirstOrDefault(),
                        Status = dto.Select(x => x.l.Status).FirstOrDefault(),
                        LastAttendedBy = dto.Select(x => x.l.LastAttendedBy).FirstOrDefault(),
                        LastAttendedDate = dto.Select(x => x.l.LastAttendedDate).FirstOrDefault(),
                        ParentsName = dto.Select(x => x.l.ParentsName).FirstOrDefault(),
                        ParentsContact = dto.Select(x => x.l.ParentsContact).FirstOrDefault(),
                        CrmSchoolId = dto.Select(x => x.l.CrmSchoolId).FirstOrDefault(),
                        CrmEventId = dto.Select(x => x.l.CrmEventId).FirstOrDefault(),
                        AcademicAchievements = dto.Select(x => x.l.AcademicAchievements).FirstOrDefault(),
                        Remarks = dto.Select(x => x.l.Remarks).FirstOrDefault(),
                        QuickAddress = dto.Select(x => x.l.QuickAddress).FirstOrDefault(),

                        AssignedToUserId = dto.Select(x => x.l.AssignedToUserId).FirstOrDefault(),
                        OwnedByUserId = dto.Select(x => x.l.OwnedByUserId).FirstOrDefault(),
                        CreatedByUserId = dto.Select(x => x.l.CreatedByUserId).FirstOrDefault(),

                        CreatedDate = dto.Select(x => x.l.CreatedDate).FirstOrDefault(),
                        UpdatedDate = dto.Select(x => x.l.UpdatedDate).FirstOrDefault(),
                        StudentId = dto.Select(x => x.l.StudentId).FirstOrDefault(),

                        CrmIssueCount = dto.Count(x => x.i != null),
                    }
                ).ToList();

                return groupedData;
            }

        }

        public List<CrmLeadDTO> CrmCount()
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<CrmLeadDTO>> GetByNRIC(string NRIC)
        {
            using (ApplicationDbContext _db = _context.CreateDbContext())
            {
                // Remove hyphens from the input NRIC
                string cleanInputNRIC = NRIC.Replace("-", "");

                var data = await _db.CrmLeads
                    .Include(lead => lead.CrmEvent)
                    .Where(u => u.NRIC.Replace("-", "").Equals(cleanInputNRIC))
                    .ToListAsync();

                return _mapper.Map<IEnumerable<CrmLead>, IEnumerable<CrmLeadDTO>>(data);
            }
        }
    }
}
