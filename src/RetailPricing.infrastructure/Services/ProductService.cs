using Microsoft.EntityFrameworkCore;
using RetailPricing.Application.DTO.Products;
using RetailPricing.Application.Interfaces;
using RetailPricing.Infrastructure.Persistence;
using RetailPricing.Domain.Entities;
using System.Collections.Immutable;


namespace RetailPricing.Infrastructure.Services
{
    public class ProductService : IProductService
    {
        private readonly RetailPricingDbContext _Context;
        public ProductService(RetailPricingDbContext context) { 
            _Context = context;
        }
        public async Task<ProductResponse> CreateAsync(CreateProductRequest request)
        {
            bool SKUExists = await _Context.Products.AnyAsync<Product>(p => p.SKU == request.SKU);

            if (SKUExists)
            {
                throw new InvalidOperationException("SKU already exists");
            }
            Product product = new Product(request.SKU, request.Name, request.Description);

            await _Context.Products.AddAsync(product);

            await _Context.SaveChangesAsync();

            var response = new ProductResponse
            {
                Id = product.Id,
                SKU = product.SKU,
                Name = product.Name,
                Description = product.Description,
                IsActive = product.IsActive,
                CreatedAt = product.CreatedAt
            };

            return response;

        }

        public async Task<IReadOnlyList<ProductResponse>> GetAllAsync()
        {
            var products = await _Context.Products.AsNoTracking().ToListAsync();
            var response = new List<ProductResponse>();
            foreach (var product in products)
            {
                response.Add(new ProductResponse
                {
                    Id = product.Id,
                    SKU = product.SKU,
                    Name = product.Name,
                    Description = product.Description,
                    IsActive = product.IsActive,
                    CreatedAt = product.CreatedAt
                });        
            }
            return response;
        }

        public async Task<ProductResponse?> GetByIdAsync(Guid id)
        {
            Product? product = await _Context.Products.FirstOrDefaultAsync(p => p.Id == id);
            if (product == null)
            {
                return null;
            }

            return new ProductResponse
                {
                    Id = product.Id,
                    SKU = product.SKU,
                    Name = product.Name,
                    Description = product.Description,
                    IsActive = product.IsActive,
                    CreatedAt = product.CreatedAt
                };
        }
    }
}
