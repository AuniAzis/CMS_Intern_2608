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

namespace CMS_Business.Repository
{
    public class CrmIssueCommentRepository : ICrmIssueCommentRepository
    {
        private readonly ApplicationDbContext _db;
        private readonly IMapper _mapper;

        public CrmIssueCommentRepository(ApplicationDbContext db, IMapper mapper)
        {
            _db = db;
            _mapper = mapper;
        }

        public async Task<CrmIssueCommentDTO> Create(CrmIssueCommentDTO objDTO)
        {
            var obj = _mapper.Map<CrmIssueCommentDTO, CrmIssueComment>(objDTO);
            // set default values here.
            obj.CreatedDate = DateTime.UtcNow.AddHours(8);

            var addedObj =  _db.CrmIssueComments.Add(obj);
            await _db.SaveChangesAsync();

           return _mapper.Map<CrmIssueComment, CrmIssueCommentDTO>(addedObj.Entity);
        }

        public async Task<int> Delete(int id)
        {
            var obj = await _db.CrmIssueComments.FirstOrDefaultAsync(u => u.Id==id);
            if (obj!=null)
            {
                _db.CrmIssueComments.Remove(obj);
                return await _db.SaveChangesAsync();
            }
            return 0;
        }

        public async Task<CrmIssueCommentDTO> Get(int id)
        {
            var obj = await _db.CrmIssueComments.FirstOrDefaultAsync(u => u.Id==id);
            if (obj!=null)
            {
               return _mapper.Map<CrmIssueComment, CrmIssueCommentDTO>(obj);
            }
            return new CrmIssueCommentDTO();
        }

        public async Task<IEnumerable<CrmIssueCommentDTO>> GetAll()
        {
            var data = await _db.CrmIssueComments.ToListAsync();
            return _mapper.Map<IEnumerable<CrmIssueComment>, IEnumerable<CrmIssueCommentDTO>>(data);
        }

        public async Task<CrmIssueCommentDTO> Update(CrmIssueCommentDTO objDTO)
        {
            var objFromDb = await _db.CrmIssueComments.FirstOrDefaultAsync(u => u.Id==objDTO.Id);
            if (objFromDb!=null)
            {
                objFromDb.ByUserId = objDTO.ByUserId;
                objFromDb.CrmIssueId = objDTO.CrmIssueId;
                objFromDb.Comment = objDTO.Comment;
                objFromDb.CreatedDate = objDTO.CreatedDate;



                _db.Update(objFromDb);
                await _db.SaveChangesAsync();
                return _mapper.Map<CrmIssueComment, CrmIssueCommentDTO>(objFromDb);
            }
            return objDTO;

        }
    }
}
