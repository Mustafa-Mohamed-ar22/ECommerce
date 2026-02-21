using ECommerce.Core.Entities;

namespace ECommerce.Core.Repos
{
    public interface IProductRepo
    {
        public Task<List<Product>> GetAllProductsAsync();
        public Task<Product> GetProductByIdAsync(int id);
        public Task<bool> UpdateProductAsync(Product product);
        public Task<bool> DeleteProductAsync(int id);
        public Task<Product> CreateProductAsync(Product product);
        public Task<bool> DeleteCaregoryProducts(int categoryId);

        public Task<Product> GetProductWithImagesAsync(int id);
        public Task<List<Product>> GetAllProductsWithDetailsAsync();
        public Task AddProductImagesAsync(int productId, List<string> imageUrls);
        public Task<bool> DeleteProductImageAsync(int imageId);
    }

}
