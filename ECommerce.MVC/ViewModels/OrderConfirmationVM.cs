namespace ECommerce.MVC.ViewModels
{
    public class OrderConfirmationVM
    {
        public int OrderId { get; set; }
        public string OrderNumber { get; set; }
        public DateTime OrderDate { get; set; }
        public decimal TotalAmount { get; set; }
        public string ShippingAddress { get; set; }
        public string Email { get; set; }
        public List<OrderItemVM> Items { get; set; } = new();
    }
}
