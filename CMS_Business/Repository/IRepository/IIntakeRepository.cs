using CMS_Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_Business.Repository.IRepository
{
    public interface IIntakeRepository
    {
        public Task<IntakeDTO> Create(IntakeDTO objDTO);
        public Task<IntakeDTO> Update(IntakeDTO objDTO);
        public Task<int> Delete(int id);
        public Task<IntakeDTO> GetById(int id);
        public Task<IEnumerable<IntakeDTO>> GetAll();
        public Task<IEnumerable<IntakeLookup>> GetLookup();
    }
}
