namespace ECommerce.Core.Entities
{
	public class ProductImages
	{
		public int Id { get; set; }
		public string ImageURL { get; set; }
		public Product Product {  get; set; }
		public int ProductId { get; set; }
	}
}
