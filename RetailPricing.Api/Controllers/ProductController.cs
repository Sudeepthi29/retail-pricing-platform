using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using RetailPricing.Application.DTO.Products;
using RetailPricing.Application.Interfaces;
using System.Net;

namespace RetailPricing.Api.Controllers
{
    [Route("api/Products")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly IProductService _productService;
        public ProductController(IProductService productService) {
            _productService = productService;
        }

        [HttpGet("{id:Guid}")]
        public async Task<ActionResult<ProductResponse?>> GetProductById(Guid id)
        {
            if(id == Guid.Empty)
            {
                return BadRequest("Invalid Product Id");
            }
            ProductResponse? response = await _productService.GetByIdAsync(id);

            if(response == null)
            {
                return NotFound("Id Doesn't Exist");
            }

            return Ok(response);
        }

        [HttpGet]
        public async Task<ActionResult<IReadOnlyList<ProductResponse>>> GetAllProductsAsync()
        {
          return Ok(await _productService.GetAllAsync());
        }

        [HttpPost]
        public async Task<ActionResult<ProductResponse>> CreateProductAsync([FromBody]CreateProductRequest request)
        {

            var ProductResponse = await _productService.CreateAsync(request);
            return CreatedAtAction(nameof(GetProductById), new { id = ProductResponse.Id }, ProductResponse);

            
        }
    }
}
