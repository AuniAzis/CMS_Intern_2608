using CMS_Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CMS_Business.Repository.IRepository
{
    public interface IDocumentTemplateRepository
    {
        Task<DocumentTemplateDTO> Create(DocumentTemplateDTO objDTO);
        Task<DocumentTemplateDTO> Update(DocumentTemplateDTO objDTO);
        Task<int> Delete(int id);
        Task<DocumentTemplateDTO> Get(int id);
        Task<DocumentTemplateDTO> GetByKey(string templateKey);
        Task<IEnumerable<DocumentTemplateDTO>> GetAll();
    }
}
