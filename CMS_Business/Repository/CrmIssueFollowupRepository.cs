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
using Microsoft.Extensions.Logging;

namespace CMS_Business.Repository
{
    public class CrmIssueFollowupRepository : ICrmIssueFollowupRepository
    {
        private readonly IDbContextFactory<ApplicationDbContext> _context; // private readonly ApplicationDbContext _db;
        private readonly IMapper _mapper;

        public CrmIssueFollowupRepository(IDbContextFactory<ApplicationDbContext> context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<CrmIssueFollowupDTO> Create(CrmIssueFollowupDTO objDTO)
        {
            var obj = _mapper.Map<CrmIssueFollowupDTO, CrmIssueFollowup>(objDTO);
            // set default values here.
            obj.CreatedDate = DateTime.UtcNow.AddHours(8);

            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var addedObj =  _db.CrmIssueFollowups.Add(obj);
                await _db.SaveChangesAsync();
               return _mapper.Map<CrmIssueFollowup, CrmIssueFollowupDTO>(addedObj.Entity);
            }
        }

        public async Task<int> Delete(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.CrmIssueFollowups.FirstOrDefaultAsync(u => u.Id==id);
                if (obj!=null)
                {
                    _db.CrmIssueFollowups.Remove(obj);
                    return await _db.SaveChangesAsync();
                }
                return 0;
            }

        }

        public async Task<CrmIssueFollowupDTO> Get(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.CrmIssueFollowups.FirstOrDefaultAsync(u => u.Id==id);
                if (obj!=null)
                {
                   return _mapper.Map<CrmIssueFollowup, CrmIssueFollowupDTO>(obj);
                }
                return new CrmIssueFollowupDTO();
            }

        }

        public async Task<IEnumerable<CrmIssueFollowupDTO>> GetAll()
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.CrmIssueFollowups.ToListAsync();
                return _mapper.Map<IEnumerable<CrmIssueFollowup>, IEnumerable<CrmIssueFollowupDTO>>(data);

            }
        }

        public async Task<IEnumerable<CrmIssueFollowupDTO>> GetAllWithCrmIssueId(int issueId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.CrmIssueFollowups.Where(p => p.CrmIssueId == issueId).ToListAsync();

                return _mapper.Map<IEnumerable<CrmIssueFollowup>, IEnumerable<CrmIssueFollowupDTO>>(data);
            }

        }

        public async Task<CrmIssueFollowupDTO> Update(CrmIssueFollowupDTO objDTO)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var objFromDb = await _db.CrmIssueFollowups.FirstOrDefaultAsync(u => u.Id==objDTO.Id);
                if (objFromDb!=null)
                {
                    objFromDb.ByUserId = objDTO.ByUserId;
                    objFromDb.CrmIssueId = objDTO.CrmIssueId;
                    objFromDb.Description = objDTO.Description;

                    objFromDb.CreatedByUserId = objDTO.CreatedByUserId;
                    objFromDb.UpdatedDate = objDTO.UpdatedDate;
                    objFromDb.CreatedDate = objDTO.CreatedDate;

                    _db.Update(objFromDb);
                    await _db.SaveChangesAsync();
                    return _mapper.Map<CrmIssueFollowup, CrmIssueFollowupDTO>(objFromDb);
                }
                return objDTO;
            }


        }
    }
}
