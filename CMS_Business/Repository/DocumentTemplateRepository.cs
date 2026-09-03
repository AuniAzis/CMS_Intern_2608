using AutoMapper;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CMS_Business.Repository.IRepository;
using CMS_DataAccess;
using CMS_DataAccess.Data;
using CMS_Models;

namespace CMS_Business.Repository
{
    public class DocumentTemplateRepository : IDocumentTemplateRepository
    {
        private readonly IDbContextFactory<ApplicationDbContext> _context;
        private readonly IMapper _mapper;

        public DocumentTemplateRepository(IDbContextFactory<ApplicationDbContext> context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<DocumentTemplateDTO> Create(DocumentTemplateDTO objDTO)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = _mapper.Map<DocumentTemplateDTO, DocumentTemplate>(objDTO);
                var addedObj = _db.DocumentTemplates.Add(obj);
                await _db.SaveChangesAsync();
                return _mapper.Map<DocumentTemplate, DocumentTemplateDTO>(addedObj.Entity);
            }
        }

        public async Task<int> Delete(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.DocumentTemplates.FirstOrDefaultAsync(u => u.Id == id);
                if (obj != null)
                {
                    _db.DocumentTemplates.Remove(obj);
                    return await _db.SaveChangesAsync();
                }
                return 0;
            }
        }

        public async Task<DocumentTemplateDTO> Get(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.DocumentTemplates.FirstOrDefaultAsync(u => u.Id == id);
                if (obj != null)
                {
                    return _mapper.Map<DocumentTemplate, DocumentTemplateDTO>(obj);
                }
                return new DocumentTemplateDTO();
            }
        }

        public async Task<DocumentTemplateDTO> GetByKey(string templateKey)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.DocumentTemplates
                    .Where(t => t.TemplateKey == templateKey && t.IsActive)
                    .OrderByDescending(t => t.UpdatedDate ?? t.CreatedDate)
                    .FirstOrDefaultAsync();
                if (obj != null)
                {
                    return _mapper.Map<DocumentTemplate, DocumentTemplateDTO>(obj);
                }
                return null;
            }
        }

        public async Task<IEnumerable<DocumentTemplateDTO>> GetAll()
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.DocumentTemplates.OrderBy(t => t.Name).ToListAsync();
                return _mapper.Map<IEnumerable<DocumentTemplate>, IEnumerable<DocumentTemplateDTO>>(data);
            }
        }

        public async Task<DocumentTemplateDTO> Update(DocumentTemplateDTO objDTO)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var objFromDb = await _db.DocumentTemplates.FirstOrDefaultAsync(u => u.Id == objDTO.Id);
                if (objFromDb != null)
                {
                    objFromDb.TemplateKey = objDTO.TemplateKey;
                    objFromDb.Name = objDTO.Name;
                    objFromDb.GoogleDocUrl = objDTO.GoogleDocUrl;
                    objFromDb.IsActive = objDTO.IsActive;
                    objFromDb.UpdatedDate = objDTO.UpdatedDate;

                    _db.DocumentTemplates.Update(objFromDb);
                    await _db.SaveChangesAsync();
                    return _mapper.Map<DocumentTemplate, DocumentTemplateDTO>(objFromDb);
                }
                return objDTO;
            }
        }
    }
}
