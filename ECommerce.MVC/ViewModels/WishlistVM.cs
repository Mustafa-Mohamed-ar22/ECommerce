namespace ECommerce.MVC.ViewModels
{
    public class WishlistVM
    {
        public int Id { get; set; }
        public string UserId { get; set; }
        public List<WishlistItemVM> Items { get; set; } = new();
        public int TotalItems => Items.Count;
    }
}
