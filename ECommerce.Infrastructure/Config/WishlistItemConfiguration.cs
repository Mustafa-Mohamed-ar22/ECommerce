using ECommerce.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ECommerce.Infrastructure.Config
{
    public class WishlistItemConfiguration : IEntityTypeConfiguration<WishlistItem>
    {
        public void Configure(EntityTypeBuilder<WishlistItem> builder)
        {
            builder.ToTable("WishlistItems").HasKey(x => x.Id);

            builder.Property(x => x.AddedAt).HasDefaultValueSql("GETUTCDATE()");

            // Indexes
            builder.HasIndex(x => x.WishlistId);
            builder.HasIndex(x => x.ProductId);

            // Unique constraint: One product per wishlist
            builder.HasIndex(x => new { x.WishlistId, x.ProductId }).IsUnique();

            // Wishlist relationship
            builder.HasOne(x => x.Wishlist)
                .WithMany(x => x.WishlistItems)
                .HasForeignKey(x => x.WishlistId)
                .OnDelete(DeleteBehavior.Cascade);

            // Product relationship
            builder.HasOne(x => x.Product)
                .WithMany(x => x.WishlistItems)
                .HasForeignKey(x => x.ProductId)
                .OnDelete(DeleteBehavior.Cascade); // Or Restrict if you want to prevent deletion
        }
    }
}
