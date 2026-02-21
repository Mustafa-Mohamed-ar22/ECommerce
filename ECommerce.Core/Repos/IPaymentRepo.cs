using ECommerce.Core.Entities;
using ECommerce.Core.Enums;

namespace ECommerce.Core.Repos
{
    public interface IPaymentRepo
    {
        Task<Payment> CreatePaymentAsync(Payment payment);
        Task<Payment?> GetPaymentByTransactionIdAsync(string transactionId);
        Task<Payment?> GetPaymentByOrderIdAsync(int orderId);
        Task<bool> UpdatePaymentStatusAsync(int paymentId, PaymentStatus status);
        string GenerateTransactionId();
    }
}