using ECommerce.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ECommerce.Infrastructure.Config
{
	public class CouponConfiguration : IEntityTypeConfiguration<Coupon>
	{
		public void Configure(EntityTypeBuilder<Coupon> builder)
		{
			builder.ToTable("Coupons").HasKey(x => x.Id);
			builder.Property(x => x.DiscountValue).HasPrecision(18, 4).IsRequired();
			builder.Property(x => x.Code).HasColumnType("NVARCHAR(MAX)").IsRequired();
			builder.HasIndex(x => x.Code).IsUnique();
		}
	}
}
