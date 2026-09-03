using AutoMapper;
using Azure.Storage.Blobs.Models;
using Azure.Storage.Blobs;
using CMS_Business.Repository.IRepository;
using CMS_DataAccess;
using CMS_DataAccess.Data;
using CMS_Models;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Azure.Storage.Sas;
using System.Reflection.Metadata.Ecma335;

namespace CMS_Business.Repository
{
    public class FileStorageRepository : IFileStorageRepository
    {
        private readonly IDbContextFactory<ApplicationDbContext> _context;
        private readonly IMapper _mapper;

        private readonly string azureConnectionString;
        private readonly string accountName;
        private readonly string accountKey;

        public FileStorageRepository(IDbContextFactory<ApplicationDbContext> context, IMapper mapper, IConfiguration configuration)
        {
            _context = context;
            _mapper = mapper;
            azureConnectionString = configuration.GetConnectionString("AzureConnectionString");
            accountName = "vacms";
            accountKey = "C+9aoWsuxQrNK2qjqjMFzBxty3kCreV5y4SGX5EVrX85TmetI2VbSLoDxvQpWf9T3USPzo0fzwEr+AStKmjs1w==";
        }

        // ==== AZURE =====
        #region AZURE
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
            var Azure_File_URL = Url + "?" + sasToken;

            return Azure_File_URL;
        }
        public string ShowUrlAzure1MthExpire(string filename)
        {
            var sasBuilder = new BlobSasBuilder()
            {
                BlobContainerName = "vacmsdoc",
                BlobName = filename,
                ExpiresOn = DateTime.UtcNow.AddMonths(1),

            };

            sasBuilder.SetPermissions(BlobAccountSasPermissions.Read);
            var sasToken = sasBuilder.ToSasQueryParameters(new Azure.Storage.StorageSharedKeyCredential(accountName, accountKey)).ToString();

            string Url = "https://vacms.blob.core.windows.net/vacmsdoc/" + filename;
            var Azure_File_URL = Url + "?" + sasToken;

            return Azure_File_URL;
        }
        public async Task<string> UploadToAzure(IBrowserFile filename)
        {
            FileInfo fileInfo = new(filename.Name);

            var name = fileInfo.Name;

            var container = new BlobContainerClient(azureConnectionString, "vacmsdoc");

            BlobClient blobClient = container.GetBlobClient(name);

            //await using FileStream fs = new FileStream(name,FileMode.Create);
            
            using (var fileStream = filename.OpenReadStream(2097152))
            {
                Console.WriteLine(fileStream);
                await blobClient.UploadAsync(fileStream, new BlobHttpHeaders { ContentType = filename.ContentType });
            }
            return name;
        }

        public async Task<string> UploadToAzure_ModifiedName(IBrowserFile file, string newFileName)
        {
            var container = new BlobContainerClient(azureConnectionString, "vacmsdoc");

            BlobClient blobClient = container.GetBlobClient(newFileName); // Use the new file name here

            using (var fileStream = file.OpenReadStream())
            {
                await blobClient.UploadAsync(fileStream, new BlobHttpHeaders { ContentType = file.ContentType });
            }
            return newFileName;
        }

        public async Task<string> UploadToAzure_WithStream(Stream fileStream, string filename, string contentType) //For auto-generate and direct upload
        {
            var safeFileName = Path.GetFileName(filename);

            var container = new BlobContainerClient(azureConnectionString, "vacmsdoc");
            BlobClient blobClient = container.GetBlobClient(safeFileName);

            await blobClient.UploadAsync(fileStream, new BlobHttpHeaders { ContentType = contentType }); 

            return safeFileName;
        }

        public async Task<List<string>> UploadMultipleToAzureModifiedName(List<IBrowserFile> files)
        {
            var container = new BlobContainerClient(azureConnectionString, "vacmsdoc");
            var uploadedFileNames = new List<string>();

            foreach (var file in files)
            {
                string newFileName = $"{Guid.NewGuid()}{Path.GetExtension(file.Name)}";
                BlobClient blobClient = container.GetBlobClient(newFileName);

                using (var fileStream = file.OpenReadStream())
                {
                    await blobClient.UploadAsync(fileStream, new BlobHttpHeaders { ContentType = file.ContentType });
                }

                uploadedFileNames.Add(newFileName);
            }

            return uploadedFileNames;
        }

        #endregion

        // ==== FILE STORAGE =====
        #region FILE STORAGE
        public async Task<FileStorageDTO> Create(FileStorageDTO objDTO)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = _mapper.Map<FileStorageDTO, FileStorage>(objDTO);
                var addedObj = _db.FileStorages.Add(obj);
                await _db.SaveChangesAsync();

                return _mapper.Map<FileStorage, FileStorageDTO>(addedObj.Entity);
            }
        }

        public async Task<FileStorageDTO> Update(FileStorageDTO objDTO)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var objFromDb = await _db.FileStorages.FirstOrDefaultAsync(u => u.Id == objDTO.Id);
                if (objFromDb != null)
                {
                    objFromDb.FileName = objDTO.FileName;
                    objFromDb.DateCreated = objDTO.DateCreated;
                    objFromDb.CreatedByUserId = objDTO.CreatedByUserId;
                    objFromDb.StudentId = objDTO.StudentId;
                    objFromDb.AcknowledgeDate = objDTO.AcknowledgeDate;
                    _db.FileStorages.Update(objFromDb);
                    await _db.SaveChangesAsync();
                    return _mapper.Map<FileStorage, FileStorageDTO>(objFromDb);
                }
                return objDTO;
            }
        }

        public async Task<int> Delete(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.FileStorages.FirstOrDefaultAsync(u => u.Id == id);
                if (obj != null)
                {
                    _db.FileStorages.Remove(obj);
                    return await _db.SaveChangesAsync();
                }
                return 0;
            }
        }

        public async Task<FileStorageDTO> Get(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.FileStorages.FirstOrDefaultAsync(u => u.Id == id);
                if (obj != null)
                {
                    return _mapper.Map<FileStorage, FileStorageDTO>(obj);
                }
                return new FileStorageDTO();
            }
        }

        public async Task<IEnumerable<FileStorageDTO>> GetAll()
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.FileStorages.ToListAsync();
                return _mapper.Map<IEnumerable<FileStorage>, IEnumerable<FileStorageDTO>>(data);

            }
        }

        public async Task<IEnumerable<FileStorageDTO>> GetAllFileWithStudentId(int studentid)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.FileStorages.Where(u => u.StudentId == studentid).ToListAsync();
                return _mapper.Map<IEnumerable<FileStorage>, IEnumerable<FileStorageDTO>>(data);
            }
        }

        public async Task<FileStorageDTO> GetFileByStudentId(int studentid)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.FileStorages.FirstOrDefaultAsync(u => u.StudentId == studentid);
                if (obj != null)
                {
                    return _mapper.Map<FileStorage, FileStorageDTO>(obj);
                }
                return new FileStorageDTO();
            }
        }
        #endregion

        // ==== TICKET FILE UPLOADS ======
        #region TICKET FILE UPLOADS
        public async Task<TktFileStorageDTO> CreateTkt(TktFileStorageDTO objDTO)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = _mapper.Map<TktFileStorageDTO, TktFileStorage>(objDTO);
                var addedObj = _db.TktFileStorages.Add(obj);
                await _db.SaveChangesAsync();

                return _mapper.Map<TktFileStorage, TktFileStorageDTO>(addedObj.Entity);
            }
        }

        public async Task<TktFileStorageDTO> UpdateTkt(TktFileStorageDTO objDTO)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var objFromDb = await _db.TktFileStorages.FirstOrDefaultAsync(u => u.Id == objDTO.Id);
                if (objFromDb != null)
                {
                    objFromDb.FileName = objDTO.FileName;
                    objFromDb.DateCreated = objDTO.DateCreated;
                    objFromDb.CreatedByUserId = objDTO.CreatedByUserId;
                    objFromDb.TicketId = objDTO.TicketId;

                    _db.TktFileStorages.Update(objFromDb);
                    await _db.SaveChangesAsync();
                    return _mapper.Map<TktFileStorage, TktFileStorageDTO>(objFromDb);
                }
                return objDTO;
            }
        }

        public async Task<int> DeleteTkt(int id)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.TktFileStorages.FirstOrDefaultAsync(u => u.Id == id);
                if (obj != null)
                {
                    _db.TktFileStorages.Remove(obj);
                    return await _db.SaveChangesAsync();
                }
                return 0;
            }
        }

        public async Task<IEnumerable<TktFileStorageDTO>> GetAllTicket()
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.TktFileStorages.ToListAsync();
                return _mapper.Map<IEnumerable<TktFileStorage>, IEnumerable<TktFileStorageDTO>>(data);

            }
        }

        public async Task<TktFileStorageDTO> GetFileByTicketId(int ticketid)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = await _db.TktFileStorages.FirstOrDefaultAsync(u => u.TicketId == ticketid);
                if (obj != null)
                {
                    return _mapper.Map<TktFileStorage, TktFileStorageDTO>(obj);
                }
                return new TktFileStorageDTO();
            }
        }

        public async Task<IEnumerable<TktFileStorageDTO>> GetAllFileWithTicketId(int ticketid)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.TktFileStorages.Where(u => u.TicketId == ticketid).ToListAsync();
                return _mapper.Map<IEnumerable<TktFileStorage>, IEnumerable<TktFileStorageDTO>>(data);
            }
        }
        #endregion

        // ==== TktUPDATE FILE UPLOADS ======
        #region TktUPDATEFILE UPLOADS
        public async Task<TktUpdateFileStorageDTO> Create_TktUpdateFile(TktUpdateFileStorageDTO objDTO)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var obj = _mapper.Map<TktUpdateFileStorageDTO, TktUpdateFileStorage>(objDTO);
                var addedObj = _db.TktUpdateFileStorages.Add(obj);
                await _db.SaveChangesAsync();

                return _mapper.Map<TktUpdateFileStorage, TktUpdateFileStorageDTO>(addedObj.Entity);
            }
        }

        public async Task<IEnumerable<TktUpdateFileStorageDTO>> GetAllFile_With_TktUpdateId(int tktUpdateId)
        {
            using ApplicationDbContext _db = _context.CreateDbContext();
            {
                var data = await _db.TktUpdateFileStorages.Where(u => u.TktUpdateId == tktUpdateId).ToListAsync();
                return _mapper.Map<IEnumerable<TktUpdateFileStorage>, IEnumerable<TktUpdateFileStorageDTO>>(data);
            }
        }
        #endregion TktUPDATE FILE UPLOADS

    }
}
