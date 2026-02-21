using ECommerce.Core.Entities;
using ECommerce.Core.Enums;
using ECommerce.Core.Repos;
using ECommerce.MVC.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.MVC.Controllers
{
    [Authorize]
    public class PaymentController : Controller
    {
        private readonly IPaymentRepo paymentService;
        private readonly IOrderRepo orderService;
        private readonly ILogger<PaymentController> logger;
        private readonly UserManager<ApplicationUser> userManager;

        public PaymentController(
            IPaymentRepo paymentService,
            IOrderRepo orderService,
            ILogger<PaymentController> logger,
            UserManager<ApplicationUser> userManager)
        {
            this.paymentService = paymentService;
            this.orderService = orderService;
            this.logger = logger;
            this.userManager = userManager;
        }

        // GET: Payment/SelectMethod/5
        [HttpGet]
        public async Task<IActionResult> SelectMethod(int orderId)
        {
            try
            {
                var userId = (await userManager.GetUserAsync(User))?.Id;
                var order = await orderService.GetOrderWithDetailsAsync(orderId);

                if (order == null || order.UserId != userId)
                {
                    TempData["Error"] = "Order not found";
                    return RedirectToAction("Index", "Order");
                }

                ViewBag.Order = order;
                return View(new PaymentSelectionVM());
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error loading payment selection");
                TempData["Error"] = "Error loading payment page";
                return RedirectToAction("Index", "Order");
            }
        }

        // POST: Payment/ProcessPayment
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ProcessPayment(int orderId, PaymentMethod paymentMethod)
        {
            try
            {
                var userId = (await userManager.GetUserAsync(User))?.Id;
                var order = await orderService.GetOrderWithDetailsAsync(orderId);

                if (order == null || order.UserId != userId)
                {
                    return Json(new { success = false, message = "Order not found" });
                }

                PaymentResultVM result = paymentMethod switch
                {
                    PaymentMethod.CreditCard => await ProcessCreditCardPayment(order),
                    PaymentMethod.DebitCard => await ProcessDebitCardPayment(order),
                    PaymentMethod.PayPal => await ProcessPayPalPayment(order),
                    PaymentMethod.CashOnDelivery => await ProcessCashOnDelivery(order),
                    _ => new PaymentResultVM { Success = false, Message = "Invalid payment method" }
                };

                if (result.Success)
                {
                    // Update order payment status
                    order.PaymentMethod = paymentMethod;
                    order.PaymentStatus = paymentMethod == PaymentMethod.CashOnDelivery
                        ? PaymentStatus.Pending
                        : PaymentStatus.Completed;

                    await orderService.UpdateOrderStatusAsync(orderId, OrderStatus.Processing);

                    logger.LogInformation("Payment processed successfully for order {OrderId}", orderId);
                }

                return Json(result);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error processing payment");
                return Json(new { success = false, message = "Payment processing failed" });
            }
        }

        private async Task<PaymentResultVM> ProcessCreditCardPayment(Order order)
        {
            // api delay
            await Task.Delay(2000);

            // simulate 95% success rate
            var success = new Random().Next(1, 101) <= 95;

            if (success)
            {
                var payment = new Payment
                {
                    TransactionId = paymentService.GenerateTransactionId(),
                    Amount = order.TotalPrice,
                    PaymentMethod = PaymentMethod.CreditCard,
                    Status = PaymentStatus.Completed,
                    OrderId = order.Id,
                    CardLastFourDigits = "****1234", // masked
                    ProcessedDate = DateTime.UtcNow
                };

                await paymentService.CreatePaymentAsync(payment);

                return new PaymentResultVM
                {
                    Success = true,
                    TransactionId = payment.TransactionId,
                    Message = "Payment successful! Your order is being processed.",
                    OrderId = order.Id
                };
            }

            return new PaymentResultVM
            {
                Success = false,
                Message = "Payment declined. Please check your card details and try again."
            };
        }

        // simulate Debit Card Payment
        private async Task<PaymentResultVM> ProcessDebitCardPayment(Order order)
        {
            await Task.Delay(2000);

            var success = new Random().Next(1, 101) <= 95;

            if (success)
            {
                var payment = new Payment
                {
                    TransactionId = paymentService.GenerateTransactionId(),
                    Amount = order.TotalPrice,
                    PaymentMethod = PaymentMethod.DebitCard,
                    Status = PaymentStatus.Completed,
                    OrderId = order.Id,
                    CardLastFourDigits = "****5678",
                    ProcessedDate = DateTime.UtcNow
                };

                await paymentService.CreatePaymentAsync(payment);

                return new PaymentResultVM
                {
                    Success = true,
                    TransactionId = payment.TransactionId,
                    Message = "Payment successful via Debit Card!",
                    OrderId = order.Id
                };
            }

            return new PaymentResultVM
            {
                Success = false,
                Message = "Payment declined. Insufficient funds or invalid card."
            };
        }

        // Simulate PayPal Payment
        private async Task<PaymentResultVM> ProcessPayPalPayment(Order order)
        {
            await Task.Delay(1500);

            var success = new Random().Next(1, 101) <= 98; // success rate

            if (success)
            {
                var payment = new Payment
                {
                    TransactionId = paymentService.GenerateTransactionId(),
                    Amount = order.TotalPrice,
                    PaymentMethod = PaymentMethod.PayPal,
                    Status = PaymentStatus.Completed,
                    OrderId = order.Id,
                    PayPalEmail = "user@email.com",
                    ProcessedDate = DateTime.UtcNow
                };

                await paymentService.CreatePaymentAsync(payment);

                return new PaymentResultVM
                {
                    Success = true,
                    TransactionId = payment.TransactionId,
                    Message = "PayPal payment successful!",
                    OrderId = order.Id
                };
            }

            return new PaymentResultVM
            {
                Success = false,
                Message = "PayPal payment failed. Please try again or use another method."
            };
        }

        // cash on Delivery (always succeeds)
        private async Task<PaymentResultVM> ProcessCashOnDelivery(Order order)
        {
            var payment = new Payment
            {
                TransactionId = paymentService.GenerateTransactionId(),
                Amount = order.TotalPrice,
                PaymentMethod = PaymentMethod.CashOnDelivery,
                Status = PaymentStatus.Pending,
                OrderId = order.Id,
                Notes = "Payment will be collected upon delivery"
            };

            await paymentService.CreatePaymentAsync(payment);

            return new PaymentResultVM
            {
                Success = true,
                TransactionId = payment.TransactionId,
                Message = "Order confirmed! Pay cash when your order arrives.",
                OrderId = order.Id
            };
        }
    }
}
