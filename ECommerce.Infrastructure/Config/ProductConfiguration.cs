using ECommerce.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ECommerce.Infrastructure.Config
{
	public class ProductConfiguration : IEntityTypeConfiguration<Product>
	{
		public void Configure(EntityTypeBuilder<Product> builder)
		{
			builder.ToTable("Products").HasKey(x=>x.Id);
			builder.Property(x => x.Name).HasMaxLength(200).IsRequired();
			builder.Property(x=>x.Description).HasColumnType("NVARCHAR(MAX)").IsRequired(false);
			builder.Property(x => x.Price).HasPrecision(18, 4).IsRequired();
			builder.Property(x=>x.Discount).HasPrecision(18,4).IsRequired(false);
			builder.HasIndex(x=>x.CategoryId);

			builder.HasOne(x=>x.Category).WithMany(x=>x.Products).HasForeignKey(x=>x.CategoryId).OnDelete(DeleteBehavior.Restrict);

		}
	}
}
