using RetailPricing.Application.DTO.Products;
using System;
using System.Collections.Generic;
using System.Text;

namespace RetailPricing.Application.Interfaces
{
    public interface IProductService
    {
        Task<ProductResponse> CreateAsync(CreateProductRequest request);
        Task<ProductResponse?> GetByIdAsync(Guid id);
        Task<IReadOnlyList<ProductResponse>> GetAllAsync();
    }
}
