using PalashEnterprise.Application.DTOs.Product;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PalashEnterprise.Application.Interfaces.Services.Product
{
    public interface ICategory
    {
       
        Task<int> InsertAsync(CategoryRequest request);
    }
}
