using PalashEnterprise.Application.DTOs.Supplier;
using System.Threading.Tasks;

namespace PalashEnterprise.Application.Interfaces.Services.Supplier
{
    public interface ISupplierService
    {
        Task<SupplierRegisterResponse> RegisterAsync(SupplierRegisterRequest request);

        Task<IEnumerable<SupplierListItem>> GetAllAsync();
    }
}
