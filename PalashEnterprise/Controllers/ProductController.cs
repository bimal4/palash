using Microsoft.AspNetCore.Mvc;
using PalashEnterprise.Application.DTOs.Product;

namespace PalashEnterprise.Controllers
{
    public class ProductController : Controller
    {
        private readonly ILogger<AdminController> _logger;
        private readonly IHttpClientFactory _factory;
        private readonly IConfiguration _IConfiguration;
        public IActionResult Category()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateCategory(CategoryRequest model)
        {
            //if (!ModelState.IsValid)
            //    return View(model);

            model.CreatedBy = "Admin";
            model.Image = "demo.jpg";

            var client = _factory.CreateClient();
            var baseUrl = _IConfiguration["ApiSettings:BaseUrl"];
            var api = $"{baseUrl}api/Product/Category";
            var response = await client.PostAsJsonAsync(
                 $"{baseUrl}api/Product/Category", model);
            //var response = await client.PostAsJsonAsync(
            //    "https://localhost:7042/api/category",
            //    model);

            if (response.IsSuccessStatusCode)
            {
                TempData["Success"] = "Category added successfully.";
                return RedirectToAction(nameof(Category));
            }

            TempData["Error"] = "Unable to save category.";
            return View(model);
        }
        public IActionResult SubCategory()
        {
            return View();
        }

        public IActionResult Product()
        {
            return View();
        }

        public IActionResult Unit()
        {
            return View();
        }
        public IActionResult PackSize()
        {
            return View();
        }

       


    }
}
