using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CMS_DataAccess;
using CMS_Models;
using Microsoft.EntityFrameworkCore;

namespace CMS_Business.Repository.IRepository
{
    public interface ICrmLeadFunctionRepository
    {
        public Task<IEnumerable<object>> GetESGStemLead();

        public Task<IEnumerable<object>> GetLeadGeneration();

        public Task<IEnumerable<object>> GetSchoolTiers();

        public Task<IEnumerable<object>> GetEnquiryFormDetails();  
    
        public Task<IEnumerable<object>> GetStudentDemographics();
    }
}
