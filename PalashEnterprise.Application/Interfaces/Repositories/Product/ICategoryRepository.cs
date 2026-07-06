using PalashEnterprise.Application.DTOs.Product;
using PalashEnterprise.Application.DTOs.User;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PalashEnterprise.Application.Interfaces.Repositories.Product
{
    public interface ICategoryRepository
    {
        Task<int> Insert(CategoryRequest request);
    }
}
