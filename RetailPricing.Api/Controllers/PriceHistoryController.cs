using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RetailPricing.Application.Interfaces;
using RetailPricing.Domain.Entities;
using RetailPricing.Infrastructure.Services;

namespace RetailPricing.Api.Controllers
{
    [Route("api/price-histories")]
    [ApiController]
    public class PriceHistoryController(IPriceHistoryService priceHistoryService) : ControllerBase
    {
        private readonly IPriceHistoryService _priceHistoryservice = priceHistoryService;

        [HttpGet("store/{storeCode}/product/{SKU}")]
        public async Task<ActionResult<IReadOnlyList<PriceHistory>>> GetPriceHistoriesAsync(string storeCode, string SKU)
        {
            return Ok(await _priceHistoryservice.GetPriceHistoryAsync(storeCode, SKU));
        }
    }
}
