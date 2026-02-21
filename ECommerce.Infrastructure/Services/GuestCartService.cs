using ECommerce.Core.Repos;
using Microsoft.AspNetCore.Http;
using System.Text;
using System.Text.Json;
namespace ECommerce.Infrastructure.Services
{
    public class GuestCartService : IGuestCartRepo
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private const string CartSessionKey = "GuestCart";

        public GuestCartService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        private ISession Session => _httpContextAccessor.HttpContext.Session;

        private class GuestCartData
        {
            public List<GuestCartItemData> Items { get; set; } = new();
            public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
            public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        }

        private class GuestCartItemData
        {
            public int ProductId { get; set; }
            public int Quantity { get; set; }
            public decimal UnitPrice { get; set; }
        }

        private GuestCartData GetCart()
        {
            var cartJson = Session.GetString(CartSessionKey);
            if (string.IsNullOrEmpty(cartJson))
            {
                return new GuestCartData();
            }

            return JsonSerializer.Deserialize<GuestCartData>(cartJson) ?? new GuestCartData();
        }

        private void SaveCart(GuestCartData cart)
        {
            cart.UpdatedAt = DateTime.UtcNow;
            var cartJson = JsonSerializer.Serialize(cart);
            Session.SetString(CartSessionKey, cartJson);
        }

        public List<(int ProductId, int Quantity, decimal UnitPrice)> GetGuestCartItems()
        {
            var cart = GetCart();
            return cart.Items.Select(i => (i.ProductId, i.Quantity, i.UnitPrice)).ToList();
        }
        public void SaveGuestCartItem(int productId, int quantity, decimal price)
        {
            var cart = GetCart();
            var existingItem = cart.Items.FirstOrDefault(i => i.ProductId == productId);

            if (existingItem != null)
            {
                existingItem.Quantity = quantity;
                existingItem.UnitPrice = price;
            }
            else
            {
                cart.Items.Add(new GuestCartItemData
                {
                    ProductId = productId,
                    Quantity = quantity,
                    UnitPrice = price
                });
            }
            SaveCart(cart);
        }

        public void ClearGuestCart()
        {
            Session.Remove(CartSessionKey);
        }

        public bool AddItemToGuestCart(int productId, int quantity, decimal price)
        {
            var cart = GetCart();
            var existingItem = cart.Items.FirstOrDefault(i => i.ProductId == productId);

            if (existingItem != null)
            {
                existingItem.Quantity += quantity;
            }
            else
            {
                cart.Items.Add(new GuestCartItemData
                {
                    ProductId = productId,
                    Quantity = quantity,
                    UnitPrice = price
                });
            }

            SaveCart(cart);
            return true;
        }

        public bool UpdateGuestCartItemQuantity(int productId, int quantity)
        {
            var cart = GetCart();
            var item = cart.Items.FirstOrDefault(i => i.ProductId == productId);

            if (item == null)
                return false;

            item.Quantity = quantity;
            SaveCart(cart);
            return true;
        }

        public bool RemoveItemFromGuestCart(int productId)
        {
            var cart = GetCart();
            var item = cart.Items.FirstOrDefault(i => i.ProductId == productId);

            if (item == null)
                return false;

            cart.Items.Remove(item);
            SaveCart(cart);
            return true;
        }

        public int GetGuestCartItemCount()
        {
            var cart = GetCart();
            return cart.Items.Sum(i => i.Quantity);
        }
    }
}
