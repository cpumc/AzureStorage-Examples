namespace AzureStorage.Services
{
    public interface IBlobStorage
    {
        string UploadBlob(IFormFile formfile, string ImageName);
        string GetBlobImageName(string ImageName);
    }
}
