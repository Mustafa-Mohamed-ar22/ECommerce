namespace ECommerce.MVC.ViewModels
{
    public class PaymentResultVM
    {
        public bool Success { get; set; }
        public string TransactionId { get; set; }
        public string Message { get; set; }
        public int? OrderId { get; set; }
    }
}
