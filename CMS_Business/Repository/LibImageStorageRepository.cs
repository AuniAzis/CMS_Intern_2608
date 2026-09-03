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
    public class LibImageStorageRepository : ILibImageStorageRepository
    {
        private readonly IDbContextFactory<ApplicationDbContext> _context;
        private readonly IMapper _mapper;

        private readonly string azureConnectionString;
        private readonly string accountName;
        private readonly string accountKey;
        public LibImageStorageRepository(IDbContextFactory<ApplicationDbContext> context, IMapper mapper, IConfiguration configuration)
        {
            _context = context;
            _mapper = mapper;
            azureConnectionString = configuration.GetConnectionString("AzureConnectionString");
            accountName = "vacms";
            accountKey = "C+9aoWsuxQrNK2qjqjMFzBxty3kCreV5y4SGX5EVrX85TmetI2VbSLoDxvQpWf9T3USPzo0fzwEr+AStKmjs1w==";
        }

        public async Task<LibImageStorageDTO> Create(LibImageStorageDTO objDTO)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = _mapper.Map<LibImageStorageDTO, LibImageStorage>(objDTO);
                var addedObj = _db.LibImageStorages.Add(obj);
                await _db.SaveChangesAsync();

                return _mapper.Map<LibImageStorage, LibImageStorageDTO>(addedObj.Entity);
            }
        }

        public async Task<int> Delete(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.LibImageStorages.FirstOrDefaultAsync(u => u.Id == id);
                if (obj != null)
                {
                    _db.LibImageStorages.Remove(obj);
                    return await _db.SaveChangesAsync();
                }
                return 0;
            }
        }

        public async Task<IEnumerable<LibImageStorageDTO>> Get(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.LibImageStorages.Where(u => u.LibItemId == id).ToListAsync();
                return _mapper.Map<IEnumerable<LibImageStorage>, IEnumerable<LibImageStorageDTO>>(data);

            }
        }

        public async Task<IEnumerable<LibImageStorageDTO>> GetAll()
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.LibImageStorages.ToListAsync();
                return _mapper.Map<IEnumerable<LibImageStorage>, IEnumerable<LibImageStorageDTO>>(data);

            }
        }
        public async Task<LibImageStorageDTO> Update(LibImageStorageDTO objDTO)
        {

            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var objFromDb = await _db.LibImageStorages.FirstOrDefaultAsync(u => u.Id == objDTO.Id);
                if (objFromDb != null)
                {
                    objFromDb.FileName = objDTO.FileName;
                    objFromDb.CreatedDate = objDTO.CreatedDate;
                    objFromDb.CreatedByUserId = objDTO.CreatedByUserId;

                    _db.LibImageStorages.Update(objFromDb);
                    await _db.SaveChangesAsync();
                    return _mapper.Map<LibImageStorage, LibImageStorageDTO>(objFromDb);
                }
                return objDTO;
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

