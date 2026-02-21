using ECommerce.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ECommerce.Infrastructure.Config
{
    public class ReviewConfiguration : IEntityTypeConfiguration<Review>
    {
        public void Configure(EntityTypeBuilder<Review> builder)
        {
            builder.ToTable("Reviews").HasKey(x => x.Id);

            builder.Property(x => x.Rating).IsRequired();
            builder.Property(x => x.Comment).HasMaxLength(1000).IsRequired(false);
            builder.Property(x => x.CreatedAt).HasDefaultValueSql("GETUTCDATE()");

            // Indexes
            builder.HasIndex(x => x.UserId);
            builder.HasIndex(x => x.ProductId);
            builder.HasIndex(x => x.Rating);

            // Unique constraint: One review per user per product
            builder.HasIndex(x => new { x.UserId, x.ProductId }).IsUnique();

            // User relationship
            builder.HasOne(x => x.User)
                .WithMany(x => x.Reviews)
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Restrict); // Keep reviews if user deleted

            // Product relationship
            builder.HasOne(x => x.Product)
                .WithMany(x => x.Reviews)
                .HasForeignKey(x => x.ProductId)
                .OnDelete(DeleteBehavior.Cascade); // Delete reviews when product deleted
        }
    }
}
