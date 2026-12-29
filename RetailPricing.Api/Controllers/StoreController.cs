using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using RetailPricing.Application.DTO.Store;
using RetailPricing.Application.Interfaces;

namespace RetailPricing.Api.Controllers
{
    [Route("api/Stores")]
    [ApiController]
    public class StoreController : ControllerBase
    {
        public readonly IStoreService _storeService;
        public StoreController(IStoreService StoreService) {
            _storeService = StoreService;
        }

        [HttpGet("{Id:Guid}")]
        public async Task<ActionResult<StoreResponse>> GetById(Guid Id)
        {
            if(Id == Guid.Empty)
            {
                return BadRequest("Invalid Id");
            }
            var resposne = await _storeService.GetStoreByIdAsync(Id);

            return Ok(resposne);
        }

        [HttpGet]
        public async Task<ActionResult<List<StoreResponse>>> GetAll()
        {
            return Ok(await _storeService.GetAllAsync());
        }

        [HttpPost]
        public async Task<ActionResult<StoreResponse>> CreateStore([FromBody]CreateStoreRequest request)
        {
           StoreResponse store = await _storeService.CreateStoreAsync(request);

            return CreatedAtRoute(new {Id=store.Id}, store);
        } 
    }
}
