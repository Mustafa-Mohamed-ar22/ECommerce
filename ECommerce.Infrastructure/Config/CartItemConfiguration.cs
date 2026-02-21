using ECommerce.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ECommerce.Infrastructure.Config
{
	public class CartItemConfiguration : IEntityTypeConfiguration<CartItem>
	{
		public void Configure(EntityTypeBuilder<CartItem> builder)
		{
			builder.ToTable("CartItems").HasKey(x => x.Id);
			builder.Property(x => x.UnitPrice).HasPrecision(18, 4).IsRequired();
			builder.Property(x => x.Quantity).IsRequired();
			builder.HasIndex(x => x.CartId);
			builder.HasIndex(x => x.ProductId);
			builder.HasOne(x=>x.Cart).WithMany(x=>x.CartItems).HasForeignKey(x=>x.CartId).OnDelete(DeleteBehavior.Cascade);
			builder.HasOne(x => x.Product).WithMany(x => x.CartItems).HasForeignKey(x => x.ProductId).OnDelete(DeleteBehavior.Restrict);
		}
	}
}
