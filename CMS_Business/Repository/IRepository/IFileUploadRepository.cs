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
        public byte[] Show(string filename);
        public string ShowUrl(string filename);

        public Task<string> Download(string filename);
        public Task DownloadTest();

    }
}
