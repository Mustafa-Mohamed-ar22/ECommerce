using ECommerce.Core.Enums;
using System.ComponentModel.DataAnnotations;

namespace ECommerce.MVC.ViewModels
{
    public class CheckoutVM
    {
        [Required(ErrorMessage = "Shipping address is required")]
        [MaxLength(500)]
        [Display(Name = "Shipping Address")]
        public string ShippingAddress { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress]
        [MaxLength(200)]
        public string Email { get; set; }

        [Required(ErrorMessage = "Phone number is required")]
        [Phone]
        [MaxLength(20)]
        [Display(Name = "Phone Number")]
        public string Phone { get; set; }

        [MaxLength(1000)]
        public string? Notes { get; set; }

        [MaxLength(50)]
        [Display(Name = "Coupon Code (Optional)")]
        public string? CouponCode { get; set; }

        // Cart summary (display only)
        public decimal Subtotal { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal Total { get; set; }
        public int ItemCount { get; set; }


        [Required(ErrorMessage = "Please select a payment method")]
        public PaymentMethod PaymentMethod { get; set; }

    }
}
