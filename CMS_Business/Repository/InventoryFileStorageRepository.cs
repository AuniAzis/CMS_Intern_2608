using AutoMapper;
using Azure.Storage.Blobs.Models;
using Azure.Storage.Blobs;
using Azure.Storage.Sas;
using CMS_Business.Repository.IRepository;
using CMS_DataAccess;
using CMS_DataAccess.Data;
using CMS_Models;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_Business.Repository
{
    public class InventoryFileStorageRepository : IInventoryFileStorageRepository
    {
        private readonly IDbContextFactory<ApplicationDbContext> _context;
        private readonly IMapper _mapper;

        private readonly string azureConnectionString;
        private readonly string accountName;
        private readonly string accountKey;

        public InventoryFileStorageRepository(IDbContextFactory<ApplicationDbContext> context, IMapper mapper, IConfiguration configuration)
        {
            _context = context;
            _mapper = mapper;
            azureConnectionString = configuration.GetConnectionString("AzureConnectionString");
            accountName = "vacms";
            accountKey = "C+9aoWsuxQrNK2qjqjMFzBxty3kCreV5y4SGX5EVrX85TmetI2VbSLoDxvQpWf9T3USPzo0fzwEr+AStKmjs1w==";
        }

        public async Task<InventoryFileStorageDTO> Create(InventoryFileStorageDTO objDTO)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = _mapper.Map<InventoryFileStorageDTO, InventoryFileStorage>(objDTO);
                var addedObj = _db.InventoryFileStorages.Add(obj);
                await _db.SaveChangesAsync();

                return _mapper.Map<InventoryFileStorage, InventoryFileStorageDTO>(addedObj.Entity);
            }
        }

        public async Task<int> Delete(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.InventoryFileStorages.FirstOrDefaultAsync(u => u.Id == id);
                if (obj != null)
                {
                    _db.InventoryFileStorages.Remove(obj);
                    return await _db.SaveChangesAsync();
                }
                return 0;
            }
        }

        public async Task<IEnumerable<InventoryFileStorageDTO>> Get(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.InventoryFileStorages.Where(u => u.InventoryListId == id).ToListAsync();
                return _mapper.Map<IEnumerable<InventoryFileStorage>, IEnumerable<InventoryFileStorageDTO>>(data);

            }
        }

        public async Task<IEnumerable<InventoryFileStorageDTO>> GetAll()
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.InventoryFileStorages.ToListAsync();
                return _mapper.Map<IEnumerable<InventoryFileStorage>, IEnumerable<InventoryFileStorageDTO>>(data);

            }
        }

        public async Task<InventoryFileStorageDTO> Update(InventoryFileStorageDTO objDTO)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var objFromDb = await _db.InventoryFileStorages.FirstOrDefaultAsync(u => u.Id == objDTO.Id);
                if (objFromDb != null)
                {
                    objFromDb.FileName = objDTO.FileName;
                    objFromDb.Price = objDTO.Price;
                    objFromDb.Status = objDTO.Status;
                    objFromDb.DateCreated = objDTO.DateCreated;
                    objFromDb.CreatedByUserId = objDTO.CreatedByUserId;
                    objFromDb.InventoryListId = objDTO.InventoryListId;
                    objFromDb.InventoryRecordId = objDTO.InventoryRecordId;

                    _db.InventoryFileStorages.Update(objFromDb);
                    await _db.SaveChangesAsync();
                    return _mapper.Map<InventoryFileStorage, InventoryFileStorageDTO>(objFromDb);
                }
                return objDTO;
            }
        }

        public async Task<IEnumerable<InventoryFileStorageDTO>> GetAllWithInventoryId(int inventoryId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.InventoryFileStorages.Where(p => p.InventoryListId == inventoryId).ToListAsync();

                return _mapper.Map<IEnumerable<InventoryFileStorage>, IEnumerable<InventoryFileStorageDTO>>(data);
            }
        }

        public string ShowUrlAzure(string filename)
        {
            var sasBuilder = new BlobSasBuilder()
            {
                BlobContainerName = "vacmsdoc",
                BlobName = filename,
                ExpiresOn = DateTime.UtcNow.AddMinutes(10),
            };

            sasBuilder.SetPermissions(BlobAccountSasPermissions.Read);
            var sasToken = sasBuilder.ToSasQueryParameters(new Azure.Storage.StorageSharedKeyCredential(accountName, accountKey)).ToString();

            string Url = "https://vacms.blob.core.windows.net/vacmsdoc/" + filename;
            var PdfURL = Url + "?" + sasToken;

            return PdfURL;
            throw new NotImplementedException();
        }

        public async Task<string> UploadToAzure(IBrowserFile filename)
        {
            FileInfo fileInfo = new(filename.Name);

            var name = fileInfo.Name;

            var container = new BlobContainerClient(azureConnectionString, "vacmsdoc");

            BlobClient blobClient = container.GetBlobClient(name);

            //await using FileStream fs = new FileStream(name,FileMode.Create);
            using (var fileStream = filename.OpenReadStream())
            {
                await blobClient.UploadAsync(fileStream, new BlobHttpHeaders { ContentType = filename.ContentType });
            }
            return name;
        }


    }
}

