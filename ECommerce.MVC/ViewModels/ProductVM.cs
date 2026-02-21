namespace ECommerce.MVC.ViewModels
{
    public class ProductVM
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public decimal? Discount { get; set; }
        public int StockQuantity { get; set; }
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }
        public List<string> ImageUrls { get; set; } = new();

        public double AverageRating { get; set; }
        public int ReviewCount { get; set; }

        public string MainImageUrl => ImageUrls.FirstOrDefault() ?? "/images/no-image.png";
        public decimal FinalPrice => Discount.HasValue ? Price - (Price * Discount.Value / 100) : Price;
    }
}
