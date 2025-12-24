using Azure.Storage.Blobs;
using Azure.Storage.Sas;
using System.Security.Authentication;

namespace AzureStorage.Services
{
    public class BlobServices : IBlobStorage
    {
        private readonly IConfiguration _configuration;
        private const string BlobStorageName = "attendiimage";
        public BlobServices(IConfiguration configuration)
        {
            _configuration = configuration;
        }


        public BlobContainerClient BlobContainer()
        {
            try
            {
                BlobContainerClient blobContainerClient = new BlobContainerClient(_configuration["StorageConnectionString"], BlobStorageName);
                blobContainerClient.CreateIfNotExists();
                return blobContainerClient;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public string UploadBlob(IFormFile formfile, string ImageName)
        {
            var blobName = $"{ImageName}{Path.GetExtension(formfile.FileName)}";
            var container = BlobContainer();
            MemoryStream ms = new MemoryStream();            
            formfile.CopyTo(ms);
            ms.Position = 0;
            container.UploadBlob(blobName, ms);
            return blobName;
        }

        public string GetBlobImageName(string ImageName)
        {
            var container = BlobContainer();
            var blob = container.GetBlobClient(ImageName);
            BlobSasBuilder builder = new BlobSasBuilder()
            {
                BlobContainerName = blob.BlobContainerName,
                BlobName = blob.Name,
                ExpiresOn = DateTime.UtcNow.AddMinutes(2),
                Protocol= SasProtocol.Https,
                Resource="b"
            };
            builder.SetPermissions(BlobAccountSasPermissions.Read);
            return blob.GenerateSasUri(builder).ToString();

        }
        
    }
}
