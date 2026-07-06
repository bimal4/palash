using Microsoft.AspNetCore.Mvc;
using PalashEnterprise.Application.DTOs.Product;
using PalashEnterprise.Application.Interfaces.Services.Product;

namespace PalashEnterprise.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        

        private readonly ICategory _service;

        public ProductController(ICategory service)
        {
            _service = service;
        }

        [HttpPost("Category")]
        public async Task<IActionResult> InsCategory([FromBody] CategoryRequest request)
        {
            var result = await _service.InsertAsync(request);

            return Ok(result);
        }
    }
}

