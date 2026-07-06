using PalashEnterprise.Application.DTOs.Product;
using PalashEnterprise.Application.DTOs.User;
using PalashEnterprise.Application.Interfaces.Repositories.Product;
using PalashEnterprise.Application.Interfaces.Repositories.User;
using PalashEnterprise.Application.Interfaces.Services.Product;
using PalashEnterprise.Application.Interfaces.Services.User;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PalashEnterprise.Application.Services.Product
{
    public class CategoryService : ICategory
    {
        private readonly ICategoryRepository _repository;

        public CategoryService(ICategoryRepository repository)
        {
            _repository = repository;
        }
        //public async Task<int> LoginAsync(CategoryRequest request)
        //{
        //    return await _repository.LoginAsync(request);
        //}

        public async Task<int> InsertAsync(CategoryRequest request)
        {
            return await _repository.Insert(request);
        }
    }
}
