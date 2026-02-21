using ECommerce.Core.Entities;
using ECommerce.Infrastructure.Config;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
namespace ECommerce.Infrastructure.Context
{
	public class AppDbContext : IdentityDbContext<ApplicationUser>
	{
		public DbSet<Product> Products { get; set; }
		public DbSet<Category> Categories { get; set; }
		public DbSet<Order> Orders { get; set; }
		public DbSet<OrderItem> OrderItems { get; set; }
		public DbSet<Cart> Carts { get; set; }
		public DbSet<CartItem> CartItems { get; set; }
		public DbSet<ProductImages> ProductImages { get; set; }	
		public DbSet<Coupon> Coupons { get; set; }
		public DbSet<Wishlist> Wishlists { get; set; }
		public DbSet<WishlistItem> WishlistItems { get; set; }
		public DbSet<Review> Reviews { get; set; }
		public DbSet<Payment> Payments { get; set; }
		protected override void OnModelCreating(ModelBuilder modelBuilder)
		{
			modelBuilder.ApplyConfigurationsFromAssembly(typeof(ProductConfiguration).Assembly);
			base.OnModelCreating(modelBuilder);
		}
		public AppDbContext(DbContextOptions options) : base(options)
		{

		}
	}
}
