using Microsoft.AspNetCore.Mvc;
using RetailPricing.Application.DTO.StorePrice;
using RetailPricing.Application.Interfaces;
using RetailPricing.Domain.Entities;

namespace RetailPricing.Api.Controllers
{
    [Route("api/store-prices")]
    [ApiController]
    public class StorePriceController : ControllerBase
    {
        private readonly IStorePriceService _storePriceService;
        public StorePriceController(IStorePriceService storePriceService)
        {
            _storePriceService = storePriceService;
        }

        [HttpGet("{Id:Guid}")]
        public async Task<ActionResult<StorePriceResponse>> GetStorePriceAsync(Guid Id)
        {
            var response = await _storePriceService.GetByIdAsync(Id);

            if (response == null)
            {
                return NotFound("Store price not found");
            }

            return Ok(response);
        }

        [HttpGet]
        public async Task<ActionResult<IReadOnlyList<StorePriceResponse>>> GetAllByAsync()
        {
           return Ok( await _storePriceService.GetAllAsync());
        }

        [HttpPost]
        public async Task<ActionResult<StorePriceResponse>> CreateStorePriceAsync([FromBody] CreateStorePriceRequest request)
        {
           StorePriceResponse storePrice =  await _storePriceService.CreateStorePriceAsync(request);

            return CreatedAtAction(nameof(GetStorePriceAsync), new { storePrice.Id }, storePrice);
        }

        [HttpPut]
        public async Task<ActionResult<UpdateStorePriceResponse>> UpdateStorePriceResponseAsync(UpdateStorePriceRequest request)
        {
            return Ok(await _storePriceService.UpdateStorePriceAsync(request));
        }
    }
}
