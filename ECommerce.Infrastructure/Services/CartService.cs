using ECommerce.Core.Entities;
using ECommerce.Core.Repos;
using ECommerce.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Infrastructure.Services
{
	public class CartService : ICartRepo
	{
		private readonly AppDbContext _context;

		public CartService(AppDbContext context)
        {
			_context = context;
		}
		public async Task<Cart?> GetUserCartAsync(string userId)
		{
			return await _context.Carts
				.Include(c => c.CartItems)
					.ThenInclude(ci => ci.Product)
						.ThenInclude(p => p.Images)
				.FirstOrDefaultAsync(c => c.UserId == userId);
		}

		public async Task<Cart> CreateCartForUserAsync(string userId)
		{
			var cart = new Cart
			{
				UserId = userId,
				CreatedAt = DateTime.UtcNow,
				UpdatedAt = DateTime.UtcNow
			};

			await _context.Carts.AddAsync(cart);
			await _context.SaveChangesAsync();
			return cart;
		}

		public async Task<CartItem?> GetCartItemAsync(int cartItemId)
		{
			return await _context.CartItems
				.Include(ci => ci.Product)
				.FirstOrDefaultAsync(ci => ci.Id == cartItemId);
		}

		public async Task<bool> AddItemToCartAsync(string userId, int productId, int quantity)
		{
			var cart = await GetUserCartAsync(userId);
			if (cart == null)
			{
				cart = await CreateCartForUserAsync(userId);
			}

			var product = await _context.Products.FindAsync(productId);
			if (product == null || product.StockQuantity < quantity)
				return false;

			var existingItem = cart.CartItems.FirstOrDefault(ci => ci.ProductId == productId);

			if (existingItem != null)
			{
				existingItem.Quantity += quantity;

				if (existingItem.Quantity > product.StockQuantity)
					return false;
			}
			else
			{
				cart.CartItems.Add(new CartItem
				{
					ProductId = productId,
					Quantity = quantity,
					UnitPrice = product.Price,
					CartId = cart.Id
				});
			}

			cart.UpdatedAt = DateTime.UtcNow;
			await _context.SaveChangesAsync();
			return true;
		}

		public async Task<bool> UpdateCartItemQuantityAsync(int cartItemId, int quantity)
		{
			var cartItem = await GetCartItemAsync(cartItemId);
			if (cartItem == null)
				return false;

			if (quantity > cartItem.Product.StockQuantity)
				return false;

			cartItem.Quantity = quantity;

			var cart = await _context.Carts.FindAsync(cartItem.CartId);
			if (cart != null)
				cart.UpdatedAt = DateTime.UtcNow;

			await _context.SaveChangesAsync();
			return true;
		}

		public async Task<bool> RemoveCartItemAsync(int cartItemId)
		{
			var cartItem = await _context.CartItems.FindAsync(cartItemId);
			if (cartItem == null)
				return false;

			var cart = await _context.Carts.FindAsync(cartItem.CartId);

			_context.CartItems.Remove(cartItem);

			if (cart != null)
				cart.UpdatedAt = DateTime.UtcNow;

			await _context.SaveChangesAsync();
			return true;
		}

		public async Task<bool> ClearCartAsync(string userId)
		{
			var cart = await GetUserCartAsync(userId);
			if (cart == null)
				return false;

			_context.CartItems.RemoveRange(cart.CartItems);
			cart.UpdatedAt = DateTime.UtcNow;

			await _context.SaveChangesAsync();
			return true;
		}

		public async Task<int> GetCartItemCountAsync(string userId)
		{
			var cart = await _context.Carts
				.Include(c => c.CartItems)
				.FirstOrDefaultAsync(c => c.UserId == userId);

			return cart?.CartItems.Sum(ci => ci.Quantity) ?? 0;
		}

        public async Task<bool> MergeGuestCartItemsAsync(List<(int ProductId, int Quantity)> guestItems,string userId)
        {
            if (guestItems == null || !guestItems.Any())
                return true;

            // get user cart from db
            var userCart = await GetUserCartAsync(userId);
            if (userCart == null)
            {
                userCart = await CreateCartForUserAsync(userId);
            }

            foreach (var (productId, quantity) in guestItems)
            {
                // check if product exists and is available
                var product = await _context.Products.FindAsync(productId);
                if (product == null || product.StockQuantity < quantity)
                    continue;

                // check if item already in user cart
                var existingItem = userCart.CartItems.FirstOrDefault(ci => ci.ProductId == productId);

                if (existingItem != null)
                {
                    // merge quantities -- لحد الاستوك
                    var newQuantity = existingItem.Quantity + quantity;
                    existingItem.Quantity = Math.Min(newQuantity, product.StockQuantity);
                }
                else
                {
                    // add new item
                    userCart.CartItems.Add(new CartItem
                    {
                        ProductId = productId,
                        Quantity = Math.Min(quantity, product.StockQuantity),
                        UnitPrice = product.Price,
                        CartId = userCart.Id
                    });
                }
            }
            userCart.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
