using CMS_Models;
using Microsoft.AspNetCore.Components.Forms;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_Business.Repository.IRepository
{
    public interface IFileStorageRepository
    {
        public Task<FileStorageDTO> Create(FileStorageDTO objDTO);
        public Task<FileStorageDTO> Update(FileStorageDTO objDTO);
        public Task<FileStorageDTO> Get(int id);
        public Task<int> Delete(int id);
        public Task<FileStorageDTO> GetFileByStudentId(int studentid);
        public Task<IEnumerable<FileStorageDTO>> GetAllFileWithStudentId(int studentid);
        public Task<IEnumerable<FileStorageDTO>> GetAll();

        //azure
        public Task<string> UploadToAzure(IBrowserFile filename);
        public Task<string> UploadToAzure_ModifiedName(IBrowserFile filename, string newFileName);
        public Task<string> UploadToAzure_WithStream(Stream fileStream, string filename, string contentType);

        public string ShowUrlAzure(string filename);
        public string ShowUrlAzure1MthExpire(string filename);

        //ticket 
        public Task<TktFileStorageDTO> CreateTkt(TktFileStorageDTO objDTO);
        public Task<TktFileStorageDTO> UpdateTkt(TktFileStorageDTO objDTO);
        public Task<int> DeleteTkt(int id);
        public Task<TktFileStorageDTO> GetFileByTicketId(int ticketid);
        public Task<IEnumerable<TktFileStorageDTO>> GetAllFileWithTicketId(int ticketid);
        public Task<IEnumerable<TktFileStorageDTO>> GetAllTicket();

        public Task<TktUpdateFileStorageDTO> Create_TktUpdateFile(TktUpdateFileStorageDTO objDTO);
        public  Task<IEnumerable<TktUpdateFileStorageDTO>> GetAllFile_With_TktUpdateId(int ticketid);


    }
}
