using Microsoft.AspNetCore.Components.Forms;
using System.IO;
using CMSWeb_Server.Service.IService;

namespace CMSWeb_Server.Service
{
    public class FileUpload : IFileUpload
    {
        private readonly IWebHostEnvironment _webHostEnvironment;

        public FileUpload(IWebHostEnvironment webHostEnvironment)
        {
            _webHostEnvironment = webHostEnvironment;
        }

        public bool DeleteFile(string filePath)
        {
            if (File.Exists(_webHostEnvironment.WebRootPath+filePath))
            {
                File.Delete(_webHostEnvironment.WebRootPath+filePath);
                return true;
            }
            return false;
        }

        public Task<string> UploadFile(IBrowserFile file) => UploadFile(file, "product");

        public async Task<string> UploadFile(IBrowserFile file, string subFolder, long maxAllowedSize = 512000)
        {
            FileInfo fileInfo = new(file.Name);
            var fileName = Guid.NewGuid().ToString()+fileInfo.Extension;
            var folderDirectory = $"{_webHostEnvironment.WebRootPath}\\images\\{subFolder}";
            if (!Directory.Exists(folderDirectory))
            {
                Directory.CreateDirectory(folderDirectory);
            }
            var filePath = Path.Combine(folderDirectory, fileName);

            await using FileStream fs = new FileStream(filePath, FileMode.Create);
            await file.OpenReadStream(maxAllowedSize).CopyToAsync(fs);

            var fullPath = $"/images/{subFolder}/{fileName}";
            return fullPath;

        }
    }
}
