using Azure.Storage.Blobs;

namespace RaceDay.API.Services
{
    // Service to handle uploading files to Azure Blob Storage
    public class BlobStorageService
    {
        private readonly string _connectionString;
        private readonly string _containerName = "event-banners";

        public BlobStorageService(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("AzureBlobStorage")
                ?? throw new InvalidOperationException("AzureBlobStorage connection string is not configured.");
        }

        // Upload an image file to Azure Blob Storage and return its public URL
        public async Task<string> UploadBlobAsync(IFormFile file)
        {
            var blobServiceClient = new BlobServiceClient(_connectionString);
            var containerClient = blobServiceClient.GetBlobContainerClient(_containerName);

            // Ensure the container exists
            await containerClient.CreateIfNotExistsAsync();

            // Generate a unique file name to prevent overwriting
            var fileName = $"{Guid.NewGuid()}_{file.FileName}";
            var blobClient = containerClient.GetBlobClient(fileName);

            // Open the uploaded file stream and upload to Azure
            using var stream = file.OpenReadStream();
            await blobClient.UploadAsync(stream, true);

            // Return the secure public URI of the uploaded blob image
            return blobClient.Uri.ToString();
        }
    }
}

//Reference List:

//Microsoft, (2026). Get started with Azure Blob Storage and .NET. Microsoft Learn.
//[Online].Available at: https://learn.microsoft.com/en-us/azure/storage/blobs/storage-quickstart-blobs-dotnet [Accessed 30 October 2026]