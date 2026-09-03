using AutoMapper;
using CMS_Business.Repository.IRepository;
using CMS_DataAccess;
using CMS_DataAccess.Data;
using CMS_Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CMS_Business.Repository
{
    public class ELERubricRepository : IELERubricRepository
    {
        private readonly IDbContextFactory<ApplicationDbContext> _context;
        private readonly IMapper _mapper;

        public ELERubricRepository(IDbContextFactory<ApplicationDbContext> context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        #region Category

        public async Task<IEnumerable<ELERubricCategoryDTO>> GetCategories()
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.ELERubricCategories.OrderBy(c => c.DisplayOrder).ToListAsync();
                var categoryIds = data.Select(c => c.Id).ToList();
                var groupCounts = await _db.ELERubricGroups
                    .Where(g => categoryIds.Contains(g.CategoryId))
                    .GroupBy(g => g.CategoryId)
                    .Select(g => new { CategoryId = g.Key, Count = g.Count() })
                    .ToListAsync();

                var result = new List<ELERubricCategoryDTO>();
                foreach (var obj in data)
                {
                    var dto = _mapper.Map<ELERubricCategory, ELERubricCategoryDTO>(obj);
                    dto.GroupCount = groupCounts.FirstOrDefault(g => g.CategoryId == obj.Id)?.Count ?? 0;
                    result.Add(dto);
                }
                return result;
            }
        }

        public async Task<ELERubricCategoryDTO> GetCategory(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.ELERubricCategories.FirstOrDefaultAsync(c => c.Id == id);
                return obj != null ? _mapper.Map<ELERubricCategory, ELERubricCategoryDTO>(obj) : new ELERubricCategoryDTO();
            }
        }

        public async Task<ELERubricCategoryDTO> CreateCategory(ELERubricCategoryDTO objDTO)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = _mapper.Map<ELERubricCategoryDTO, ELERubricCategory>(objDTO);
                var addedObj = _db.ELERubricCategories.Add(obj);
                await _db.SaveChangesAsync();
                return _mapper.Map<ELERubricCategory, ELERubricCategoryDTO>(addedObj.Entity);
            }
        }

        public async Task<ELERubricCategoryDTO> UpdateCategory(ELERubricCategoryDTO objDTO)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var objFromDb = await _db.ELERubricCategories.FirstOrDefaultAsync(c => c.Id == objDTO.Id);
                if (objFromDb == null) return objDTO;

                objFromDb.Name = objDTO.Name;
                objFromDb.DisplayOrder = objDTO.DisplayOrder;
                objFromDb.IsActive = objDTO.IsActive;
                objFromDb.UpdatedDate = DateTime.UtcNow.AddHours(8);
                objFromDb.UpdatedByUserId = objDTO.UpdatedByUserId;

                await _db.SaveChangesAsync();
                return _mapper.Map<ELERubricCategory, ELERubricCategoryDTO>(objFromDb);
            }
        }

        public async Task<int> DeleteCategory(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.ELERubricCategories.FirstOrDefaultAsync(c => c.Id == id);
                if (obj == null) return 0;

                // Groups/Axes/AxisValues/Cells all cascade at the DB level from here down -
                // see ApplicationDbContext.OnModelCreating for why that's safe (no shared table
                // is reachable via more than one cascade path from Category).
                _db.ELERubricCategories.Remove(obj);
                return await _db.SaveChangesAsync();
            }
        }

        #endregion

        #region Group

        public async Task<IEnumerable<ELERubricGroupDTO>> GetGroupsByCategoryId(int categoryId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var category = await _db.ELERubricCategories.FirstOrDefaultAsync(c => c.Id == categoryId);
                var data = await _db.ELERubricGroups
                    .Where(g => g.CategoryId == categoryId)
                    .OrderBy(g => g.DisplayOrder)
                    .ToListAsync();

                var result = _mapper.Map<IEnumerable<ELERubricGroup>, IEnumerable<ELERubricGroupDTO>>(data).ToList();
                result.ForEach(d => d.CategoryName = category?.Name);
                return result;
            }
        }

        public async Task<ELERubricGroupDTO> GetGroup(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.ELERubricGroups.FirstOrDefaultAsync(g => g.Id == id);
                if (obj == null) return new ELERubricGroupDTO();

                var dto = _mapper.Map<ELERubricGroup, ELERubricGroupDTO>(obj);
                dto.CategoryName = (await _db.ELERubricCategories.FirstOrDefaultAsync(c => c.Id == obj.CategoryId))?.Name;
                return dto;
            }
        }

        public async Task<ELERubricGroupDTO> CreateGroup(ELERubricGroupDTO objDTO)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = _mapper.Map<ELERubricGroupDTO, ELERubricGroup>(objDTO);
                var addedObj = _db.ELERubricGroups.Add(obj);
                await _db.SaveChangesAsync();
                return _mapper.Map<ELERubricGroup, ELERubricGroupDTO>(addedObj.Entity);
            }
        }

        public async Task<ELERubricGroupDTO> UpdateGroup(ELERubricGroupDTO objDTO)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var objFromDb = await _db.ELERubricGroups.FirstOrDefaultAsync(g => g.Id == objDTO.Id);
                if (objFromDb == null) return objDTO;

                objFromDb.Name = objDTO.Name;
                objFromDb.DisplayOrder = objDTO.DisplayOrder;
                objFromDb.ValueMode = objDTO.ValueMode;
                objFromDb.IsActive = objDTO.IsActive;
                objFromDb.UpdatedDate = DateTime.UtcNow.AddHours(8);
                objFromDb.UpdatedByUserId = objDTO.UpdatedByUserId;

                await _db.SaveChangesAsync();
                return _mapper.Map<ELERubricGroup, ELERubricGroupDTO>(objFromDb);
            }
        }

        public async Task<int> DeleteGroup(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.ELERubricGroups.FirstOrDefaultAsync(g => g.Id == id);
                if (obj == null) return 0;

                _db.ELERubricGroups.Remove(obj);
                return await _db.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<ELERubricGroupLookup>> GetGroupLookupByCategoryName(string categoryName)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.ELERubricGroups
                    .Include(g => g.Category)
                    .Where(g => g.Category.Name == categoryName && g.IsActive)
                    .OrderBy(g => g.DisplayOrder)
                    .ToListAsync();
                return _mapper.Map<IEnumerable<ELERubricGroup>, IEnumerable<ELERubricGroupLookup>>(data);
            }
        }

        #endregion

        #region Detail (builder aggregate)

        public async Task<ELERubricGroupDetailDTO> GetGroupDetail(int groupId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var group = await _db.ELERubricGroups.FirstOrDefaultAsync(g => g.Id == groupId);
                if (group == null) return new ELERubricGroupDetailDTO { Group = new ELERubricGroupDTO() };

                var groupDto = await GetGroup(groupId);

                var axes = await _db.ELERubricAxes
                    .Where(a => a.GroupId == groupId)
                    .OrderBy(a => a.AxisRole).ThenBy(a => a.DisplayOrder)
                    .ToListAsync();
                var axisIds = axes.Select(a => a.Id).ToList();
                var axisValues = await _db.ELERubricAxisValues
                    .Where(v => axisIds.Contains(v.AxisId))
                    .OrderBy(v => v.DisplayOrder)
                    .ToListAsync();
                var cells = await _db.ELERubricCells.Where(c => c.GroupId == groupId).ToListAsync();

                var detail = new ELERubricGroupDetailDTO
                {
                    Group = groupDto,
                    Cells = _mapper.Map<IEnumerable<ELERubricCell>, IEnumerable<ELERubricCellDTO>>(cells).ToList()
                };

                foreach (var axis in axes)
                {
                    detail.Axes.Add(new ELERubricAxisDetailDTO
                    {
                        Axis = _mapper.Map<ELERubricAxis, ELERubricAxisDTO>(axis),
                        AxisValues = _mapper.Map<IEnumerable<ELERubricAxisValue>, IEnumerable<ELERubricAxisValueDTO>>(
                            axisValues.Where(v => v.AxisId == axis.Id)).ToList()
                    });
                }

                return detail;
            }
        }

        #endregion

        #region Axis / AxisValue / Cell

        public async Task<ELERubricAxisDTO> SaveAxis(ELERubricAxisDTO objDTO)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                if (objDTO.Id > 0)
                {
                    var objFromDb = await _db.ELERubricAxes.FirstOrDefaultAsync(a => a.Id == objDTO.Id);
                    if (objFromDb != null)
                    {
                        objFromDb.Name = objDTO.Name;
                        objFromDb.MatchMode = objDTO.MatchMode;
                        objFromDb.DisplayOrder = objDTO.DisplayOrder;
                        objFromDb.UpdatedDate = DateTime.UtcNow.AddHours(8);
                        objFromDb.UpdatedByUserId = objDTO.UpdatedByUserId;
                        await _db.SaveChangesAsync();
                        return _mapper.Map<ELERubricAxis, ELERubricAxisDTO>(objFromDb);
                    }
                }

                var obj = _mapper.Map<ELERubricAxisDTO, ELERubricAxis>(objDTO);
                var addedObj = _db.ELERubricAxes.Add(obj);
                await _db.SaveChangesAsync();
                return _mapper.Map<ELERubricAxis, ELERubricAxisDTO>(addedObj.Entity);
            }
        }

        public async Task<int> DeleteAxis(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var axisValueIds = await _db.ELERubricAxisValues.Where(v => v.AxisId == id).Select(v => v.Id).ToListAsync();
                if (axisValueIds.Any())
                {
                    var cells = await _db.ELERubricCells
                        .Where(c => axisValueIds.Contains(c.RowAxisValueId) || (c.ColumnAxisValueId != null && axisValueIds.Contains(c.ColumnAxisValueId.Value)))
                        .ToListAsync();
                    _db.ELERubricCells.RemoveRange(cells);
                }

                var obj = await _db.ELERubricAxes.FirstOrDefaultAsync(a => a.Id == id);
                if (obj == null) return 0;

                _db.ELERubricAxes.Remove(obj); // cascades to its AxisValues at the DB level
                return await _db.SaveChangesAsync();
            }
        }

        public async Task<ELERubricAxisValueDTO> SaveAxisValue(ELERubricAxisValueDTO objDTO)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                if (objDTO.Id > 0)
                {
                    var objFromDb = await _db.ELERubricAxisValues.FirstOrDefaultAsync(v => v.Id == objDTO.Id);
                    if (objFromDb != null)
                    {
                        objFromDb.Label = objDTO.Label;
                        objFromDb.MinValue = objDTO.MinValue;
                        objFromDb.MaxValue = objDTO.MaxValue;
                        objFromDb.DisplayOrder = objDTO.DisplayOrder;
                        await _db.SaveChangesAsync();
                        return _mapper.Map<ELERubricAxisValue, ELERubricAxisValueDTO>(objFromDb);
                    }
                }

                var obj = _mapper.Map<ELERubricAxisValueDTO, ELERubricAxisValue>(objDTO);
                var addedObj = _db.ELERubricAxisValues.Add(obj);
                await _db.SaveChangesAsync();
                return _mapper.Map<ELERubricAxisValue, ELERubricAxisValueDTO>(addedObj.Entity);
            }
        }

        public async Task<int> DeleteAxisValue(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var cells = await _db.ELERubricCells
                    .Where(c => c.RowAxisValueId == id || c.ColumnAxisValueId == id)
                    .ToListAsync();
                _db.ELERubricCells.RemoveRange(cells);

                var obj = await _db.ELERubricAxisValues.FirstOrDefaultAsync(v => v.Id == id);
                if (obj == null) return 0;

                _db.ELERubricAxisValues.Remove(obj);
                return await _db.SaveChangesAsync();
            }
        }

        public async Task<ELERubricCellDTO> SaveCell(int groupId, int rowAxisValueId, int? columnAxisValueId, decimal value, Guid userId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.ELERubricCells.FirstOrDefaultAsync(c =>
                    c.GroupId == groupId && c.RowAxisValueId == rowAxisValueId && c.ColumnAxisValueId == columnAxisValueId);

                if (obj != null)
                {
                    obj.Value = value;
                    obj.UpdatedDate = DateTime.UtcNow.AddHours(8);
                    obj.UpdatedByUserId = userId;
                    await _db.SaveChangesAsync();
                    return _mapper.Map<ELERubricCell, ELERubricCellDTO>(obj);
                }

                var newObj = new ELERubricCell
                {
                    GroupId = groupId,
                    RowAxisValueId = rowAxisValueId,
                    ColumnAxisValueId = columnAxisValueId,
                    Value = value,
                    CreatedByUserId = userId
                };
                var addedObj = _db.ELERubricCells.Add(newObj);
                await _db.SaveChangesAsync();
                return _mapper.Map<ELERubricCell, ELERubricCellDTO>(addedObj.Entity);
            }
        }

        #endregion

        #region Lookup

        public async Task<ELERubricCellDTO> LookupCellValue(int groupId, decimal? rowNumericInput, int? rowAxisValueId, decimal? columnNumericInput, int? columnAxisValueId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var axes = await _db.ELERubricAxes.Where(a => a.GroupId == groupId).ToListAsync();
                var rowAxis = axes.FirstOrDefault(a => a.AxisRole == "Row");
                var columnAxis = axes.FirstOrDefault(a => a.AxisRole == "Column");

                int? resolvedRowId = rowAxisValueId;
                if (rowAxis != null && rowAxis.MatchMode == "NumericRange" && rowNumericInput.HasValue)
                {
                    var rowValues = await _db.ELERubricAxisValues.Where(v => v.AxisId == rowAxis.Id).ToListAsync();
                    resolvedRowId = rowValues.FirstOrDefault(v =>
                        rowNumericInput.Value >= (v.MinValue ?? decimal.MinValue) &&
                        rowNumericInput.Value <= (v.MaxValue ?? decimal.MaxValue))?.Id;
                }

                int? resolvedColumnId = columnAxisValueId;
                if (columnAxis != null && columnAxis.MatchMode == "NumericRange" && columnNumericInput.HasValue)
                {
                    var columnValues = await _db.ELERubricAxisValues.Where(v => v.AxisId == columnAxis.Id).ToListAsync();
                    resolvedColumnId = columnValues.FirstOrDefault(v =>
                        columnNumericInput.Value >= (v.MinValue ?? decimal.MinValue) &&
                        columnNumericInput.Value <= (v.MaxValue ?? decimal.MaxValue))?.Id;
                }

                if (rowAxis != null && resolvedRowId == null)
                {
                    return null;
                }

                var cell = await _db.ELERubricCells.FirstOrDefaultAsync(c =>
                    c.GroupId == groupId && c.RowAxisValueId == resolvedRowId && c.ColumnAxisValueId == resolvedColumnId);

                return cell != null ? _mapper.Map<ELERubricCell, ELERubricCellDTO>(cell) : null;
            }
        }

        #endregion
    }
}
