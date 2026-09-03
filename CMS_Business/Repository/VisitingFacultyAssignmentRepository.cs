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
    public class VisitingFacultyAssignmentRepository : IVisitingFacultyAssignmentRepository
    {
        private readonly IDbContextFactory<ApplicationDbContext> _context;
        private readonly IMapper _mapper;

        public VisitingFacultyAssignmentRepository(IDbContextFactory<ApplicationDbContext> context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<VisitingFacultyAssignmentDTO> Create(VisitingFacultyAssignmentDTO objDTO)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var exists = await _db.VisitingFacultyAssignments.AnyAsync(a =>
                    a.VisitingFacultyUserId == objDTO.VisitingFacultyUserId && a.ProgrammeId == objDTO.ProgrammeId);
                if (exists)
                {
                    return objDTO;
                }

                var obj = _mapper.Map<VisitingFacultyAssignmentDTO, VisitingFacultyAssignment>(objDTO);
                var addedObj = _db.VisitingFacultyAssignments.Add(obj);
                await _db.SaveChangesAsync();

                return _mapper.Map<VisitingFacultyAssignment, VisitingFacultyAssignmentDTO>(addedObj.Entity);
            }
        }

        public async Task<int> Delete(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.VisitingFacultyAssignments.FirstOrDefaultAsync(a => a.Id == id);
                if (obj != null)
                {
                    _db.VisitingFacultyAssignments.Remove(obj);
                    return await _db.SaveChangesAsync();
                }
                return 0;
            }
        }

        public async Task<IEnumerable<VisitingFacultyAssignmentDTO>> GetAll()
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.VisitingFacultyAssignments.ToListAsync();
                return _mapper.Map<IEnumerable<VisitingFacultyAssignment>, IEnumerable<VisitingFacultyAssignmentDTO>>(data);
            }
        }

        public async Task<List<int>> GetProgrammeIdsForVisitingFaculty(Guid visitingFacultyUserId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                return await _db.VisitingFacultyAssignments
                    .Where(a => a.VisitingFacultyUserId == visitingFacultyUserId)
                    .Select(a => a.ProgrammeId)
                    .ToListAsync();
            }
        }
    }
}
