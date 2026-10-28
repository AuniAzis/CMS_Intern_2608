using Azure.Core;
using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using Azure.Storage.Sas;
using CMS_Business.Repository.IRepository;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Stripe;
using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO.Pipes;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS_Business.Repository
{
    public class FileUploadRepository : IFileUploadRepository
    {
        private readonly string azureConnectionString;
        private readonly string accountName;
        private readonly string accountKey;

        public FileUploadRepository(IConfiguration configuration)
        {
            azureConnectionString = configuration.GetConnectionString("AzureConnectionString");
            accountName = "vacms";
            accountKey = "C+9aoWsuxQrNK2qjqjMFzBxty3kCreV5y4SGX5EVrX85TmetI2VbSLoDxvQpWf9T3USPzo0fzwEr+AStKmjs1w==";
        }

        public async Task<string> Download(string filename)
        {

            //var container = new BlobContainerClient(azureConnectionString, "vacmsdb");

            //BlobClient blobClient = container.GetBlobClient(filename);

            //var response = await blobClient.DownloadAsync();
            //Console.WriteLine(response);
            //return filename;

            throw new NotImplementedException();
        }

        public async Task DownloadTest()
        {
            //BlobClient blob = new BlobClient(azureConnectionString, "vacmsdb", "Export.pdf");
            //using(var stream = new MemoryStream())
            //{
            //    await blob.OpenReadAsync();
            //    //await blob.DownloadToAsync(stream);
            //    stream.Position = 0;
            //    var contentType = (await blob.GetPropertiesAsync()).Value.ContentType;
            //    //return File(stream.ToArray(), contentType, blob.Name);
            //}
        }

        public byte[] Show(string filename)
        {
            var sasBuilder = new BlobSasBuilder()
            {
                BlobContainerName = "vacmsdb",
                BlobName = filename,
                ExpiresOn = DateTime.UtcNow.AddMinutes(10),
            };

            sasBuilder.SetPermissions(BlobAccountSasPermissions.Read);
            var sasToken = sasBuilder.ToSasQueryParameters(new Azure.Storage.StorageSharedKeyCredential(accountName, accountKey)).ToString();

            string Url = "https://vacms.blob.core.windows.net/vacmsdb/" + filename;
            var PdfURL = Url + "?" + sasToken;

            System.Net.WebClient webClient = new System.Net.WebClient();

            
            byte[] byteArray = webClient.DownloadData(PdfURL);

            //throw new NotImplementedException();

            return byteArray;
        }

        public string ShowUrl(string filename)
        {
            var sasBuilder = new BlobSasBuilder()
            {
                BlobContainerName = "vacmsdb",
                BlobName = filename,
                ExpiresOn = DateTime.UtcNow.AddMinutes(10),
            };

            sasBuilder.SetPermissions(BlobAccountSasPermissions.Read);
            var sasToken = sasBuilder.ToSasQueryParameters(new Azure.Storage.StorageSharedKeyCredential(accountName, accountKey)).ToString();

            string Url = "https://vacms.blob.core.windows.net/vacmsdb/" + filename;
            var PdfURL = Url + "?" + sasToken;

            //System.Net.WebClient webClient = new System.Net.WebClient();


            //byte[] byteArray = webClient.DownloadData(PdfURL);

            //throw new NotImplementedException();

            return PdfURL;
        }

        public async Task<string> Upload(IBrowserFile filename)
        {

            FileInfo fileInfo = new(filename.Name);

            var name = fileInfo.Name;

            var container = new BlobContainerClient(azureConnectionString, "vacmsdb");

            BlobClient blobClient = container.GetBlobClient(name);

            //await using FileStream fs = new FileStream(name,FileMode.Create);
            var maxAllowedSize = 5 * 1024 * 1024; // 5 MB
            using (var fileStream = filename.OpenReadStream(maxAllowedSize))
            {
                await blobClient.UploadAsync(fileStream, overwrite: true);
            }
            // Set content type after upload
            await blobClient.SetHttpHeadersAsync(new BlobHttpHeaders { ContentType = filename.ContentType });
            return name;           
        }

        public async Task<string> Upload(IBrowserFile file, string customFileName)
        {
            var container = new BlobContainerClient(azureConnectionString, "vacmsdb");

            BlobClient blobClient = container.GetBlobClient(customFileName);

            var maxAllowedSize = 5 * 1024 * 1024; // 5 MB
            using (var fileStream = file.OpenReadStream(maxAllowedSize))
            {
                await blobClient.UploadAsync(fileStream, overwrite: true);
            }
            await blobClient.SetHttpHeadersAsync(new BlobHttpHeaders { ContentType = file.ContentType });
            return customFileName;
        }

        // The blob name must be unique (uploads overwrite); downloadFileName is only the name the file opens and saves as.
        public async Task<string> Upload(IBrowserFile file, string customFileName, string downloadFileName)
        {
            var container = new BlobContainerClient(azureConnectionString, "vacmsdb");

            BlobClient blobClient = container.GetBlobClient(customFileName);

            var maxAllowedSize = 5 * 1024 * 1024; // 5 MB
            using (var fileStream = file.OpenReadStream(maxAllowedSize))
            {
                await blobClient.UploadAsync(fileStream, overwrite: true);
            }
            var safeName = downloadFileName.Replace("\"", "");
            await blobClient.SetHttpHeadersAsync(new BlobHttpHeaders
            {
                ContentType = file.ContentType,
                ContentDisposition = $"inline; filename=\"{safeName}\""
            });
            return customFileName;
        }

        // A file made in code, such as an attendance letter PDF. As above: the blob name must be unique (uploads overwrite),
        // and downloadFileName is only the name the file opens and saves as.
        public async Task<string> Upload(byte[] content, string contentType, string blobName, string downloadFileName)
        {
            var container = new BlobContainerClient(azureConnectionString, "vacmsdb");

            BlobClient blobClient = container.GetBlobClient(blobName);

            using (var stream = new MemoryStream(content))
            {
                await blobClient.UploadAsync(stream, overwrite: true);
            }
            var safeName = downloadFileName.Replace("\"", "");
            await blobClient.SetHttpHeadersAsync(new BlobHttpHeaders
            {
                ContentType = contentType,
                ContentDisposition = $"inline; filename=\"{safeName}\""
            });
            return blobName;
        }
    }
}
