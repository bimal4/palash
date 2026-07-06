using Dapper;
using PalashEnterprise.Application.DTOs.Supplier;
using PalashEnterprise.Application.Interfaces.Repositories.Supplier;
using PalashEnterprise.Persistence.Dapper;
using System.Data;
using System.Threading.Tasks;

namespace PalashEnterprise.Persistence.Repositories.Supplier
{
    public class SupplierRepository : ISupplierRepository
    {
        private readonly IDapperHelper _dapper;

        public SupplierRepository(IDapperHelper dapper)
        {
            _dapper = dapper;
        }

        public async Task<IEnumerable<SupplierListItem>> GetAllAsync()
        {
            var parameters = new DynamicParameters();

            return await _dapper.QueryAsync<SupplierListItem>(
                "USP_Supplier_GetAll",
                parameters,
                CommandType.StoredProcedure);
        }

        public async Task<int> InsertSupplierAsync(SupplierRegisterRequest request)
        {
            var parameters = new DynamicParameters();

            parameters.Add("@Name", request.SupplierName);
           // parameters.Add("@ContactPerson", request.ContactPerson);
            parameters.Add("@Mobile", request.Mobile);
            parameters.Add("@Email", request.Email);
            parameters.Add("@Gst", request.Gstin);
            //parameters.Add("@DealsIn", request.DealsIn);
            parameters.Add("@Address", request.Address);
            parameters.Add("@City", request.City);
            parameters.Add("@State", request.State);
            parameters.Add("@PinCode", request.PinCode);
            parameters.Add("@Remarks", request.Remarks);
            parameters.Add("@CreatedBy", request.CreatedBy);

            // USP_Supplier_Insert returns the newly created SupplierID (see
            // scripts/Supplier.sql) — same "return new id via QueryFirstOrDefaultAsync<int>"
            // pattern already used by USP_Category_Insert.
            var supplierId = await _dapper.QueryFirstOrDefaultAsync<int>(
                "USP_Supplier_Insert",
                parameters,
                CommandType.StoredProcedure);

            return supplierId;
        }

        public async Task InsertSupplierProductAsync(int supplierId, SupplierProductItem product, int createdBy)
        {
            var parameters = new DynamicParameters();

            parameters.Add("@SupplierID", supplierId);
            parameters.Add("@ProductName", product.ProductName);
            parameters.Add("@ProductImageName", product.ProductImageName);
            parameters.Add("@CreatedBy", createdBy);

            await _dapper.ExecuteAsync(
                "USP_SupplierProduct_Insert",
                parameters,
                CommandType.StoredProcedure);
        }
    }
}
