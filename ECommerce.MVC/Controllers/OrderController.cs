using AutoMapper;
using ECommerce.Core.Constants;
using ECommerce.Core.Entities;
using ECommerce.Core.Enums;
using ECommerce.Core.Repos;
using ECommerce.Infrastructure.Context;
using ECommerce.MVC.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.MVC.Controllers
{
    [Authorize]
    public class OrderController : Controller
    {
        private readonly IOrderRepo orderService;
        private readonly ICartRepo cartService;
        private readonly IProductRepo productService;
        private readonly IMapper mapper;
        private readonly ILogger<OrderController> logger;
        private readonly UserManager<ApplicationUser> userManager;
        private readonly AppDbContext _context;
		private readonly ICouponRepo couponService;

		public OrderController(
            IOrderRepo orderService,
            ICartRepo cartService,
            IProductRepo productService,
            IMapper mapper,
            ILogger<OrderController> logger,
            UserManager<ApplicationUser> userManager,
            AppDbContext context,
            ICouponRepo couponService) 
        {
            this.orderService = orderService;
            this.cartService = cartService;
            this.productService = productService;
            this.mapper = mapper;
            this.logger = logger;
            this.userManager = userManager;
            _context = context;
			this.couponService = couponService;
		}

        private async Task<string> GetCurrentUserIdAsync()
        {
            var user = await userManager.GetUserAsync(User);
            return user?.Id ?? throw new UnauthorizedAccessException("User not logged in");
        }

        // GET: Order/Index (My Orders)
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            try
            {
                var userId = await GetCurrentUserIdAsync();
                var orders = await orderService.GetUserOrdersAsync(userId);

                var ordersVM = orders.Select(o => new OrderVM
                {
                    Id = o.Id,
                    OrderNumber = o.OrderNumber,
                    TotalPrice = o.TotalPrice,
                    OrderDate = o.OrderDate,
                    Status = o.Status,
                    OrderItems = o.OrderItems.Select(oi => new OrderItemVM
                    {
                        Id = oi.Id,
                        ProductId = oi.ProductId,
                        ProductName = oi.Product.Name,
                        ProductImage = oi.Product.Images.FirstOrDefault()?.ImageURL ?? "/images/no-image.png",
                        UnitPrice = oi.UnitPrice,
                        Quantity = oi.Quantity
                    }).ToList()
                }).ToList();

                return View(ordersVM);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error loading orders");
                TempData["Error"] = "Error loading orders. Please try again.";
                return View(new List<OrderVM>());
            }
        }

        // GET: Order/Details/5
        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            try
            {
                var userId = await GetCurrentUserIdAsync();
                var order = await orderService.GetOrderWithDetailsAsync(id);

                if (order == null)
                {
                    TempData["Error"] = "Order not found";
                    return RedirectToAction(nameof(Index));
                }

                if (order.UserId != userId && !User.IsInRole("Admin"))
                {
                    return Forbid();
                }

                var orderVM = new OrderVM
                {
                    Id = order.Id,
                    OrderNumber = order.OrderNumber,
                    TotalPrice = order.TotalPrice,
                    OrderDate = order.OrderDate,
                    ShippingAddress = order.ShippingAddress,
                    CustomerEmail = order.CustomerEmail,
                    CustomerPhone = order.CustomerPhone,
                    Status = order.Status,
                    DiscountAmount = order.DiscountAmount,
                    OrderItems = order.OrderItems.Select(oi => new OrderItemVM
                    {
                        Id = oi.Id,
                        ProductId = oi.ProductId,
                        ProductName = oi.Product.Name,
                        ProductImage = oi.Product.Images.FirstOrDefault()?.ImageURL ?? "/images/no-image.png",
                        UnitPrice = oi.UnitPrice,
                        Quantity = oi.Quantity
                    }).ToList(),
                    Coupon = order.Coupon != null ? new CouponVM
                    {
                        Code = order.Coupon.Code,
                        DiscountValue = order.Coupon.DiscountValue,
                        IsPercentage = order.Coupon.IsPercentage
                    } : null
                };

                return View(orderVM);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error loading order details");
                TempData["Error"] = "Error loading order details. Please try again.";
                return RedirectToAction(nameof(Index));
            }
        }

        // GET: Order/Checkout
        [HttpGet]
        public async Task<IActionResult> Checkout()
        {
            try
            {
                var userId = await GetCurrentUserIdAsync();
                var cart = await cartService.GetUserCartAsync(userId);

                if (cart == null || !cart.CartItems.Any())
                {
                    TempData["Error"] = "Your cart is empty";
                    return RedirectToAction("Index", "Cart");
                }

                // Get user details for pre-filling
                var user = await userManager.GetUserAsync(User);

                var checkoutVM = new CheckoutVM
                {
                    Email = user.Email,
                    Phone = user.PhoneNumber,
                    ShippingAddress = user.FullAddress ?? "",
                    Subtotal = cart.CartItems.Sum(ci => ci.UnitPrice * ci.Quantity),
                    DiscountAmount = 0,
                    ItemCount = cart.CartItems.Sum(ci => ci.Quantity)
                };

                checkoutVM.Total = checkoutVM.Subtotal - checkoutVM.DiscountAmount;

                return View(checkoutVM);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error loading checkout");
                TempData["Error"] = "Error loading checkout. Please try again.";
                return RedirectToAction("Index", "Cart");
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> PlaceOrder(CheckoutVM model)
        {
            if (!ModelState.IsValid)
            {
                return View("Checkout", model);
            }

            try
            {
                var userId = await GetCurrentUserIdAsync();
                var cart = await cartService.GetUserCartAsync(userId);

                if (cart == null || !cart.CartItems.Any())
                {
                    TempData["Error"] = "Your cart is empty";
                    return RedirectToAction("Index", "Cart");
                }

                // Validate stock
                foreach (var cartItem in cart.CartItems)
                {
                    var product = await productService.GetProductByIdAsync(cartItem.ProductId);
                    if (product == null || product.StockQuantity < cartItem.Quantity)
                    {
                        TempData["Error"] = $"Product '{cartItem.Product.Name}' is out of stock";
                        return RedirectToAction("Index", "Cart");
                    }
                }

                var subtotal = cart.CartItems.Sum(ci => ci.UnitPrice * ci.Quantity);
                var totalPrice = subtotal;

                if (model.CouponCode != null)
                {
                    var copon = await couponService.GetCouponByNameAsync(model.CouponCode);
                    if (copon == null)
                    {
                        TempData["coponNotExisted"] = "Please Enter Valid Copoun";
						return View("Checkout", model);
					}
                    totalPrice = totalPrice - (totalPrice*((decimal)copon.DiscountValue/100));
                    TempData["coponExisted"] = "Coupon Applied Successfully . . . !!! ";
                }

                // Create order
                var order = new Order
                {
                    OrderNumber = orderService.GenerateOrderNumber(),
                    UserId = userId,
                    OrderDate = DateTime.UtcNow,
                    ShippingAddress = model.ShippingAddress,
                    CustomerEmail = model.Email,
                    CustomerPhone = model.Phone,
                    Notes = model.Notes,
                    TotalPrice = totalPrice,
                    Status = OrderStatus.Pending,
                    PaymentMethod = model.PaymentMethod,
                    PaymentStatus = PaymentStatus.Pending,
                    OrderItems = cart.CartItems.Select(ci => new OrderItem
                    {
                        ProductId = ci.ProductId,
                        Quantity = ci.Quantity,
                        UnitPrice = ci.UnitPrice
                    }).ToList()
                };

                using var transaction = await _context.Database.BeginTransactionAsync();

                try
                {
                    // Create order
                    await orderService.CreateOrderAsync(order);

                    // Reduce stock
                    foreach (var cartItem in cart.CartItems)
                    {
                        var product = await productService.GetProductByIdAsync(cartItem.ProductId);
                        product.StockQuantity -= cartItem.Quantity;
                    }

                    // Clear cart
                    await cartService.ClearCartAsync(userId);

                    await _context.SaveChangesAsync();
                    await transaction.CommitAsync();

                    logger.LogInformation("Order {OrderNumber} created successfully", order.OrderNumber);

                    // Redirect to payment
                    return RedirectToAction("SelectMethod", "Payment", new { orderId = order.Id });
                }
                catch (Exception)
                {
                    await transaction.RollbackAsync();
                    throw;
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error placing order");
                ModelState.AddModelError("", "Error placing order. Please try again.");
                return View("Checkout", model);
            }
        }
        // GET: Order/Confirmation/5
        [HttpGet]
        public async Task<IActionResult> Confirmation(int id)
        {
            try
            {
                var userId = await GetCurrentUserIdAsync();
                var order = await orderService.GetOrderWithDetailsAsync(id);

                if (order == null || order.UserId != userId)
                {
                    TempData["Error"] = "Order not found";
                    return RedirectToAction(nameof(Index));
                }

                var confirmationVM = new OrderConfirmationVM
                {
                    OrderId = order.Id,
                    OrderNumber = order.OrderNumber,
                    OrderDate = order.OrderDate,
                    TotalAmount = order.TotalPrice,
                    ShippingAddress = order.ShippingAddress,
                    Email = order.CustomerEmail,
                    Items = order.OrderItems.Select(oi => new OrderItemVM
                    {
                        ProductName = oi.Product.Name,
                        ProductImage = oi.Product.Images.FirstOrDefault()?.ImageURL ?? "/images/no-image.png",
                        UnitPrice = oi.UnitPrice,
                        Quantity = oi.Quantity
                    }).ToList()
                };

                return View(confirmationVM);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error loading order confirmation");
                TempData["Error"] = "Error loading order confirmation. Please try again.";
                return RedirectToAction(nameof(Index));
            }
        }

        // GET: Order/Cancel/5
        [HttpGet]
        public async Task<IActionResult> Cancel(int id)
        {
            try
            {
                var userId = await GetCurrentUserIdAsync();
                var order = await orderService.GetOrderByIdAsync(id);

                if (order == null || order.UserId != userId)
                {
                    TempData["Error"] = "Order not found";
                    return RedirectToAction(nameof(Index));
                }

                // Check if order can be cancelled
                if (order.Status != OrderStatus.Pending && order.Status != OrderStatus.Processing)
                {
                    TempData["Error"] = "This order cannot be cancelled";
                    return RedirectToAction(nameof(Details), new { id });
                }

                var viewModel = new CancelOrderVM
                {
                    OrderId = id
                };

                ViewBag.OrderNumber = order.OrderNumber;
                return View(viewModel);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error loading cancel order page");
                TempData["Error"] = "Error loading page. Please try again.";
                return RedirectToAction(nameof(Index));
            }
        }

        // POST: Order/Cancel
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CancelConfirmed(CancelOrderVM model)
        {
            if (!ModelState.IsValid)
            {
                var order = await orderService.GetOrderByIdAsync(model.OrderId);
                ViewBag.OrderNumber = order?.OrderNumber;
                return View("Cancel", model);
            }

            try
            {
                var userId = await GetCurrentUserIdAsync();
                var order = await orderService.GetOrderByIdAsync(model.OrderId);

                if (order == null || order.UserId != userId)
                {
                    TempData["Error"] = "Order not found";
                    return RedirectToAction(nameof(Index));
                }

                var success = await orderService.CancelOrderAsync(model.OrderId, model.Reason);

                if (success)
                {
                    TempData["Success"] = "Order cancelled successfully. Stock has been restored.";
                }
                else
                {
                    TempData["Error"] = "Failed to cancel order. Order may have already been shipped.";
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error cancelling order");
                TempData["Error"] = "Error cancelling order. Please try again.";
            }

            return RedirectToAction(nameof(Details), new { id = model.OrderId });
        }
    }
}
