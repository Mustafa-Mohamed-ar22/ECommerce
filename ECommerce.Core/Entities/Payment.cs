using ECommerce.Core.Enums;
using System.ComponentModel.DataAnnotations;

namespace ECommerce.Core.Entities
{
    public class Payment
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string TransactionId { get; set; } = null!;

        public decimal Amount { get; set; }

        public PaymentMethod PaymentMethod { get; set; }

        public PaymentStatus Status { get; set; } = PaymentStatus.Pending;

        public DateTime PaymentDate { get; set; } = DateTime.UtcNow;

        public DateTime? ProcessedDate { get; set; }

        [MaxLength(500)]
        public string? Notes { get; set; }

        // Card details (masked for security)
        [MaxLength(20)]
        public string? CardLastFourDigits { get; set; }

        [MaxLength(50)]
        public string? CardHolderName { get; set; }

        [MaxLength(100)]
        public string? PayPalEmail { get; set; }

        // Order relationship
        public int OrderId { get; set; }
        public Order Order { get; set; } = null!;
    }
}
