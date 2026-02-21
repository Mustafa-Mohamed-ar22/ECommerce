using ECommerce.Core.Repos;
using ECommerce.MVC.ViewModels;

namespace ECommerce.MVC.Extensions
{
    public static class GuestCartExtensions
    {
        // Convert Infrastructure tuple data to MVC ViewModels
        public static GuestCart ToGuestCartViewModel(this IGuestCartRepo service)
        {
            var items = service.GetGuestCartItems();

            return new GuestCart
            {
                Items = items.Select(i => new GuestCartItem
                {
                    ProductId = i.ProductId,
                    Quantity = i.Quantity,
                    UnitPrice = i.UnitPrice
                }).ToList()
            };
        }
    }
}
