using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using CMS_Business.Repository.IRepository;
using CMS_DataAccess.Data;
using CMS_DataAccess;
using CMS_Models;
using Microsoft.EntityFrameworkCore;

namespace CMS_Business.Repository
{
    public class CombinedClassGroupRepository : ICombinedClassGroupRepository
    {
        private readonly ApplicationDbContext _db;
        private readonly IMapper _mapper;
        public CombinedClassGroupRepository(ApplicationDbContext db, IMapper mapper)
        {
            _db = db; _mapper = mapper;
        }

        public async Task<CombinedClassGroupDTO> Create(CombinedClassGroupDTO dto)
        {
            var entity = _mapper.Map<CombinedClassGroup>(dto);
            _db.CombinedClassGroups.Add(entity);
            await _db.SaveChangesAsync();
            // add member rows
            foreach (var cid in dto.ClassIds.Distinct())
            {
                _db.CombinedClassGroupClasses.Add(new CombinedClassGroupClass { GroupId = entity.Id, ClassId = cid });
            }
            await _db.SaveChangesAsync();
            await _db.Entry(entity).Collection(e => e.Members).LoadAsync();
            return _mapper.Map<CombinedClassGroupDTO>(entity);
        }

        public async Task<IEnumerable<CombinedClassGroupDTO>> GetAll()
        {
            var groups = await _db.CombinedClassGroups.Include(g => g.Members).ToListAsync();
            return _mapper.Map<IEnumerable<CombinedClassGroupDTO>>(groups);
        }

        public async Task<CombinedClassGroupDTO> Get(int id)
        {
            var group = await _db.CombinedClassGroups.Include(g => g.Members).FirstOrDefaultAsync(g => g.Id == id);
            return group == null ? null : _mapper.Map<CombinedClassGroupDTO>(group);
        }

        public async Task<int> Delete(int id)
        {
            var grp = await _db.CombinedClassGroups.FirstOrDefaultAsync(g => g.Id == id);
            if (grp == null) return 0;
            var members = _db.CombinedClassGroupClasses.Where(m => m.GroupId == id);
            _db.CombinedClassGroupClasses.RemoveRange(members);
            _db.CombinedClassGroups.Remove(grp);
            return await _db.SaveChangesAsync();
        }

        public async Task<CombinedClassGroupDTO> AddClasses(int groupId, IEnumerable<int> classIds)
        {
            var grp = await _db.CombinedClassGroups.Include(g => g.Members).FirstOrDefaultAsync(g => g.Id == groupId);
            if (grp == null) return null;
            var existing = grp.Members.Select(m => m.ClassId).ToHashSet();
            foreach (var cid in classIds.Distinct())
            {
                if (!existing.Contains(cid))
                    _db.CombinedClassGroupClasses.Add(new CombinedClassGroupClass { GroupId = groupId, ClassId = cid });
            }
            await _db.SaveChangesAsync();
            await _db.Entry(grp).Collection(g => g.Members).LoadAsync();
            return _mapper.Map<CombinedClassGroupDTO>(grp);
        }
    }
}