using AutoMapper;
using ECommerce.Core.Entities;
using ECommerce.Core.Repos;
using ECommerce.MVC.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
namespace ECommerce.MVC.Controllers
{
	public class CartController : Controller
	{
        private readonly ICartRepo cartService;
        private readonly IGuestCartRepo guestCartService;
        private readonly IProductRepo productService;
        private readonly IMapper mapper;
        private readonly ILogger<CartController> logger;
        private readonly UserManager<ApplicationUser> userManager;

        public CartController(
            ICartRepo cartService,
            IGuestCartRepo guestCartService,
            IProductRepo productService,
            IMapper mapper,
            ILogger<CartController> logger,
            UserManager<ApplicationUser> userManager)
        {
            this.cartService = cartService;
            this.guestCartService = guestCartService;
            this.productService = productService;
            this.mapper = mapper;
            this.logger = logger;
            this.userManager = userManager;
        }

        private bool IsUserAuthenticated() => User.Identity?.IsAuthenticated ?? false;

        private async Task<string?> GetCurrentUserIdAsync()
        {
            if (!IsUserAuthenticated())
                return null;

            var user = await userManager.GetUserAsync(User);
            return user?.Id;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            try
            {
                CartVM cartVM;

                if (IsUserAuthenticated())
                {
                    var userId = await GetCurrentUserIdAsync();
                    var cart = await cartService.GetUserCartAsync(userId!);

                    if (cart == null || !cart.CartItems.Any())
                    {
                        ViewBag.EmptyCart = true;
                        return View(new CartVM());
                    }

                    cartVM = mapper.Map<CartVM>(cart);
                }
                else
                {
                    // gust and build view model
                    var guestItems = guestCartService.GetGuestCartItems();

                    if (!guestItems.Any())
                    {
                        ViewBag.EmptyCart = true;
                        return View(new CartVM());
                    }

                    cartVM = await BuildGuestCartViewModelAsync(guestItems);
                }

                return View(cartVM);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error loading cart");
                TempData["Error"] = "Error loading cart. Please try again.";
                return View(new CartVM());
            }
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddItem(AddToCartVM model)
        {
            if (!ModelState.IsValid)
            {
                TempData["Error"] = "Invalid request";
                return RedirectToAction("Details", "Product", new { id = model.ProductId });
            }

            try
            {
                // Get product to validate and get price
                var product = await productService.GetProductByIdAsync(model.ProductId);
                if (product == null)
                {
                    TempData["Error"] = "Product not found";
                    return RedirectToAction("Index", "Product");
                }

                if (product.StockQuantity < model.Quantity)
                {
                    TempData["Error"] = "Insufficient stock";
                    return RedirectToAction("Details", "Product", new { id = model.ProductId });
                }

                bool success;

                if (IsUserAuthenticated())
                {
                    // Authenticated user - save to database
                    var userId = await GetCurrentUserIdAsync();
                    success = await cartService.AddItemToCartAsync(userId!, model.ProductId, model.Quantity);
                }
                else
                {
                    // Guest user - save to session
                    success = guestCartService.AddItemToGuestCart(model.ProductId, model.Quantity, product.Price);
                }

                if (success)
                {
                    TempData["Success"] = "Product added to cart successfully";
                }
                else
                {
                    TempData["Error"] = "Failed to add product to cart";
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error adding item to cart");
                TempData["Error"] = "Error adding item to cart. Please try again.";
            }

            return RedirectToAction("Details", "Product", new { id = model.ProductId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateQuantity(UpdateCartItemVM model)
        {
            if (!ModelState.IsValid)
            {
                return Json(new { success = false, message = "Invalid request" });
            }

            try
            {
                bool success;
                CartVM cartVM;

                if (IsUserAuthenticated())
                {
                    // Authenticated user
                    success = await cartService.UpdateCartItemQuantityAsync(model.CartItemId, model.Quantity);

                    if (success)
                    {
                        var userId = await GetCurrentUserIdAsync();
                        var cart = await cartService.GetUserCartAsync(userId!);
                        cartVM = mapper.Map<CartVM>(cart);
                    }
                    else
                    {
                        return Json(new { success = false, message = "Insufficient stock or item not found" });
                    }
                }
                else
                {
                    return Json(new { success = false, message = "Please use product ID for guest cart" });
                }

                return Json(new
                {
                    success = true,
                    message = "Quantity updated",
                    subTotal = cartVM.SubTotal.ToString("N2"),
                    totalItems = cartVM.TotalItems
                });
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error updating cart item");
                return Json(new { success = false, message = "Error updating quantity" });
            }
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateQuantityGuest(int productId, int quantity)
        {
            try
            {
                if (!IsUserAuthenticated())
                {
                    var success = guestCartService.UpdateGuestCartItemQuantity(productId, quantity);

                    if (success)
                    {
                        var guestItems = guestCartService.GetGuestCartItems();
                        var cartVM = await BuildGuestCartViewModelAsync(guestItems);

                        return Json(new
                        {
                            success = true,
                            message = "Quantity updated",
                            subTotal = cartVM.SubTotal.ToString("N2"),
                            totalItems = cartVM.TotalItems
                        });
                    }
                }

                return Json(new { success = false, message = "Failed to update quantity" });
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error updating guest cart");
                return Json(new { success = false, message = "Error updating quantity" });
            }
        }
        private async Task<CartVM> BuildGuestCartViewModelAsync(
            List<(int ProductId, int Quantity, decimal UnitPrice)> guestItems)
        {
            var cartVM = new CartVM
            {
                Id = 0,
                UserId = "Guest",
                CartItems = new List<CartItemVM>()
            };

            foreach (var (productId, quantity, unitPrice) in guestItems)
            {
                var product = await productService.GetProductWithImagesAsync(productId);
                if (product == null)
                    continue;

                cartVM.CartItems.Add(new CartItemVM
                {
                    Id = 0,
                    ProductId = product.Id,
                    ProductName = product.Name,
                    ProductImage = product.Images.FirstOrDefault()?.ImageURL ?? "/images/no-image.png",
                    UnitPrice = unitPrice,
                    Quantity = quantity,
                    StockAvailable = product.StockQuantity
                });
            }

            return cartVM;
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RemoveItem(int? cartItemId, int? productId)
        {
            try
            {
                bool success;

                if (IsUserAuthenticated() && cartItemId.HasValue)
                {
                    // Authenticated user
                    success = await cartService.RemoveCartItemAsync(cartItemId.Value);
                }
                else if (!IsUserAuthenticated() && productId.HasValue)
                {
                    // Guest user
                    success = guestCartService.RemoveItemFromGuestCart(productId.Value);
                }
                else
                {
                    TempData["Error"] = "Invalid request";
                    return RedirectToAction(nameof(Index));
                }

                if (success)
                {
                    TempData["Success"] = "Item removed from cart";
                }
                else
                {
                    TempData["Error"] = "Item not found";
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error removing cart item");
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
                if (IsUserAuthenticated())
                {
                    var userId = await GetCurrentUserIdAsync();
                    await cartService.ClearCartAsync(userId!);
                }
                else
                {
                    guestCartService.ClearGuestCart();
                }

                TempData["Success"] = "Cart cleared successfully";
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error clearing cart");
                TempData["Error"] = "Error clearing cart. Please try again.";
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> GetCount()
        {
            try
            {
                int count;

                if (IsUserAuthenticated())
                {
                    var userId = await GetCurrentUserIdAsync();
                    count = await cartService.GetCartItemCountAsync(userId!);
                }
                else
                {
                    count = guestCartService.GetGuestCartItemCount();
                }

                return Json(new { count });
            }
            catch
            {
                return Json(new { count = 0 });
            }
        }
    }
}
