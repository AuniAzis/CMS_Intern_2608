using CMS_Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CMS_Business.Repository.IRepository
{
    public interface IELERubricRepository
    {
        // Category
        Task<IEnumerable<ELERubricCategoryDTO>> GetCategories();
        Task<ELERubricCategoryDTO> GetCategory(int id);
        Task<ELERubricCategoryDTO> CreateCategory(ELERubricCategoryDTO objDTO);
        Task<ELERubricCategoryDTO> UpdateCategory(ELERubricCategoryDTO objDTO);
        Task<int> DeleteCategory(int id);

        // Group
        Task<IEnumerable<ELERubricGroupDTO>> GetGroupsByCategoryId(int categoryId);
        Task<ELERubricGroupDTO> GetGroup(int id);
        Task<ELERubricGroupDTO> CreateGroup(ELERubricGroupDTO objDTO);
        Task<ELERubricGroupDTO> UpdateGroup(ELERubricGroupDTO objDTO);
        Task<int> DeleteGroup(int id);
        Task<IEnumerable<ELERubricGroupLookup>> GetGroupLookupByCategoryName(string categoryName);

        // Aggregate detail for the matrix builder page
        Task<ELERubricGroupDetailDTO> GetGroupDetail(int groupId);

        // Axis / AxisValue / Cell editing (upsert: Id == 0 creates, otherwise updates)
        Task<ELERubricAxisDTO> SaveAxis(ELERubricAxisDTO objDTO);
        Task<int> DeleteAxis(int id);
        Task<ELERubricAxisValueDTO> SaveAxisValue(ELERubricAxisValueDTO objDTO);
        Task<int> DeleteAxisValue(int id);
        Task<ELERubricCellDTO> SaveCell(int groupId, int rowAxisValueId, int? columnAxisValueId, decimal value, Guid userId);

        // Scoring lookup: for a NumericRange axis pass the raw numeric input; for an
        // ExactSelect axis pass the chosen ELERubricAxisValue.Id directly. Returns null
        // when nothing in the matrix matches (out-of-range input, or no cell filled in yet).
        Task<ELERubricCellDTO> LookupCellValue(int groupId, decimal? rowNumericInput, int? rowAxisValueId, decimal? columnNumericInput, int? columnAxisValueId);
    }
}
