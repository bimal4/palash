using Microsoft.AspNetCore.Mvc;
using PalashEnterprise.Application.DTOs.User;
using PalashEnterprise.Models;
using System.Diagnostics;

namespace PalashEnterprise.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IHttpClientFactory _factory;
        private readonly IConfiguration _IConfiguration;

        public HomeController(ILogger<HomeController> logger, IHttpClientFactory factory, IConfiguration iConfiguration)
        {
            _logger = logger;
            _factory = factory;
            _IConfiguration = iConfiguration;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginRequest request)
        {
            var client = _factory.CreateClient();
            var baseUrl = _IConfiguration["ApiSettings:BaseUrl"];
            var response = await client.PostAsJsonAsync(
                 $"{baseUrl}api/User/login",request);

            var result = await response.Content.ReadFromJsonAsync<LoginResponse>();

            return Json(result);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
