namespace ECommerce.MVC.ViewModels
{
    public class CartVM
	{
		public int Id { get; set; }
		public string UserId { get; set; }
		public List<CartItemVM> CartItems { get; set; } = new();
		public decimal SubTotal => CartItems.Sum(x => x.LineTotal);
		public int TotalItems => CartItems.Sum(x => x.Quantity);
	}
}
