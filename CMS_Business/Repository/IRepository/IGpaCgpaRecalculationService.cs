namespace CMS_Business.Repository.IRepository
{
    public interface IGpaCgpaRecalculationService
    {
        /// <summary>
        /// Recalculates GPA/CGPA for all students in a given class and persists to ResultSlipData.
        /// </summary>
        Task RecalculateForClassAsync(int classId);
    }
}