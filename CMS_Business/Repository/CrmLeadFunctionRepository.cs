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
using Stripe;

namespace CMS_Business.Repository
{
    public class CrmLeadFunctionRepository : ICrmLeadFunctionRepository
    {
        private readonly IDbContextFactory<ApplicationDbContext> _context;
        private readonly IMapper _mapper;

        public CrmLeadFunctionRepository(IDbContextFactory<ApplicationDbContext> context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }
            public async Task<IEnumerable<object>> GetESGStemLead()  //for internal MIS to get student data
            {
                using ApplicationDbContext _db = _context.CreateDbContext();
                {

                var result = from lead in _db.CrmLeads
                             join crmEvent in _db.CrmEvents on lead.CrmEventId equals crmEvent.Id
                             join eventCategory in _db.CrmEventCategories on crmEvent.CrmEventCategoryId equals eventCategory.Id
                             join school in _db.CrmSchools on lead.CrmSchoolId equals school.Id
                             where eventCategory.Name == "Tech4Good" || eventCategory.Name == "PSC Events"
                             select new
                             {
                                 LeadName = lead.FormalName,
                                 Age = (lead.DOB.HasValue ?
                                         (DateTime.Now.Year - lead.DOB.Value.Year) -
                                         ((lead.DOB.Value.Month > DateTime.Now.Month ||
                                           (lead.DOB.Value.Month == DateTime.Now.Month && lead.DOB.Value.Day > DateTime.Now.Day)) ? 1 : 0)
                                         : (int?)null),
                                 Gender = lead.Gender,
                                 EventCategoryName = eventCategory.Name,
                                 EventName = crmEvent.Name,
                                 SchoolName = school.Name,
                                 EventYear = crmEvent.EventDate.HasValue ? crmEvent.EventDate.Value.Year : (int?)null
                             };

                return await result.ToListAsync();
                }
            }

        public async Task<IEnumerable<object>> GetLeadGeneration()   //for internal MIS to get student data
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var result = from lead in _db.CrmLeads
                             join crmEvent in _db.CrmEvents on lead.CrmEventId equals crmEvent.Id
                             join eventCategory in _db.CrmEventCategories on crmEvent.CrmEventCategoryId equals eventCategory.Id
                             select new
                             {
                                 LeadName = lead.FormalName,
                                 EventCategory = eventCategory.Name,
                                 EventName = crmEvent.Name,
                                 Status = lead.Status,
                                 InterestedProgrammes = lead.AreaOfInterest
                             };

                return await result.ToListAsync();
            }
        }

        public async Task<IEnumerable<object>> GetSchoolTiers()  
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var result = from lead in _db.CrmLeads
                             join crmEvent in _db.CrmEvents on lead.CrmEventId equals crmEvent.Id
                             join eventCategory in _db.CrmEventCategories on crmEvent.CrmEventCategoryId equals eventCategory.Id
                             join school in _db.CrmSchools on lead.CrmSchoolId equals school.Id
                             join student in _db.Students on lead.Id equals student.CrmLeadId
                             join programme in _db.Programmes on student.ProgrammeId equals programme.Id
                             select new
                             {
                                 EventCategoryName = eventCategory.Name,
                                 EventName = crmEvent.Name,
                                 SchoolName = school.Name,
                                 EventYear = crmEvent.EventDate.HasValue ? crmEvent.EventDate.Value.Year : 0,  
                                 ProgrammeName = programme.Name
                             };

                return await result.ToListAsync();
            }
        }

        public async Task<IEnumerable<object>> GetStudentDemographics()
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var result = from lead in _db.CrmLeads
                             join student in _db.Students on lead.FormalName equals student.FormalName
                             join school in _db.CrmSchools on lead.CrmSchoolId equals school.Id
                             join address in _db.StudentAddresses on student.Id equals address.StudentId
                             select new
                             {
                                 FormalName = lead.FormalName,
                                 SchoolName = school.Name,
                                 YearOfBirth = student.DOB.HasValue ? student.DOB.Value.Year : (int?)null,  // Handle nullable DateTime
                                 Gender = student.Gender,
                                 City = address.City,
                                 State = address.State
                             };

                return await result.ToListAsync();
            }
        }


        public async Task<IEnumerable<object>> GetEnquiryFormDetails()
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var result = from lead in _db.CrmLeads
                             select new
                             {
                                 Source = lead.Market,
                                 InterestedProgram = lead.AreaOfInterest
                             };
                return await result.ToListAsync();

            }
        }


    }


    }