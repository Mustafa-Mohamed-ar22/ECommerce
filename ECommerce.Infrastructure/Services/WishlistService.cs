using ECommerce.Core.Entities;
using ECommerce.Core.Repos;
using ECommerce.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;
namespace ECommerce.Infrastructure.Services
{
    public class WishlistService : IWishlistRepo
    {
        private readonly AppDbContext _context;

        public WishlistService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Wishlist?> GetUserWishlistAsync(string userId)
        {
            return await _context.Wishlists
                .Include(w => w.WishlistItems)
                    .ThenInclude(wi => wi.Product)
                        .ThenInclude(p => p.Images)
                .Include(w => w.WishlistItems)
                    .ThenInclude(wi => wi.Product)
                        .ThenInclude(p => p.Category)
                .FirstOrDefaultAsync(w => w.UserId == userId);
        }

        public async Task<Wishlist> CreateWishlistForUserAsync(string userId)
        {
            var wishlist = new Wishlist
            {
                UserId = userId,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            await _context.Wishlists.AddAsync(wishlist);
            await _context.SaveChangesAsync();
            return wishlist;
        }

        public async Task<bool> AddItemToWishlistAsync(string userId, int productId)
        {
            // Get or create wishlist
            var wishlist = await GetUserWishlistAsync(userId);
            if (wishlist == null)
            {
                wishlist = await CreateWishlistForUserAsync(userId);
            }

            // Check if product exists
            var product = await _context.Products.FindAsync(productId);
            if (product == null)
                return false;

            // Check if already in wishlist
            var existingItem = wishlist.WishlistItems.FirstOrDefault(wi => wi.ProductId == productId);
            if (existingItem != null)
                return true; // Already in wishlist

            // Add to wishlist
            wishlist.WishlistItems.Add(new WishlistItem
            {
                ProductId = productId,
                WishlistId = wishlist.Id,
                AddedAt = DateTime.UtcNow
            });

            wishlist.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> RemoveItemFromWishlistAsync(string userId, int productId)
        {
            var wishlist = await GetUserWishlistAsync(userId);
            if (wishlist == null)
                return false;

            var item = wishlist.WishlistItems.FirstOrDefault(wi => wi.ProductId == productId);
            if (item == null)
                return false;

            _context.WishlistItems.Remove(item);
            wishlist.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ClearWishlistAsync(string userId)
        {
            var wishlist = await GetUserWishlistAsync(userId);
            if (wishlist == null)
                return false;

            _context.WishlistItems.RemoveRange(wishlist.WishlistItems);
            wishlist.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> IsProductInWishlistAsync(string userId, int productId)
        {
            return await _context.WishlistItems
                .AnyAsync(wi => wi.Wishlist.UserId == userId && wi.ProductId == productId);
        }

        public async Task<int> GetWishlistItemCountAsync(string userId)
        {
            var wishlist = await _context.Wishlists
                .Include(w => w.WishlistItems)
                .FirstOrDefaultAsync(w => w.UserId == userId);

            return wishlist?.WishlistItems.Count ?? 0;
        }

        public async Task<bool> MoveToCartAsync(string userId, int productId)
        {
            // Remove from wishlist
            var removed = await RemoveItemFromWishlistAsync(userId, productId);
            if (!removed)
                return false;

            // Add to cart (assume ICartRepo is injected)
            // You'll need to inject ICartRepo for this
            // For now, return true - implement in controller
            return true;
        }
    }
}
