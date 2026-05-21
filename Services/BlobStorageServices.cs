using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;

namespace CLDV6211POE.Services
{
    public class BlobStorageService
    {
        private readonly string _connectionString;
        private readonly string _containerName;
        private readonly IWebHostEnvironment _environment;

        public BlobStorageService(IConfiguration configuration,
            IWebHostEnvironment environment)
        {
            _connectionString = configuration
                .GetConnectionString("AzuriteConnection")!;
            _containerName = configuration["AzureStorage:ContainerName"]!;
            _environment = environment;
        }

        public async Task<string> UploadImageAsync(IFormFile file)
        {
            try
            {
                // Try Azurite first
                var containerClient = new BlobServiceClient(_connectionString)
                    .GetBlobContainerClient(_containerName);

                await containerClient.CreateIfNotExistsAsync(
                    PublicAccessType.Blob);

                var fileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
                var blobClient = containerClient.GetBlobClient(fileName);

                using var stream = file.OpenReadStream();
                await blobClient.UploadAsync(stream, new BlobHttpHeaders
                {
                    ContentType = file.ContentType
                });

                return blobClient.Uri.ToString();
            }
            catch
            {
                // Fallback: save to local wwwroot/uploads folder
                return await SaveLocallyAsync(file);
            }
        }

        private async Task<string> SaveLocallyAsync(IFormFile file)
        {
            var uploadsFolder = Path.Combine(
                _environment.WebRootPath, "uploads");

            if (!Directory.Exists(uploadsFolder))
                Directory.CreateDirectory(uploadsFolder);

            var fileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
            var filePath = Path.Combine(uploadsFolder, fileName);

            using var stream = new FileStream(filePath, FileMode.Create);
            await file.CopyToAsync(stream);

            return $"/uploads/{fileName}";
        }

        public async Task DeleteImageAsync(string imageUrl)
        {
            try
            {
                if (imageUrl.StartsWith("/uploads/"))
                {
                    // Delete local file
                    var filePath = Path.Combine(
                        _environment.WebRootPath,
                        imageUrl.TrimStart('/'));
                    if (File.Exists(filePath))
                        File.Delete(filePath);
                    return;
                }

                // Delete from Azurite
                var uri = new Uri(imageUrl);
                var fileName = Path.GetFileName(uri.LocalPath);
                var containerClient = new BlobServiceClient(_connectionString)
                    .GetBlobContainerClient(_containerName);
                var blobClient = containerClient.GetBlobClient(fileName);
                await blobClient.DeleteIfExistsAsync();
            }
            catch (Exception ex)
            {
                throw new Exception($"Image delete failed: {ex.Message}");
            }
        }
    }
}