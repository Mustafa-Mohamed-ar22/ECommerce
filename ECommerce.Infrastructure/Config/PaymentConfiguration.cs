using ECommerce.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ECommerce.Infrastructure.Config
{
    public class PaymentConfiguration : IEntityTypeConfiguration<Payment>
    {
        public void Configure(EntityTypeBuilder<Payment> builder)
        {
            builder.ToTable("Payments").HasKey(x => x.Id);

            builder.Property(x => x.TransactionId).IsRequired().HasMaxLength(100);
            builder.Property(x => x.Amount).HasPrecision(18, 4).IsRequired();
            builder.Property(x => x.PaymentDate).HasDefaultValueSql("GETUTCDATE()");

            builder.Property(x => x.PaymentMethod).HasConversion<string>();
            builder.Property(x => x.Status).HasConversion<string>();

            builder.Property(x => x.CardLastFourDigits).HasMaxLength(20);
            builder.Property(x => x.CardHolderName).HasMaxLength(50);
            builder.Property(x => x.PayPalEmail).HasMaxLength(100);
            builder.Property(x => x.Notes).HasMaxLength(500);

            // Indexes
            builder.HasIndex(x => x.TransactionId).IsUnique();
            builder.HasIndex(x => x.OrderId);

            // Order relationship
            builder.HasOne(x => x.Order)
                .WithOne(x => x.Payment)
                .HasForeignKey<Payment>(x => x.OrderId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
