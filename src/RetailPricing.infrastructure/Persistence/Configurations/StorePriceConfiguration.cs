using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RetailPricing.Domain.Entities;

namespace RetailPricing.Infrastructure.Persistence.Configurations
{
    public class StorePriceConfiguration : IEntityTypeConfiguration<StorePrice>
    {
        public void Configure(EntityTypeBuilder<StorePrice> builder)
        {
            builder.ToTable("StorePrice", table =>
            {
                table.HasCheckConstraint(
                    "CK_StorePrice_PositivePrice",
                    "[Price] > 0");
            }); 
            builder.HasKey("Id");
            builder.Property(sp => sp.Price).HasPrecision(18, 2);
            builder.HasIndex(sp => new {  sp.StoreId, sp.ProductId }).IsUnique();
            builder.Property(sp => sp.RowVersion).IsRowVersion();

            builder.HasOne<Product>().WithMany()
                .HasForeignKey(sp => sp.ProductId).OnDelete(DeleteBehavior.Restrict);

            builder.HasOne<Store>().WithMany().HasForeignKey(sp => sp.StoreId).OnDelete(DeleteBehavior.Restrict);
        }
    }
}
