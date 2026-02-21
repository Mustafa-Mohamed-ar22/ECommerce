using AutoMapper;
using ECommerce.Core.Entities;
using ECommerce.Core.Repos;
using ECommerce.MVC.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.MVC.Controllers
{
    [Authorize]
    public class WishlistController : Controller
    {
        private readonly IWishlistRepo wishlistService;
        private readonly ICartRepo cartService;
        private readonly IMapper mapper;
        private readonly ILogger<WishlistController> logger;
        private readonly UserManager<ApplicationUser> userManager;

        public WishlistController(
            IWishlistRepo wishlistService,
            ICartRepo cartService,
            IMapper mapper,
            ILogger<WishlistController> logger,
            UserManager<ApplicationUser> userManager)
        {
            this.wishlistService = wishlistService;
            this.cartService = cartService;
            this.mapper = mapper;
            this.logger = logger;
            this.userManager = userManager;
        }

        private async Task<string> GetCurrentUserIdAsync()
        {
            var user = await userManager.GetUserAsync(User);
            return user?.Id ?? throw new UnauthorizedAccessException("User not logged in");
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            try
            {
                var userId = await GetCurrentUserIdAsync();
                var wishlist = await wishlistService.GetUserWishlistAsync(userId);

                if (wishlist == null || !wishlist.WishlistItems.Any())
                {
                    ViewBag.EmptyWishlist = true;
                    return View(new WishlistVM());
                }

                var wishlistVM = new WishlistVM
                {
                    Id = wishlist.Id,
                    UserId = wishlist.UserId,
                    Items = wishlist.WishlistItems.Select(wi => new WishlistItemVM
                    {
                        Id = wi.Id,
                        ProductId = wi.Product.Id,
                        ProductName = wi.Product.Name,
                        ProductImage = wi.Product.Images.FirstOrDefault()?.ImageURL ?? "/images/no-image.png",
                        Price = wi.Product.Price,
                        Discount = wi.Product.Discount,
                        StockQuantity = wi.Product.StockQuantity,
                        AddedAt = wi.AddedAt,
                        CategoryName = wi.Product.Category.Name
                    }).OrderByDescending(x => x.AddedAt).ToList()
                };

                return View(wishlistVM);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error loading wishlist");
                TempData["Error"] = "Error loading wishlist. Please try again.";
                return View(new WishlistVM());
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddItem(int productId, string? returnUrl = null)
        {
            try
            {
                var userId = await GetCurrentUserIdAsync();
                var success = await wishlistService.AddItemToWishlistAsync(userId, productId);

                if (success)
                {
                    TempData["Success"] = "Product added to wishlist";
                }
                else
                {
                    TempData["Error"] = "Failed to add product to wishlist";
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error adding item to wishlist");
                TempData["Error"] = "Error adding item to wishlist. Please try again.";
            }

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }

            return RedirectToAction("Details", "Products", new { id = productId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RemoveItem(int productId)
        {
            try
            {
                var userId = await GetCurrentUserIdAsync();
                var success = await wishlistService.RemoveItemFromWishlistAsync(userId, productId);

                if (success)
                {
                    TempData["Success"] = "Item removed from wishlist";
                }
                else
                {
                    TempData["Error"] = "Item not found in wishlist";
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error removing item from wishlist");
                TempData["Error"] = "Error removing item. Please try again.";
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Clear()
        {
            try
            {
                var userId = await GetCurrentUserIdAsync();
                var success = await wishlistService.ClearWishlistAsync(userId);

                if (success)
                {
                    TempData["Success"] = "Wishlist cleared successfully";
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error clearing wishlist");
                TempData["Error"] = "Error clearing wishlist. Please try again.";
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MoveToCart(int productId)
        {
            try
            {
                var userId = await GetCurrentUserIdAsync();

                // Remove from wishlist
                var removed = await wishlistService.RemoveItemFromWishlistAsync(userId, productId);

                if (removed)
                {
                    // Add to cart
                    var added = await cartService.AddItemToCartAsync(userId, productId, 1);

                    if (added)
                    {
                        TempData["Success"] = "Product moved to cart";
                        return RedirectToAction("Index", "Cart");
                    }
                    else
                    {
                        // add to wishlist if cart add failed
                        await wishlistService.AddItemToWishlistAsync(userId, productId);
                        TempData["Error"] = "Failed to add to cart. Product may be out of stock.";
                    }
                }
                else
                {
                    TempData["Error"] = "Item not found in wishlist";
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error moving item to cart");
                TempData["Error"] = "Error moving item to cart. Please try again.";
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddAllToCart()
        {
            try
            {
                var userId = await GetCurrentUserIdAsync();
                var wishlist = await wishlistService.GetUserWishlistAsync(userId);

                if (wishlist == null || !wishlist.WishlistItems.Any())
                {
                    TempData["Error"] = "Your wishlist is empty";
                    return RedirectToAction(nameof(Index));
                }

                int successCount = 0;
                int failCount = 0;

                foreach (var item in wishlist.WishlistItems.ToList())
                {
                    var added = await cartService.AddItemToCartAsync(userId, item.ProductId, 1);
                    if (added)
                    {
                        await wishlistService.RemoveItemFromWishlistAsync(userId, item.ProductId);
                        successCount++;
                    }
                    else
                    {
                        failCount++;
                    }
                }

                if (successCount > 0)
                {
                    TempData["Success"] = $"{successCount} item(s) moved to cart";
                    if (failCount > 0)
                    {
                        TempData["Warning"] = $"{failCount} item(s) could not be added (out of stock)";
                    }
                }
                else
                {
                    TempData["Error"] = "No items could be added to cart";
                }

                return RedirectToAction("Index", "Cart");
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error adding all items to cart");
                TempData["Error"] = "Error adding items to cart. Please try again.";
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetCount()
        {
            try
            {
                var userId = await GetCurrentUserIdAsync();
                var count = await wishlistService.GetWishlistItemCountAsync(userId);
                return Json(new { count });
            }
            catch
            {
                return Json(new { count = 0 });
            }
        }

        [HttpGet]
        public async Task<IActionResult> IsInWishlist(int productId)
        {
            try
            {
                var userId = await GetCurrentUserIdAsync();
                var isInWishlist = await wishlistService.IsProductInWishlistAsync(userId, productId);
                return Json(new { isInWishlist });
            }
            catch
            {
                return Json(new { isInWishlist = false });
            }
        }
    }
}
