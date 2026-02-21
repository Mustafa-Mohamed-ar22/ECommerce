namespace ECommerce.Core.Entities
{
	public class Coupon
	{
		public int Id { get; set; }
		public string Code { get; set; } = null!;
		public decimal DiscountValue { get; set; } 
		public bool IsPercentage { get; set; } 
		public DateTime ExpiryDate { get; set; }
		public bool IsActive { get; set; } = true;
		public List<Order> Orders { get; set; } = new List<Order>();
	}
}
