using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RetailPricing.Domain.Entities;


namespace RetailPricing.Infrastructure.Persistence.Configurations
{
    public class PriceHistoryConfiguration : IEntityTypeConfiguration<PriceHistory>
    {
        public void Configure(EntityTypeBuilder<PriceHistory> builder)
        {
            builder.ToTable("PriceHistory", table =>
            {
                table.HasCheckConstraint(
                    "CK_PriceHistory_PositiveNewPrice",
                    "[NewPrice] > 0");

                table.HasCheckConstraint(
                    "CK_PriceHistory_PositiveOldPrice",
                    "[OldPrice] IS NULL OR [OldPrice] > 0");

                table.HasCheckConstraint(
                    "CK_PriceHistory_DifferentPrices",
                    "[OldPrice] IS NULL OR [OldPrice] <> [NewPrice]");
            });

            builder.HasKey(p => p.Id);

            builder.Property(p => p.OldPrice)
                .IsRequired(false)
                .HasPrecision(18, 2);

            builder.Property(p => p.NewPrice)
                .IsRequired()
                .HasPrecision(18, 2);

            builder.Property(p => p.ChangedBy)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(p => p.ChangedAt)
                .IsRequired();

            builder.HasOne<StorePrice>()
                .WithMany()
                .HasForeignKey(p => p.StorePriceId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
