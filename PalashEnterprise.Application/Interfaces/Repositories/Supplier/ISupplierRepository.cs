using PalashEnterprise.Application.DTOs.Supplier;
using System.Threading.Tasks;

namespace PalashEnterprise.Application.Interfaces.Repositories.Supplier
{
    public interface ISupplierRepository
    {
  
        Task<int> InsertSupplierAsync(SupplierRegisterRequest request);

    
        Task InsertSupplierProductAsync(int supplierId, SupplierProductItem product, int createdBy);

        Task<IEnumerable<SupplierListItem>> GetAllAsync();
    }
}
