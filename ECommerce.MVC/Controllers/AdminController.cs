using ECommerce.Core.Entities;
using ECommerce.Core.Enums;
using ECommerce.Core.Repos;
using ECommerce.Infrastructure.Context;
using ECommerce.MVC.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using ECommerce.Core.Constants;
using Microsoft.EntityFrameworkCore;
namespace ECommerce.MVC.Controllers
{
    [Authorize(Roles = AppRoles.Admin)]
    public class AdminController : Controller
    {
        private readonly RoleManager<IdentityRole> roleManager;
        private readonly UserManager<ApplicationUser> userManager;
        private readonly AppDbContext context;
        private readonly IOrderRepo orderService;
        private readonly ILogger<AdminController> logger;

        public AdminController(
            RoleManager<IdentityRole> roleManager,
            UserManager<ApplicationUser> userManager,
            AppDbContext context,
            IOrderRepo orderService,
            ILogger<AdminController> logger)
        {
            this.roleManager = roleManager;
            this.userManager = userManager;
            this.context = context;
            this.orderService = orderService;
            this.logger = logger;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public IActionResult CreateRole()
        {
            return View();
        }

        [HttpPost]
        public async Task<ActionResult> CreateRole(roleVM roleVM)
        {
            if (ModelState.IsValid)
            {
                var res = await roleManager.CreateAsync(new IdentityRole
                {
                    Name = roleVM.RoleName,
                });
                if (res.Succeeded)
                {
                    TempData["CreateRole"] = $"Role '{roleVM.RoleName}' created successfully!";
                    return RedirectToAction("CreateRole");
                }
                else
                {
                    foreach (var error in res.Errors)
                    {
                        ModelState.AddModelError("", error.Description);
                    }
                }
            }
            return View(roleVM);
        }

        // ============== ORDER MANAGEMENT ==============

        // GET: Admin/Orders
        [HttpGet]
        public async Task<IActionResult> Orders(string status = "all", int page = 1)
        {
            try
            {
                List<Order> orders;

                if (status != "all" && Enum.TryParse<OrderStatus>(status, true, out var orderStatus))
                {
                    orders = await orderService.GetOrdersByStatusAsync(orderStatus);
                }
                else
                {
                    orders = await orderService.GetAllOrdersAsync(page, 20);
                }

                var ordersVM = orders.Select(o => new AdminOrderVM
                {
                    Id = o.Id,
                    OrderNumber = o.OrderNumber,
                    CustomerName = o.User.FullName ?? o.User.UserName,
                    CustomerEmail = o.CustomerEmail,
                    OrderDate = o.OrderDate,
                    TotalPrice = o.TotalPrice,
                    Status = o.Status,
                    ItemCount = o.OrderItems.Count,
                    ShippingAddress = o.ShippingAddress
                }).ToList();

                ViewBag.CurrentStatus = status;
                return View(ordersVM);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error loading orders for admin");
                TempData["Error"] = "Error loading orders. Please try again.";
                return View(new List<AdminOrderVM>());
            }
        }

        // GET: Admin/OrderDetails/5
        [HttpGet]
        public async Task<IActionResult> OrderDetails(int id)
        {
            try
            {
                var order = await orderService.GetOrderWithDetailsAsync(id);

                if (order == null)
                {
                    TempData["Error"] = "Order not found";
                    return RedirectToAction(nameof(Orders));
                }

                var orderVM = new AdminOrderDetailsVM
                {
                    Id = order.Id,
                    OrderNumber = order.OrderNumber,
                    CustomerName = order.User.FullName ?? order.User.UserName,
                    CustomerEmail = order.CustomerEmail,
                    CustomerPhone = order.CustomerPhone,
                    OrderDate = order.OrderDate,
                    ShippingAddress = order.ShippingAddress,
                    Status = order.Status,
                    TotalPrice = order.TotalPrice,
                    Notes = order.Notes,
                    ShippedDate = order.ShippedDate,
                    DeliveredDate = order.DeliveredDate,
                    CancelledDate = order.CancelledDate,
                    CancellationReason = order.CancellationReason,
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
                logger.LogError(ex, "Error loading order details for admin");
                TempData["Error"] = "Error loading order details. Please try again.";
                return RedirectToAction(nameof(Orders));
            }
        }

        // POST: Admin/UpdateOrderStatus
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateOrderStatus(int orderId, OrderStatus newStatus)
        {
            try
            {
                var success = await orderService.UpdateOrderStatusAsync(orderId, newStatus);

                if (success)
                {
                    TempData["Success"] = $"Order status updated to {newStatus}";
                    logger.LogInformation("Admin updated order {OrderId} status to {Status}", orderId, newStatus);
                }
                else
                {
                    TempData["Error"] = "Failed to update order status";
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error updating order status");
                TempData["Error"] = "Error updating order status. Please try again.";
            }

            return RedirectToAction(nameof(OrderDetails), new { id = orderId });
        }

        // GET: Admin/OrderStatistics
        [HttpGet]
        public async Task<IActionResult> OrderStatistics()
        {
            try
            {
                var allOrders = await context.Orders.ToListAsync();

                var stats = new OrderStatisticsVM
                {
                    TotalOrders = allOrders.Count,
                    PendingOrders = allOrders.Count(o => o.Status == OrderStatus.Pending),
                    ProcessingOrders = allOrders.Count(o => o.Status == OrderStatus.Processing),
                    ShippedOrders = allOrders.Count(o => o.Status == OrderStatus.Shipped),
                    DeliveredOrders = allOrders.Count(o => o.Status == OrderStatus.Delivered),
                    CancelledOrders = allOrders.Count(o => o.Status == OrderStatus.Cancelled),
                    TotalRevenue = allOrders.Where(o => o.Status != OrderStatus.Cancelled).Sum(o => o.TotalPrice),
                    AverageOrderValue = allOrders.Any() ? allOrders.Average(o => o.TotalPrice) : 0
                };

                return View(stats);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error loading order statistics");
                TempData["Error"] = "Error loading statistics. Please try again.";
                return View(new OrderStatisticsVM());
            }
        }
    }
}