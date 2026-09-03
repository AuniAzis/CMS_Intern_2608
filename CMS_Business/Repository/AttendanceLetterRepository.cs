using AutoMapper;
using CMS_Business.Repository.IRepository;
using CMS_DataAccess.Data;
using CMS_Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CMS_Business.Repository
{
    public class AttendanceLetterRepository : IAttendanceLetterRepository
    {
        private readonly IDbContextFactory<ApplicationDbContext> _contextFactory;
        private readonly IMapper _mapper;

        public AttendanceLetterRepository(IDbContextFactory<ApplicationDbContext> contextFactory, IMapper mapper)
        {
            _contextFactory = contextFactory;
            _mapper = mapper;
        }

        public async Task<AttendanceLetterDTO> Create(AttendanceLetterDTO dto)
        {
            using var db = _contextFactory.CreateDbContext();
            var entity = _mapper.Map<AttendanceLetterDTO, CMS_DataAccess.AttendanceLetter>(dto);
            db.AttendanceLetters.Add(entity);
            await db.SaveChangesAsync();
            return _mapper.Map<CMS_DataAccess.AttendanceLetter, AttendanceLetterDTO>(entity);
        }

        public async Task<IEnumerable<AttendanceLetterDTO>> GetByStudentClass(int studentId, int classId)
        {
            using var db = _contextFactory.CreateDbContext();
            var list = await db.AttendanceLetters.Where(a => a.StudentId == studentId && a.ClassId == classId).ToListAsync();
            return _mapper.Map<IEnumerable<CMS_DataAccess.AttendanceLetter>, IEnumerable<AttendanceLetterDTO>>(list);
        }

        public async Task<bool> Exists(int studentId, int classId, string letterType)
        {
            using var db = _contextFactory.CreateDbContext();
            return await db.AttendanceLetters.AnyAsync(a => a.StudentId == studentId && a.ClassId == classId && a.LetterType == letterType);
        }

        public async Task<HashSet<int>> GetBarredStudentIdsByClassId(int classId)
        {
            using var db = _contextFactory.CreateDbContext();
            var studentIds = await db.AttendanceLetters
                .Where(a => a.ClassId == classId && a.LetterType == "Barring")
                .Select(a => a.StudentId)
                .Distinct()
                .ToListAsync();
            return studentIds.ToHashSet();
        }
    }
}
