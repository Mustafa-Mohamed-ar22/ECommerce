namespace ECommerce.Core.Entities
{
	public class Product
	{
		public int Id { get; set; }
		public string Name { get; set; }
		public string? Description { get; set; }
		public int StockQuantity { get; set; }
		public decimal? Discount { get; set; }
		public decimal Price { get; set; }

		public int CategoryId { get; set; }
		public Category Category { get; set; }
		public List<ProductImages> Images { get; set; } = new List<ProductImages>();
		public List<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
		public List<CartItem> CartItems { get; set; } = new List<CartItem>();
		public List<WishlistItem> WishlistItems { get; set; } = new List<WishlistItem>();
        public ICollection<Review> Reviews { get; set; } = new List<Review>();
        public double AverageRating => Reviews.Any() ? Reviews.Average(r => r.Rating) : 0;
        public int ReviewCount => Reviews.Count;
    }
}
