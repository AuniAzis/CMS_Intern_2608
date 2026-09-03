using CMS_Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_Business.Repository.IRepository
{
    public interface IResultSlipDataRepository
    {
        public Task<ResultSlipDataDTO> Create(ResultSlipDataDTO objDTO);
        public Task<ResultSlipDataDTO> Update(ResultSlipDataDTO objDTO);
        public Task<ResultSlipDataDTO> Get(int studentId, int semesterId);
        public Task<ResultSlipDataDTO> UpdateProbationLetterSentDate(int studentId, int semesterId, DateTime sentDate);
        public Task<IEnumerable<ResultSlipDataDTO>> GetAllBySemester(int semesterId);
        public Task<IEnumerable<ResultSlipDataDTO>> GetAll();
        public Task<IEnumerable<ResultSlipDataDTO>> GetStudentsWithLowGPAForProbation(int semesterId, double gpaThreshold = 2.00);
    }
}
