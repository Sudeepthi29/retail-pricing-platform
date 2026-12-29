using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RetailPricing.Domain.Entities;

namespace RetailPricing.Infrastructure.Persistence.Configurations
{
    public class StoreConfiguration : IEntityTypeConfiguration<Store>
    {
        public void Configure(EntityTypeBuilder<Store> builder)
        {
            builder.ToTable("Store").HasKey(s => s.Id);
            builder.Property(s => s.Name).IsRequired().HasMaxLength(50);
            builder.Property(s=>s.Address).HasMaxLength(200);
            builder.Property(s => s.IsActive).IsRequired();
            builder.Property(s => s.StoreCode).IsRequired().HasMaxLength(10);
            builder.HasIndex(s => s.StoreCode).IsUnique();
            builder.Property(s => s.RowVersion).IsRowVersion();
        }
    }
}
