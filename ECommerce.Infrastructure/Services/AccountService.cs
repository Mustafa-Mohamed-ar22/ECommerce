using ECommerce.Core.Repos;
using Microsoft.Extensions.Logging;
namespace ECommerce.Infrastructure.Services
{

    public class AccountService : IAccountRepo
    {
        private readonly ICartRepo _cartService;
        private readonly IGuestCartRepo _guestCartService;
        private readonly ILogger<AccountService> _logger;

        public AccountService(
            ICartRepo cartService,
            IGuestCartRepo guestCartService,
            ILogger<AccountService> logger)
        {
            _cartService = cartService;
            _guestCartService = guestCartService;
            _logger = logger;
        }

        public async Task MergeGuestCartOnLoginAsync(string userId)
        {
            try
            {
                var guestItems = _guestCartService.GetGuestCartItems();

                if (guestItems.Any())
                {
                    _logger.LogInformation("Merging {Count} guest cart items for user {UserId}",
                        guestItems.Count, userId);

                    var itemsToMerge = guestItems
                        .Select(item => (item.ProductId, item.Quantity))
                        .ToList();

                    await _cartService.MergeGuestCartItemsAsync(itemsToMerge, userId);
                    _guestCartService.ClearGuestCart();

                    _logger.LogInformation("Successfully merged guest cart for user {UserId}", userId);
                }
                else
                {
                    _logger.LogInformation("No guest cart items to merge for user {UserId}", userId);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error merging guest cart for user {UserId}", userId);
                throw;
            }
        }
    }
}

