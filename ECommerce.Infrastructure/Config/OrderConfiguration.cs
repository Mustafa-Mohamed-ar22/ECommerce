using ECommerce.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ECommerce.Infrastructure.Config
{
	public class OrderConfiguration : IEntityTypeConfiguration<Order>
	{
		public void Configure(EntityTypeBuilder<Order> builder)
		{
			builder.ToTable("Orders").HasKey(x => x.Id);
			builder.Property(x => x.TotalPrice).HasPrecision(18, 4).IsRequired();
			builder.Property(x => x.ShippingAddress).HasColumnType("NVARCHAR(MAX)").IsRequired(false);
			builder.Property(x => x.CustomerEmail).HasColumnType("NVARCHAR(200)").IsRequired(false);
			builder.Property(x => x.Status).HasConversion<string>();
			builder.HasIndex(x => x.CouponId);
			builder.HasOne(x => x.Coupon).WithMany(x => x.Orders).HasForeignKey(x => x.CouponId).OnDelete(DeleteBehavior.SetNull);


			builder.HasOne(x => x.User)
			.WithMany(x => x.Orders)
			.HasForeignKey(x => x.UserId)
			.OnDelete(DeleteBehavior.Restrict);
            builder.Property(x => x.PaymentMethod).HasConversion<string>();
            builder.Property(x => x.PaymentStatus).HasConversion<string>();
        }
	}
}
