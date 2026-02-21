using ECommerce.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ECommerce.Infrastructure.Config
{
	public class CategoryConfiguration : IEntityTypeConfiguration<Category>
	{
		public void Configure(EntityTypeBuilder<Category> builder)
		{
			builder.ToTable("Categories").HasKey(x => x.Id);
			builder.Property(x => x.Name).HasMaxLength(150).IsRequired();
			builder.Property(x => x.Description).HasColumnType("NVARCHAR(MAX)").IsRequired(false);
			
		}
	}
}
