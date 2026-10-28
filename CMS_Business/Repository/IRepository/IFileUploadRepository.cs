using BlazorInputFile;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_Business.Repository.IRepository
{
    public interface IFileUploadRepository
    {
        
        //public Task<string> Upload(string filename);
        public Task<string> Upload(IBrowserFile filename);
        public Task<string> Upload(IBrowserFile file, string customFileName);
        // As above, and the file opens and downloads as downloadFileName (e.g. IC_ABU_BIN_BAKAR.pdf) whatever its blob name.
        public Task<string> Upload(IBrowserFile file, string customFileName, string downloadFileName);
        // A file made in code (e.g. an attendance letter PDF), stored as blobName and opening as downloadFileName.
        public Task<string> Upload(byte[] content, string contentType, string blobName, string downloadFileName);
        public byte[] Show(string filename);
        public string ShowUrl(string filename);

        public Task<string> Download(string filename);
        public Task DownloadTest();

    }
}
