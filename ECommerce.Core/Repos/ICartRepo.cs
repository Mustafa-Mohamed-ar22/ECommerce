using ECommerce.Core.Entities;
namespace ECommerce.Core.Repos
{
    public interface ICartRepo
	{
		Task<Cart?> GetUserCartAsync(string userId);
		Task<Cart> CreateCartForUserAsync(string userId);
		Task<CartItem?> GetCartItemAsync(int cartItemId);
		Task<bool> AddItemToCartAsync(string userId, int productId, int quantity);
		Task<bool> UpdateCartItemQuantityAsync(int cartItemId, int quantity);
		Task<bool> RemoveCartItemAsync(int cartItemId);
		Task<bool> ClearCartAsync(string userId);
		Task<int> GetCartItemCountAsync(string userId);
        Task<bool> MergeGuestCartItemsAsync(List<(int ProductId, int Quantity)> guestItems, string userId);
    }

}