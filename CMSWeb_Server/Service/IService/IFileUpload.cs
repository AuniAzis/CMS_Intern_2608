using Microsoft.AspNetCore.Components.Forms;

namespace CMSWeb_Server.Service.IService
{
    public interface IFileUpload
    {
        Task<string> UploadFile(IBrowserFile file);

        Task<string> UploadFile(IBrowserFile file, string subFolder, long maxAllowedSize = 512000);

        bool DeleteFile(string filePath);

    }
}
