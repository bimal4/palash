using PalashEnterprise.Application.DTOs.Supplier;
using PalashEnterprise.Application.Interfaces.Repositories.Supplier;
using PalashEnterprise.Application.Interfaces.Services.Supplier;
using System.Linq;
using System.Threading.Tasks;

namespace PalashEnterprise.Application.Services.Supplier
{
    public class SupplierService : ISupplierService
    {
        private readonly ISupplierRepository _repository;

        public SupplierService(ISupplierRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<SupplierListItem>> GetAllAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<SupplierRegisterResponse> RegisterAsync(SupplierRegisterRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.SupplierName))
                return new SupplierRegisterResponse { Success = false, Message = "Supplier / firm name is required." };

            //if (string.IsNullOrWhiteSpace(request.ContactPerson))
            //    return new SupplierRegisterResponse { Success = false, Message = "Contact person is required." };

            if (string.IsNullOrWhiteSpace(request.Mobile))
                return new SupplierRegisterResponse { Success = false, Message = "Mobile number is required." };

            if (string.IsNullOrWhiteSpace(request.Address))
                return new SupplierRegisterResponse { Success = false, Message = "Address is required." };

            // 1. Insert the supplier header row (ENT_tblSupplier)
            var supplierId = await _repository.InsertSupplierAsync(request);

            if (supplierId <= 0)
                return new SupplierRegisterResponse { Success = false, Message = "Unable to save supplier." };

            // 2. Insert each dynamically-added Product Name + Product Image row
            //    (ENT_SupplierProductsReg_Trans), skipping blank rows.
            var validProducts = request.Products
                .Where(p => !string.IsNullOrWhiteSpace(p.ProductName))
                .ToList();

            foreach (var product in validProducts)
            {
                await _repository.InsertSupplierProductAsync(supplierId, product, request.CreatedBy);
            }

            return new SupplierRegisterResponse
            {
                Success = true,
                SupplierId = supplierId,
                Message = "Supplier registered successfully and is pending verification."
            };
        }
    }
}
