using ECommerce.Core.Enums;

namespace ECommerce.MVC.ViewModels
{
    public class AdminOrderDetailsVM
    {
        public int Id { get; set; }
        public string OrderNumber { get; set; }
        public string CustomerName { get; set; }
        public string CustomerEmail { get; set; }
        public string CustomerPhone { get; set; }
        public DateTime OrderDate { get; set; }
        public string ShippingAddress { get; set; }
        public OrderStatus Status { get; set; }
        public decimal TotalPrice { get; set; }
        public string? Notes { get; set; }

        public DateTime? ShippedDate { get; set; }
        public DateTime? DeliveredDate { get; set; }
        public DateTime? CancelledDate { get; set; }
        public string? CancellationReason { get; set; }

        public List<OrderItemVM> OrderItems { get; set; } = new();
        public CouponVM? Coupon { get; set; }

        public decimal Subtotal => OrderItems.Sum(oi => oi.LineTotal);
        public decimal DiscountAmount { get; set; }
        public decimal FinalTotal => Subtotal - DiscountAmount;
    }
}
