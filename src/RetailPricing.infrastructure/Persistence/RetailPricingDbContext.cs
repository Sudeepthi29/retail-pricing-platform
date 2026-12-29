using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using RetailPricing.Domain.Entities;
using RetailPricing.Infrastructure.Persistence;

namespace RetailPricing.Infrastructure.Persistence
{
    public class RetailPricingDbContext : DbContext
    {
        public DbSet<Product> Products { get; set; }
        public DbSet<Store> Stores { get; set; }
        public DbSet<StorePrice> StorePrices { get; set; }
        public DbSet<PriceHistory> PriceHistories { get; set; }
        public RetailPricingDbContext(DbContextOptions<RetailPricingDbContext> dbContextOptions) : base(dbContextOptions) { 
        
        }

        protected override void  OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(RetailPricingDbContext).Assembly);
        }

    }
}
