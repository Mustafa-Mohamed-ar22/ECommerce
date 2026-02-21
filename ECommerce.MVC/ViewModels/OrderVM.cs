using ECommerce.Core.Enums;

namespace ECommerce.MVC.ViewModels
{
    public class OrderVM
    {
        public int Id { get; set; }
        public string OrderNumber { get; set; }
        public decimal TotalPrice { get; set; }
        public DateTime OrderDate { get; set; }
        public string ShippingAddress { get; set; }
        public string CustomerEmail { get; set; }
        public string CustomerPhone { get; set; }
        public OrderStatus Status { get; set; }
        public string StatusDisplay => Status.ToString();
        public List<OrderItemVM> OrderItems { get; set; } = new();
        public CouponVM? Coupon { get; set; }

        public decimal Subtotal => OrderItems.Sum(oi => oi.LineTotal);
        public decimal DiscountAmount { get; set; }
        public decimal FinalTotal => Subtotal - DiscountAmount;
        public int TotalItems => OrderItems.Sum(oi => oi.Quantity);
    }
}
