using Microsoft.AspNetCore.Http;//formfile

namespace ECommerce.Core.Repos
{
    public interface IImageRepo
    {
        Task<List<string>> SaveProductImagesAsync(int productId, List<IFormFile> images);
        Task<bool> DeleteImageAsync(string imageUrl);
    }
}
