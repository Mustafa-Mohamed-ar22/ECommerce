using ECommerce.Core.Enums;

namespace ECommerce.MVC.ViewModels
{
    public class AdminOrderVM
    {
        public int Id { get; set; }
        public string OrderNumber { get; set; }
        public string CustomerName { get; set; }
        public string CustomerEmail { get; set; }
        public DateTime OrderDate { get; set; }
        public decimal TotalPrice { get; set; }
        public OrderStatus Status { get; set; }
        public int ItemCount { get; set; }
        public string ShippingAddress { get; set; }
    }
}
