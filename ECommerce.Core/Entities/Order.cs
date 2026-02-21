using ECommerce.Core.Enums;
using System.ComponentModel.DataAnnotations;

namespace ECommerce.Core.Entities
{
    public class Order
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string OrderNumber { get; set; } = null!;

        public decimal TotalPrice { get; set; }
        public DateTime OrderDate { get; set; } = DateTime.UtcNow;

        [Required]
        [MaxLength(500)]
        public string ShippingAddress { get; set; } = null!;

        [MaxLength(200)]
        public string? CustomerEmail { get; set; }

        [MaxLength(20)]
        public string? CustomerPhone { get; set; }

        public OrderStatus Status { get; set; } = OrderStatus.Pending;

        public DateTime? ShippedDate { get; set; }
        public DateTime? DeliveredDate { get; set; }
        public DateTime? CancelledDate { get; set; }

        [MaxLength(500)]
        public string? CancellationReason { get; set; }

        [MaxLength(1000)]
        public string? Notes { get; set; }

        // User relationship
        public string UserId { get; set; }
        public ApplicationUser User { get; set; } = null!;

        // Order items
        public List<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

        // Coupon (optional)
        public int? CouponId { get; set; }
        public Coupon? Coupon { get; set; }

        // Computed properties
        public decimal Subtotal => OrderItems.Sum(oi => oi.UnitPrice * oi.Quantity);
        public decimal DiscountAmount => CouponId.HasValue && Coupon != null
            ? (Coupon.IsPercentage ? Subtotal * Coupon.DiscountValue / 100 : Coupon.DiscountValue)
            : 0;
        public decimal FinalTotal => Subtotal - DiscountAmount;

        public PaymentMethod PaymentMethod { get; set; } = PaymentMethod.CashOnDelivery;
        public PaymentStatus PaymentStatus { get; set; } = PaymentStatus.Pending;

        // Navigation property
        public Payment? Payment { get; set; }
    }
}
