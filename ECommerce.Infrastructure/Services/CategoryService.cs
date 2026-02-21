using ECommerce.Core.Entities;
using ECommerce.Core.Repos;
using ECommerce.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;
namespace ECommerce.Infrastructure.Services
{
    public class CategoryService : ICategoryRepo
    {
        private AppDbContext _context;
        public CategoryService(AppDbContext _context)
        {
            this._context = _context;
        }
        public async Task<Category> CreateCategoryAsync(Category category)
        {
            await _context.Categories.AddAsync(category);
            await _context.SaveChangesAsync();
            return category;
        }
        public async Task<bool> DeleteCategoryAsync(int id)
        {
            Category category = await GetCategoryByIdAsync(id);
            if (category != null)
            {
                _context.Categories.Remove(category);
                await _context.SaveChangesAsync();
                return true;
            }
            return false;
        }
        public async Task<List<Category>> GetAllCategoriesAsync()=> await _context.Categories.ToListAsync();

        public async Task<Category> GetCategoryByIdAsync(int id)
        {
            return await _context.Categories.Include(x=>x.Products).FirstOrDefaultAsync(x => x.Id == id);
        }
        public async Task<bool> UpdateCategoryAsync(Category category)
        {
            if (category == null)
                return false;

            Category categoryInDB = await _context.Categories.FindAsync(category.Id);
            if (categoryInDB == null)
                return false;

            categoryInDB.Description = category.Description;
            categoryInDB.Name = category.Name;
            await _context.SaveChangesAsync();
            return true;
        }
    }
}

