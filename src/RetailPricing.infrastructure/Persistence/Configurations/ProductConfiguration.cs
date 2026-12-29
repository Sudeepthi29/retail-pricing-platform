using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RetailPricing.Domain.Entities;

namespace RetailPricing.Infrastructure.Persistence.Configurations
{
    public class ProductConfiguration : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.ToTable("Product")
                .HasKey(p=>p.Id);
            builder.Property(p => p.SKU).IsRequired().HasMaxLength(50);
            builder.HasIndex(p=>p.SKU).IsUnique();
            builder.Property(p=>p.Name).IsRequired().HasMaxLength(200);
            builder.Property(p => p.RowVersion).IsRowVersion();
           
        }
    }
}
