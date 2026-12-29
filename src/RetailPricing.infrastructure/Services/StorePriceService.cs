using Microsoft.EntityFrameworkCore;
using RetailPricing.Application.DTO.StorePrice;
using RetailPricing.Application.Interfaces;
using RetailPricing.Domain.Entities;
using RetailPricing.Infrastructure.Persistence;

namespace RetailPricing.Infrastructure.Services
{
    public class StorePriceService : IStorePriceService
    {
        private readonly RetailPricingDbContext _context;
        public StorePriceService(RetailPricingDbContext context) { 
            _context = context;
        }
        public async Task<StorePriceResponse> CreateStorePriceAsync(CreateStorePriceRequest request)
        {
            Product? product = await _context.Products.Where(p => p.SKU == request.SKU).FirstOrDefaultAsync();

            if (product == null)
            {
                throw new InvalidOperationException("Product not found");
            }

            if (!product.IsActive)
            {
                throw new InvalidOperationException("Product must be active");
            }

            Store? store = await _context.Stores.Where(s=>s.StoreCode == request.StoreCode).FirstOrDefaultAsync();
            if( store == null)
            {
                throw new InvalidOperationException("Store not found");
            }
            if (!store.IsActive)
            {
                throw new InvalidOperationException("Store must be active");
            }

            bool storePriceExists = await _context.StorePrices.AnyAsync(sp => sp.ProductId == product.Id && sp.StoreId == store.Id);

            if (storePriceExists)
            {
                throw new InvalidOperationException("Store Price Already exists");
            }

            (StorePrice storePrice, PriceHistory priceHistory) = StorePrice.Create(store.Id, product.Id, request.Price, request.ChangedBy);

            await _context.StorePrices.AddAsync(storePrice);
            await _context.PriceHistories.AddAsync(priceHistory);

            await _context.SaveChangesAsync();

            return new StorePriceResponse
            {
                Id = storePrice.Id,
                SKU = request.SKU,
                Price = storePrice.Price,
                StoreCode = request.StoreCode,
                CreatedAt = storePrice.CreatedAt,
                UpdatedAt = storePrice.UpdatedAt,
                RowVersion = storePrice.RowVersion
            };
            
        }

        public async Task<UpdateStorePriceResponse> UpdateStorePriceAsync(UpdateStorePriceRequest request)
        {
           StorePrice? storePrice = await _context.StorePrices.Where(sp=>sp.Id == request.StorePriceId).FirstOrDefaultAsync();
           if(storePrice == null)
           {
                throw new InvalidOperationException($"Store price {request.StorePriceId} not found");
           }

            Store store = await _context.Stores.Where(s => s.Id == storePrice.StoreId).FirstAsync();

            if (!store.IsActive)
            {
                throw new InvalidOperationException("Store is Inactive");
            }

            Product product = await _context.Products.Where(s => s.Id == storePrice.ProductId).FirstAsync();

            if (!product.IsActive)
            {
                throw new InvalidOperationException("Product must be active");
            }

            if(request.RowVersion is null || request.RowVersion.Length != 8)
            {
                throw new InvalidOperationException("Invalid RowVersion");
            }


            if (!storePrice.RowVersion.SequenceEqual(request.RowVersion))
            {
                throw new DbUpdateConcurrencyException(
                    "The price has already been modified.");
            }

            _context.Entry(storePrice).Property(sp=>sp.RowVersion).OriginalValue = request.RowVersion;

            PriceHistory? priceHistory =  storePrice.ChangePrice(request.Price, "System");


            if (priceHistory!=null)
            await _context.PriceHistories.AddAsync(priceHistory);

            await _context.SaveChangesAsync();

            return new UpdateStorePriceResponse
            {
                StoreCode = store.StoreCode,
                SKU = product.SKU,
                Price = storePrice.Price,
                RowVersion = storePrice.RowVersion
            };

        }

        public async Task<StorePriceResponse?> GetByIdAsync(Guid id)
        {
            return await _context.StorePrices
                .AsNoTracking()
                .Where(sp => sp.Id == id)
                .Select(sp => new StorePriceResponse
                {
                    Id = sp.Id,

                    SKU = _context.Products
                        .Where(p => p.Id == sp.ProductId)
                        .Select(p => p.SKU)
                        .FirstOrDefault()!,

                    StoreCode = _context.Stores
                        .Where(s => s.Id == sp.StoreId)
                        .Select(s => s.StoreCode)
                        .FirstOrDefault()!,

                    Price = sp.Price,
                    CreatedAt = sp.CreatedAt,
                    UpdatedAt = sp.UpdatedAt,
                    RowVersion = sp.RowVersion
                })
                .FirstOrDefaultAsync();
        }
        public async Task<IReadOnlyList<StorePriceResponse>> GetAllAsync()
        {
            return await _context.StorePrices
                .AsNoTracking()
                .Select(sp => new StorePriceResponse
                {
                    Id = sp.Id,

                    SKU = _context.Products
                        .Where(p => p.Id == sp.ProductId)
                        .Select(p => p.SKU)
                        .FirstOrDefault()!,

                    StoreCode = _context.Stores
                        .Where(s => s.Id == sp.StoreId)
                        .Select(s => s.StoreCode)
                        .FirstOrDefault()!,

                    Price = sp.Price,
                    CreatedAt = sp.CreatedAt,
                    UpdatedAt = sp.UpdatedAt,
                    RowVersion = sp.RowVersion
                })
                .ToListAsync();
        }
    }
}
