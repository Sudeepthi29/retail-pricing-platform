using RetailPricing.Domain.Entities;

namespace RetailPricing.Application.Interfaces
{
    public interface IPriceHistoryService
    {
        public Task<IReadOnlyList<PriceHistory>> GetPriceHistoryAsync(String storeCode, String SKU);
    }
}
