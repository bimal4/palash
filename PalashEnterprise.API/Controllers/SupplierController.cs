using Microsoft.AspNetCore.Mvc;
using PalashEnterprise.Application.DTOs.Supplier;
using PalashEnterprise.Application.Interfaces.Services.Common;
using PalashEnterprise.Application.Interfaces.Services.Supplier;
using PalashEnterprise.Common.Models.Supplier;

namespace PalashEnterprise.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SupplierController : ControllerBase
    {
        private readonly ISupplierService _service;
        private readonly IFileStorageService _fileStorage;

        public SupplierController(ISupplierService service, IFileStorageService fileStorage)
        {
            _service = service;
            _fileStorage = fileStorage;
        }

       
        [HttpPost("Register")]
        [RequestSizeLimit(50_000_000)] // ~50 MB total for the request (adjust as needed)
        public async Task<IActionResult> Register([FromForm] SupplierUploadFormModel form)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var request = new SupplierRegisterRequest
            {
                SupplierName = form.SupplierName,
                //ContactPerson = form.ContactPerson,
                Mobile = form.Mobile,
                Email = form.Email,
                Gstin = form.Gstin,
                //DealsIn = form.DealsIn,
                Address = form.Address,
                City = form.City,
                State = form.State,
                PinCode = form.PinCode,
                Remarks = form.Remarks,
                CreatedBy = 2 // TODO: replace with the logged-in user once auth is wired up
            };

          
            for (var i = 0; i < form.ProductNames.Count; i++)
            {
                var productName = form.ProductNames[i];
                if (string.IsNullOrWhiteSpace(productName))
                    continue;

                string imageFileName = "";
                var image = i < form.ProductImages.Count ? form.ProductImages[i] : null;

                if (image is { Length: > 0 })
                {
                    await using var stream = image.OpenReadStream();
                    imageFileName = await _fileStorage.SaveAsync(stream, image.FileName, "suppliers");
                }

                request.Products.Add(new SupplierProductItem
                {
                    ProductName = productName,
                    ProductImageName = imageFileName
                });
            }

            var result = await _service.RegisterAsync(request);

            return result.Success ? Ok(result) : BadRequest(result);
        }


        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var suppliers = await _service.GetAllAsync();
            return Ok(suppliers);
        }
    }
}
