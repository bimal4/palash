using Microsoft.AspNetCore.Http;
using PalashEnterprise.Application.DTOs.User;
using Microsoft.AspNetCore.Mvc;
using PalashEnterprise.Application.Interfaces.Services.User;

namespace PalashEnterprise.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUserService _service;

        public UserController(IUserService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetUsers()
        {
            var result = await _service.GetUsersAsync();

            return Ok(result);
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginRequest request)
        {
            var result = await _service.LoginAsync(request);

            return Ok(result);
        }
    }
}
