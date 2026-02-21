namespace ECommerce.MVC.ViewModels
{
	public class CartItemVM
	{
		public int Id { get; set; }
		public int ProductId { get; set; }
		public string ProductName { get; set; }
		public string ProductImage { get; set; }
		public decimal UnitPrice { get; set; }
		public int Quantity { get; set; }
		public int StockAvailable { get; set; }
		public decimal LineTotal => UnitPrice * Quantity;
	}
}
