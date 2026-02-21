using ECommerce.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ECommerce.Infrastructure.Config
{
    public class CartConfiguration : IEntityTypeConfiguration<Cart>
	{
		public void Configure(EntityTypeBuilder<Cart> builder)
		{
			builder.ToTable("Carts").HasKey(x => x.Id);

			builder.HasOne(x => x.User)
			.WithOne(x => x.Cart)
			.HasForeignKey<Cart>(x => x.UserId)
			.OnDelete(DeleteBehavior.Cascade);
		}
	}
}
