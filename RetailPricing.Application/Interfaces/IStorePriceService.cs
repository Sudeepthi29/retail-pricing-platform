using RetailPricing.Application.DTO.StorePrice;
using System;
using System.Collections.Generic;
using System.Text;

namespace RetailPricing.Application.Interfaces
{
    public interface IStorePriceService 
    {
        public Task<StorePriceResponse> CreateStorePriceAsync(CreateStorePriceRequest request);

        public Task<UpdateStorePriceResponse> UpdateStorePriceAsync(UpdateStorePriceRequest request);

        public Task<StorePriceResponse?> GetByIdAsync(Guid Id);

        public Task<IReadOnlyList<StorePriceResponse>> GetAllAsync();
    }
}
