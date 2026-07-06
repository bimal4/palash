using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PalashEnterprise.Application.DTOs.Product
{
    public class CategoryRequest
    {
        public string CategoryName { get; set; } = "";

        public string CreatedBy { get; set; } = "";

        public string IsActive { get; set; }

        public string Image { get; set; } = "";
    }
}
