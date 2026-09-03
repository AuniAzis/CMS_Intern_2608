using CMS_Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CMS_Business.Repository.IRepository
{
    public interface ITuitionFeeBreakdownRepository
    {
        Task<IEnumerable<TuitionFeeBreakdownDTO>> GetByTuitionFeeId(int tuitionFeeId);
        Task<IEnumerable<TuitionFeeBreakdownDTO>> GetByTuitionFeeIdAndIntakeId(int tuitionFeeId, int intakeId);
        Task<IEnumerable<int>> GetIntakeIdsByTuitionFeeId(int tuitionFeeId);
        Task SaveBreakdowns(int tuitionFeeId, int intakeId, List<TuitionFeeBreakdownDTO> breakdowns, Guid? userId);
    }
}
