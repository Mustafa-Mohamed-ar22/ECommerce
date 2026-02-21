using System.ComponentModel.DataAnnotations;

namespace ECommerce.Core.Entities
{
	public class Cart
	{
		public int Id { get; set; }
		public DateTime CreatedAt { get; set; }
		public List<CartItem> CartItems { get; set; } = new List<CartItem>();

		public ApplicationUser User { get; set; }
		public string UserId { get; set; }
		public DateTime UpdatedAt { get; set; }
	}
    public class Wishlist
    {
        public int Id { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        // User relationship (1-to-1)
        public string UserId { get; set; }
        public ApplicationUser User { get; set; } = null!;

        // WishList items (1-to-many)
        public ICollection<WishlistItem> WishlistItems { get; set; } = new List<WishlistItem>();
    }
    public class WishlistItem
    {
        public int Id { get; set; }
        public DateTime AddedAt { get; set; } = DateTime.UtcNow;

        // Wishlist relationship
        public int WishlistId { get; set; }
        public Wishlist Wishlist { get; set; } = null!;

        // Product relationship
        public int ProductId { get; set; }
        public Product Product { get; set; } = null!;
    }
    public class Review
    {
        public int Id { get; set; }

        [Range(1, 5)]
        public int Rating { get; set; }

        [MaxLength(1000)]
        public string? Comment { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }

        public bool IsVerifiedPurchase { get; set; } // Did user buy this product?

        // User relationship
        public string UserId { get; set; }
        public ApplicationUser User { get; set; } = null!;

        // Product relationship
        public int ProductId { get; set; }
        public Product Product { get; set; } = null!;
    }
}
