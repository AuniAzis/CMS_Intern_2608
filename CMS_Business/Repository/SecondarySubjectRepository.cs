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
    public class SecondarySubjectRepository : ISecondarySubjectRepository
    {
        private readonly ApplicationDbContext _db;
        private readonly IMapper _mapper;

        public SecondarySubjectRepository(ApplicationDbContext db, IMapper mapper)
        {
            _db = db;
            _mapper = mapper;
        }

        public async Task<SecondarySubjectDTO> Create(SecondarySubjectDTO objDTO)
        {
            var obj = _mapper.Map<SecondarySubjectDTO, SecondarySubject>(objDTO);
            var addedObj = _db.SecondarySubjects.Add(obj);
            await _db.SaveChangesAsync();

            return _mapper.Map<SecondarySubject, SecondarySubjectDTO>(addedObj.Entity);
        }

        public async Task<int> Delete(int id)
        {
            var obj = await _db.SecondarySubjects.FirstOrDefaultAsync(u => u.Id == id);
            if (obj != null)
            {
                _db.SecondarySubjects.Remove(obj);
                return await _db.SaveChangesAsync();
            }
            return 0;
        }

        public async Task<IEnumerable<SecondarySubjectDTO>> GetAll()
        {
            var data = await _db.SecondarySubjects.ToListAsync();
            return _mapper.Map<IEnumerable<SecondarySubject>, IEnumerable<SecondarySubjectDTO>>(data);
        }

        public async Task<IEnumerable<SecondarySubjectLookup>> GetLookup()
        {
            var data = await _db.SecondarySubjects.OrderBy(x => x.SubjectName).ToListAsync();
            return _mapper.Map<IEnumerable<SecondarySubject>, IEnumerable<SecondarySubjectLookup>>(data);
        }
        
        public async Task<IEnumerable<SecondarySubjectLookup>> GetLookupExamId(int examId)
        {
            var data = await _db.SecondarySubjects.Where(x => x.ExamTypeId == examId).OrderBy(x => x.SubjectName).ToListAsync();
            return _mapper.Map<IEnumerable<SecondarySubject>, IEnumerable<SecondarySubjectLookup>>(data);
        }

        public async Task<SecondarySubjectDTO> Update(SecondarySubjectDTO objDTO)
        {
            var objFromDb = await _db.SecondarySubjects.FirstOrDefaultAsync(u => u.Id == objDTO.Id);
            if (objFromDb != null)
            {
                objFromDb.ExamTypeId = objDTO.ExamTypeId;
                objFromDb.SubjectName = objDTO.SubjectName;
                objFromDb.SubjectCode = objDTO.SubjectCode;
                objFromDb.UpdatedByUserId = objDTO.UpdatedByUserId;
                objFromDb.UpdatedDate = DateTime.UtcNow.AddHours(8);
                _db.SecondarySubjects.Update(objFromDb);
                await _db.SaveChangesAsync();
                return _mapper.Map<SecondarySubject, SecondarySubjectDTO>(objFromDb);
            }
            return objDTO;

        }
    }

}
