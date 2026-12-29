using Microsoft.EntityFrameworkCore;
using RetailPricing.Application.Interfaces;
using RetailPricing.Domain.Entities;
using RetailPricing.Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Text;

namespace RetailPricing.Infrastructure.Services
{
    public class PriceHistoryService : IPriceHistoryService
    {
        private readonly RetailPricingDbContext _context;
        public PriceHistoryService(RetailPricingDbContext context)
        {
            _context = context;
        }

        public async Task<IReadOnlyList<PriceHistory>> GetPriceHistoryAsync(string storeCode, string SKU)
        {
            Store? store = await _context.Stores.Where(s => s.StoreCode == storeCode).FirstOrDefaultAsync();

            if (store == null)
            {
                throw new InvalidOperationException("StoreCode not found");
            }

            Product? product = await _context.Products.Where(p => p.SKU == SKU).FirstOrDefaultAsync() ?? throw new InvalidOperationException("StoreCode not found");

            StorePrice? storePrice = await _context.StorePrices.Where(sp => sp.StoreId == store.Id && sp.ProductId == product.Id).FirstOrDefaultAsync();

            if (storePrice == null)
            {
                throw new InvalidOperationException("StorePrice Not found");
            }

            IReadOnlyList<PriceHistory> priceHistories = (IReadOnlyList<PriceHistory>)await _context.PriceHistories.Where(ph => ph.StorePriceId == storePrice.Id).ToListAsync();

            return priceHistories;
        }
    }
}
