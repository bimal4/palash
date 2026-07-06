using Dapper;
using PalashEnterprise.Application.DTOs.Product;
using PalashEnterprise.Application.Interfaces.Repositories.Product;
using PalashEnterprise.Persistence.Dapper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PalashEnterprise.Persistence.Repositories.Product
{
    public class CategoryRepository: ICategoryRepository
    {
        private readonly IDapperHelper _dapper;

        public CategoryRepository(IDapperHelper dapper)
        {
            _dapper = dapper;
        }

        public async Task<int> Insert(CategoryRequest request)
        {
            var parameters = new DynamicParameters();

            parameters.Add("@CategoryName", request.CategoryName);
            parameters.Add("@CreatedBy", request.CreatedBy);
            parameters.Add("@IsActive", request.IsActive);
            parameters.Add("@Image", request.Image);

            var result = await _dapper.QueryFirstOrDefaultAsync<int>(
                "USP_Category_Insert",
                parameters,
                CommandType.StoredProcedure);

            return result;
        }
    }
}
