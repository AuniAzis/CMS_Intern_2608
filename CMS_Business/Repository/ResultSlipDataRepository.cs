using AutoMapper;
using CMS_Business.Repository.IRepository;
using CMS_DataAccess;
using CMS_DataAccess.Dapper.DataDataAccess;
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
    public class ResultSlipDataRepository : IResultSlipDataRepository
    {
        private readonly IDbContextFactory<ApplicationDbContext> _context;
        private readonly IMapper _mapper;
        private readonly ISqlDataAccess _sql;

        public ResultSlipDataRepository(IDbContextFactory<ApplicationDbContext> context, IMapper mapper, ISqlDataAccess sql)
        {
            _context = context;
            _mapper = mapper;
            _sql = sql;
        }

        public async Task<ResultSlipDataDTO> Create(ResultSlipDataDTO objDTO)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = _mapper.Map<ResultSlipDataDTO, ResultSlipData>(objDTO);
                var addedObj = _db.ResultSlipDatas.Add(obj);
                await _db.SaveChangesAsync();

                return _mapper.Map<ResultSlipData, ResultSlipDataDTO>(addedObj.Entity);
            }
        }

        public async Task<ResultSlipDataDTO> Get(int studentId, int semesterId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.ResultSlipDatas.FirstOrDefaultAsync(u => u.StudentId == studentId && u.SemesterId == semesterId);
                if (obj != null)
                {
                    return _mapper.Map<ResultSlipData, ResultSlipDataDTO>(obj);
                }
                return new ResultSlipDataDTO();
            }
        }

        public async Task<ResultSlipDataDTO> Update(ResultSlipDataDTO objDTO)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var objFromDb = await _db.ResultSlipDatas.FirstOrDefaultAsync(u => u.Id == objDTO.Id);
                if (objFromDb != null)
                {
                    objFromDb.StudentId = objDTO.StudentId;
                    objFromDb.SemesterId = objDTO.SemesterId;
                    objFromDb.GPA = objDTO.GPA;
                    objFromDb.CGPA = objDTO.CGPA;
                    objFromDb.ProbationLetterSentDate = objDTO.ProbationLetterSentDate;
                    

                    _db.ResultSlipDatas.Update(objFromDb);
                    await _db.SaveChangesAsync();
                    return _mapper.Map<ResultSlipData, ResultSlipDataDTO>(objFromDb);
                }
                return objDTO;
            }
        }

        public async Task<ResultSlipDataDTO> UpdateProbationLetterSentDate(int studentId, int semesterId, DateTime sentDate)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var objFromDb = await _db.ResultSlipDatas.FirstOrDefaultAsync(u => u.StudentId == studentId && u.SemesterId == semesterId);
                if (objFromDb != null)
                {
                    objFromDb.ProbationLetterSentDate = sentDate;
                    _db.ResultSlipDatas.Update(objFromDb);
                    await _db.SaveChangesAsync();
                    return _mapper.Map<ResultSlipData, ResultSlipDataDTO>(objFromDb);
                }
                return new ResultSlipDataDTO();
            }
        }

        public async Task<IEnumerable<ResultSlipDataDTO>> GetAllBySemester(int semesterId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var results = await _db.ResultSlipDatas
                    .Where(r => r.SemesterId == semesterId)
                    .ToListAsync();
                return _mapper.Map<IEnumerable<ResultSlipData>, IEnumerable<ResultSlipDataDTO>>(results);
            }
        }

        public async Task<IEnumerable<ResultSlipDataDTO>> GetAll()
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var results = await _db.ResultSlipDatas.ToListAsync();
                return _mapper.Map<IEnumerable<ResultSlipData>, IEnumerable<ResultSlipDataDTO>>(results);
            }
        }

        public async Task<IEnumerable<ResultSlipDataDTO>> GetStudentsWithLowGPAForProbation(int semesterId, double gpaThreshold = 2.00)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var results = await _db.ResultSlipDatas
                    .Where(r => r.SemesterId == semesterId 
                        && r.GPA <= gpaThreshold 
                        && r.GPA > 0 
                        && r.ProbationLetterSentDate == null)
                    .ToListAsync();
                
                return _mapper.Map<IEnumerable<ResultSlipData>, IEnumerable<ResultSlipDataDTO>>(results);
            }
        }
    }
}
