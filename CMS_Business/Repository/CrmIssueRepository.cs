using AutoMapper;
using Microsoft.EntityFrameworkCore;
using CMS_Business.Repository.IRepository;
using CMS_DataAccess;
using CMS_DataAccess.Data;
using CMS_Models;

namespace CMS_Business.Repository
{
    public class CrmIssueRepository : ICrmIssueRepository
    {
        private readonly IDbContextFactory<ApplicationDbContext> _context; // private readonly ApplicationDbContext _db;
        private readonly IMapper _mapper;

        public CrmIssueRepository(IDbContextFactory<ApplicationDbContext> context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<CrmIssueDTO> Create(CrmIssueDTO objDTO)
        {
            var obj = _mapper.Map<CrmIssueDTO, CrmIssue>(objDTO);
            // set default values here.
            obj.CreatedDate = DateTime.UtcNow.AddHours(8);
            obj.Priority = 2;
            obj.Type = "Task";
            obj.CreatedDate = DateTime.UtcNow.AddHours(8);
            obj.UpdatedDate = DateTime.UtcNow.AddHours(8);


            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var addedObj = _db.CrmIssues.Add(obj);
                await _db.SaveChangesAsync();
                return _mapper.Map<CrmIssue, CrmIssueDTO>(addedObj.Entity);
            }
        }

        public async Task<int> Delete(int id)
        {

            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.CrmIssues.FirstOrDefaultAsync(u => u.Id == id);
                if (obj != null)
                {
                    _db.CrmIssues.Remove(obj);
                    return await _db.SaveChangesAsync();
                }
                return 0;
            }
        }

        public async Task<CrmIssueDTO> Get(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.CrmIssues.Include(crm => crm.CrmLead).FirstOrDefaultAsync(u => u.Id == id);
                if (obj != null)
                {
                    return _mapper.Map<CrmIssue, CrmIssueDTO>(obj);
                }
                return new CrmIssueDTO();
            }


        }

        public async Task<IEnumerable<CrmIssueDTO>> GetAll()
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.CrmIssues.OrderByDescending(o => o.CreatedDate).ToListAsync();
                return _mapper.Map<IEnumerable<CrmIssue>, IEnumerable<CrmIssueDTO>>(data);
            }
        }

        public async Task<IEnumerable<CrmIssueDTO>> GetAllWithCrmLeadId(int crmLeadId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                //try
                //{
                //    var data1 = await _db.CrmIssues.ToListAsync();
                //}
                //catch (Exception ex)
                //{

                //    throw ex;
                //}
                var data = await _db.CrmIssues.Where(p => p.CrmLeadId == crmLeadId).ToListAsync();
                return _mapper.Map<IEnumerable<CrmIssue>, IEnumerable<CrmIssueDTO>>(data);
            }

        }

        /// <summary>
        /// Get a list of issues created by a user or assigned to a user
        /// Most recently updated first
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        public async Task<IEnumerable<CrmIssueDTO>> GetAllCreatedByUserId(Guid userId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.CrmIssues
                    .Where(i => (i.CreatedByUserId == userId || i.AssignedToUserId == userId))
                    .OrderByDescending(i => i.UpdatedDate)
                    .ToListAsync();
                return _mapper.Map<IEnumerable<CrmIssue>, IEnumerable<CrmIssueDTO>>(data);
            }
        }


        public async Task<CrmIssueDTO> Update(CrmIssueDTO objDTO)
        {

            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var objFromDb = await _db.CrmIssues.FirstOrDefaultAsync(u => u.Id == objDTO.Id);
                if (objFromDb != null)
                {
                    objFromDb.Priority = objDTO.Priority;
                    objFromDb.Type = objDTO.Type;
                    objFromDb.Title = objDTO.Title;
                    objFromDb.Description = objDTO.Description;
                    objFromDb.DateOfNextAction = objDTO.DateOfNextAction;
                    objFromDb.AssignedToUserId = objDTO.AssignedToUserId;
                    objFromDb.CrmLeadId = objDTO.CrmLeadId;
                    objFromDb.CreatedDate = objDTO.CreatedDate;
                    objFromDb.UpdatedDate = objDTO.UpdatedDate;

                    objFromDb.Status = objDTO.Status;
                    objFromDb.IsClosed = objDTO.IsClosed;
                    objFromDb.Remarks = objDTO.Remarks;

                    objFromDb.AssignedToUserId = objDTO.AssignedToUserId;
                    objFromDb.OwnedByUserId = objDTO.OwnedByUserId;
                    objFromDb.CreatedByUserId = objDTO.CreatedByUserId;

                    _db.Update(objFromDb);
                    await _db.SaveChangesAsync();
                    return _mapper.Map<CrmIssue, CrmIssueDTO>(objFromDb);
                }
                return objDTO;
            }

        }
    }
}
