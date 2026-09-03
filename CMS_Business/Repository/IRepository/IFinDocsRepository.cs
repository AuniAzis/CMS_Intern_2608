using CMS_Models;
using Microsoft.AspNetCore.Components.Forms;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_Business.Repository.IRepository
{
    public interface IFinDocsRepository
    {
        //finance Docs
        public Task<FinDocsListDTO> CreateFinDocs(FinDocsListDTO objDTO);
        public Task<FinDocsListDTO> UpdateFinDocs(FinDocsListDTO objDTO);
        public Task<int> DeleteFinDocs(int id);
        public Task<IEnumerable<FinDocsListDTO>> GetAllFinDocs();
        public Task<IEnumerable<FinDocsListDTO>> GetAllFinDocsAssignedToUserEmail(string currentUserEmail);
        public Task<List<FinDocsListDTO>> GetFinDocsListWithDetails();
        public Task<IEnumerable<object>> GetPaymentDueList();
        public Task<IEnumerable<object>> GetPaymentDueList2();
        public Task<IEnumerable<object>> GetPaymentDueList3();
        public Task<List<FinanceReconciliationDTO>> GetReconciliationReport();
    }
}
