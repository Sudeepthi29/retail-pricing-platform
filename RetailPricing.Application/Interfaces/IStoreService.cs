using RetailPricing.Application.DTO.Store;
using System;
using System.Collections.Generic;
using System.Text;

namespace RetailPricing.Application.Interfaces
{
    public interface IStoreService
    {
        public  Task<StoreResponse> CreateStoreAsync(CreateStoreRequest request);
        public Task<StoreResponse?> GetStoreByIdAsync(Guid Id);
        public Task<IReadOnlyList<StoreResponse>> GetAllAsync();
    }
}
