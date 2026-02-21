using ECommerce.Core.Entities;

namespace ECommerce.Core.Repos
{
    public interface IWishlistRepo
    {
        Task<Wishlist?> GetUserWishlistAsync(string userId);
        Task<Wishlist> CreateWishlistForUserAsync(string userId);
        Task<bool> AddItemToWishlistAsync(string userId, int productId);
        Task<bool> RemoveItemFromWishlistAsync(string userId, int productId);
        Task<bool> ClearWishlistAsync(string userId);
        Task<bool> IsProductInWishlistAsync(string userId, int productId);
        Task<int> GetWishlistItemCountAsync(string userId);
        Task<bool> MoveToCartAsync(string userId, int productId);
    }
}