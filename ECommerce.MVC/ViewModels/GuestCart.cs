namespace ECommerce.MVC.ViewModels
{
    public class GuestCart
    {
        public List<GuestCartItem> Items { get; set; } = new();
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}
