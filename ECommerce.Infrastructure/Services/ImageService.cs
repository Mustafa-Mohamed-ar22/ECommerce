using ECommerce.Core.Repos;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Hosting;
namespace ECommerce.Infrastructure.Services
{
    public class ImageService : IImageRepo
    {
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly ILogger<ImageService> _logger;
        private const string ProductImagesFolder = "images/products";
        private const long MaxFileSize = 5 * 1024 * 1024;
        private readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png", ".gif", ".webp" };

        public ImageService(IWebHostEnvironment webHostEnvironment, ILogger<ImageService> logger)
        {
            _webHostEnvironment = webHostEnvironment;
            _logger = logger;
        }

        public async Task<List<string>> SaveProductImagesAsync(int productId, List<IFormFile> images)
        {
            var imageUrls = new List<string>();
            var uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, ProductImagesFolder);
            Directory.CreateDirectory(uploadsFolder);

            for (int i = 0; i < images.Count; i++)
            {
                var image = images[i];

                var extension = Path.GetExtension(image.FileName).ToLowerInvariant();
                if (!AllowedExtensions.Contains(extension))
                    throw new InvalidOperationException($"Invalid file type: {extension}");

                if (image.Length > MaxFileSize)
                    throw new InvalidOperationException($"File too large: {image.Length} bytes");

                // Generate filename
                var timestamp = DateTime.Now.ToString("yyyyMMddHHmmss");
                var fileName = $"product-{productId}-{timestamp}-{i}{extension}";
                var filePath = Path.Combine(uploadsFolder, fileName);


                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    await image.CopyToAsync(fileStream);
                }

                imageUrls.Add($"/{ProductImagesFolder}/{fileName}");
            }
            return imageUrls;
        }

        public Task<bool> DeleteImageAsync(string imageUrl)
        {
            try
            {
                var fileName = Path.GetFileName(imageUrl);
                var filePath = Path.Combine(_webHostEnvironment.WebRootPath, ProductImagesFolder, fileName);

                if (File.Exists(filePath))
                {
                    File.Delete(filePath);
                    _logger.LogInformation("Deleted image: {ImageUrl}", imageUrl);
                    return Task.FromResult(true);
                }

                return Task.FromResult(false);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to delete image: {ImageUrl}", imageUrl);
                return Task.FromResult(false);
            }
        }
    }
}

