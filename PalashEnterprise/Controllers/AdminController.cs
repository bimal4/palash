using Microsoft.AspNetCore.Mvc;
using PalashEnterprise.Application.DTOs.Supplier;
using PalashEnterprise.Common.Models.Supplier;

namespace PalashEnterprise.Controllers
{
    public class AdminController : Controller
    {
        private readonly ILogger<AdminController> _logger;
        private readonly IHttpClientFactory _factory;
        private readonly IConfiguration _IConfiguration;
        public AdminController(ILogger<AdminController> logger, IHttpClientFactory factory, IConfiguration iConfiguration)
        {
            _logger = logger;
            _factory = factory;
            _IConfiguration = iConfiguration;
        }
        public IActionResult Dashboard()
        {
            return View();
        }

        public async Task<IActionResult> SuplyReg()
        {
            var client = _factory.CreateClient();
            var baseUrl = _IConfiguration["ApiSettings:BaseUrl"];

            var suppliers = new List<SupplierListItem>();

            try
            {
                var response = await client.GetAsync($"{baseUrl}api/Supplier");
                if (response.IsSuccessStatusCode)
                {
                    suppliers = await response.Content.ReadFromJsonAsync<List<SupplierListItem>>()
                                ?? new List<SupplierListItem>();
                }
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "Failed to load suppliers from the API for SuplyReg view.");
            }

            return View(suppliers);
        }

        // Receives the multipart/form-data post from SuplyReg.cshtml and
        // re-posts the same shape to the API, which does the real DB insert
        // and image save. Keeps the MVC site as a pure API client, same as
        // Login()/CreateCategory() already do for JSON requests.
        [HttpPost]
        [RequestSizeLimit(50_000_000)]
        public async Task<IActionResult> SaveSupplier([FromForm] SupplierUploadFormModel form)
        {
            var client = _factory.CreateClient();
            var baseUrl = _IConfiguration["ApiSettings:BaseUrl"];

            using var content = new MultipartFormDataContent();

            void AddText(string name, string? value) =>
                content.Add(new StringContent(value ?? string.Empty), name);

            AddText(nameof(form.SupplierName), form.SupplierName);
           // AddText(nameof(form.ContactPerson), form.ContactPerson);
            AddText(nameof(form.Mobile), form.Mobile);
            AddText(nameof(form.Email), form.Email);
            AddText(nameof(form.Gstin), form.Gstin);
            //AddText(nameof(form.DealsIn), form.DealsIn);
            AddText(nameof(form.Address), form.Address);
            AddText(nameof(form.City), form.City);
            AddText(nameof(form.State), form.State);
            AddText(nameof(form.PinCode), form.PinCode);
            AddText(nameof(form.Remarks), form.Remarks);

            for (var i = 0; i < form.ProductNames.Count; i++)
            {
                content.Add(new StringContent(form.ProductNames[i] ?? string.Empty), nameof(form.ProductNames));

                var image = i < form.ProductImages.Count ? form.ProductImages[i] : null;
                if (image is { Length: > 0 })
                {
                    var streamContent = new StreamContent(image.OpenReadStream());
                    streamContent.Headers.ContentType =
                        new System.Net.Http.Headers.MediaTypeHeaderValue(image.ContentType);
                    content.Add(streamContent, nameof(form.ProductImages), image.FileName);
                }
            }

            var response = await client.PostAsync($"{baseUrl}api/Supplier/Register", content);
            var payload = await response.Content.ReadAsStringAsync();

            return new ContentResult
            {
                Content = payload,
                ContentType = "application/json",
                StatusCode = (int)response.StatusCode
            };
        }

        public IActionResult ApprovalStatus()
        {
            return View();
        }

        public IActionResult AddUser()
        {
            return View();
        }

    }
}
