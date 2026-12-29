using Microsoft.EntityFrameworkCore;
using RetailPricing.Application.DTO.Products;
using RetailPricing.Application.DTO.Store;
using RetailPricing.Application.Interfaces;
using RetailPricing.Domain.Entities;
using RetailPricing.Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Text;

namespace RetailPricing.Infrastructure.Services
{
    public class StoreService : IStoreService
    {
        private readonly RetailPricingDbContext _context;
        public StoreService(RetailPricingDbContext context) {
            _context = context;
        }
        public async Task<StoreResponse> CreateStoreAsync(CreateStoreRequest request)
        {
            bool isStoreExists = await _context.Stores.AnyAsync(s => s.StoreCode == request.StoreCode);

            if (isStoreExists) {
                throw new InvalidOperationException("Store Already exist");
            }

            Store store = new Store(request.StoreCode,request.Name,request.Address);

            await _context.Stores.AddAsync(store);

            await _context.SaveChangesAsync();

            return new StoreResponse
            {
                Id = store.Id,
                StoreCode = store.StoreCode,
                Name = store.Name,
                Address = store.Address,
                IsActive = store.IsActive,
                CreatedAt = store.CreatedAt,
            };
        }

        public async Task<IReadOnlyList<StoreResponse>> GetAllAsync()
        {
            List<Store> stores = await _context.Stores.AsNoTracking().ToListAsync();
            List<StoreResponse> result = new List<StoreResponse>();
            foreach (var store in stores)
            {
                result.Add(new StoreResponse
                {
                    Id = store.Id,
                    StoreCode = store.StoreCode,
                    Name = store.Name,
                    Address = store.Address,
                    IsActive = store.IsActive,
                    CreatedAt = store.CreatedAt,
                });
            }
            return result;
        }

        public async Task<StoreResponse?> GetStoreByIdAsync(Guid Id)
        {
            Store? store = await _context.Stores.FirstOrDefaultAsync(s => s.Id == Id);
            if (store == null)
                return null;
            return new StoreResponse
            {
                Id = store.Id,
                StoreCode = store.StoreCode,
                Name = store.Name,
                Address = store.Address,
                IsActive = store.IsActive,
                CreatedAt = store.CreatedAt,
            };

        }
    }
}
