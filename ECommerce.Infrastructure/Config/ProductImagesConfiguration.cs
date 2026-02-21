using ECommerce.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ECommerce.Infrastructure.Config
{
	public class ProductImagesConfiguration : IEntityTypeConfiguration<ProductImages>
	{
		public void Configure(EntityTypeBuilder<ProductImages> builder)
		{
			builder.ToTable("ProductImages").HasKey(x => x.Id);
			builder.Property(x => x.ImageURL).HasColumnType("NVARCHAR(MAX)").IsRequired();
			builder.HasIndex(x => x.ProductId);
			builder.HasOne(x=>x.Product).WithMany(x=>x.Images).HasForeignKey(x=>x.ProductId).OnDelete(DeleteBehavior.Cascade);	
		}
	}
}
