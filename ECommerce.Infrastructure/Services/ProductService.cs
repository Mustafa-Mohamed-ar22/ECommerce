using ECommerce.Core.Entities;
using ECommerce.Core.Repos;
using ECommerce.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;
using System.Linq;
namespace ECommerce.Infrastructure.Services
{
    public class ProductService : IProductRepo
    {
        private AppDbContext _context;

        public ProductService(AppDbContext _context)
        {
            this._context = _context;
        }
        public async Task<Product> CreateProductAsync(Product product)
        {
            await _context.Products.AddAsync(product);
            await _context.SaveChangesAsync();
            return product;
        }
        public async Task<bool> DeleteProductAsync(int id)
        {
            Product product = await GetProductByIdAsync(id);
            if (product != null)
            {
                _context.Products.Remove(product);
                await _context.SaveChangesAsync();
                return true;
            }
            return false;
        }
        public async Task<List<Product>> GetAllProductsAsync() => await _context.Products.ToListAsync();

        public async Task<Product> GetProductByIdAsync(int id)
        {
            return await _context.Products.FirstOrDefaultAsync(x => x.Id == id);
        }
        public async Task<bool> UpdateProductAsync(Product product)
        {
            if (product == null)
                return false;

            Product productInDB = await GetProductByIdAsync(product.Id);
            if (productInDB == null)
                return false;

            productInDB.Description = product.Description;
            productInDB.Name = product.Name;
            productInDB.Price = product.Price;
            productInDB.Discount = product.Discount;
            productInDB.CategoryId = product.CategoryId;
            productInDB.StockQuantity = product.StockQuantity;
            await _context.SaveChangesAsync();
            return true;
        }
        public async Task<bool> DeleteCaregoryProducts(int categoryId)
        {
            if (categoryId == 0) return false;

            var products = await _context.Products.Where(x => x.CategoryId == categoryId).ToListAsync();
            if (!products.Any()) return true;
            _context.Products.RemoveRange(products);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<Product> GetProductWithImagesAsync(int id)
        {
            return await _context.Products.Include(p => p.Category).Include(p => p.Images).FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<List<Product>> GetAllProductsWithDetailsAsync()
        {
            return await _context.Products
                .Include(x => x.Category)
                .Include(x => x.Images)
                .ToListAsync();
        }
        public async Task AddProductImagesAsync(int productId, List<string> imageUrls)
        {
            foreach (var imageUrl in imageUrls)
            {
                await _context.ProductImages.AddAsync(new ProductImages
                {
                    ProductId = productId,
                    ImageURL = imageUrl
                });
            }
            await _context.SaveChangesAsync();
        }

        public async Task<bool> DeleteProductImageAsync(int imageId)
        {
            var image = await _context.ProductImages.FindAsync(imageId);
            if (image == null) return false;

            _context.ProductImages.Remove(image);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}

