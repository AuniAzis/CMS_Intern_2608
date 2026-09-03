using System.Threading.Tasks;
using CMS_Models.TimetableGeneration;

namespace CMS_Business.Services.TimetableGeneration
{
    public interface ITimetableGeneratorService
    {
        /// <summary>
        /// Generates a weekly-template timetable plan. If commit=true, it will write ClassTimetable rows.
        /// </summary>
        Task<TimetableGenerateResult> GenerateAsync(TimetableGenerateRequest request, bool commit);
    }
}
