using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PalashEnterprise.Application.DTOs.Supplier
{
    public class SupplierListItem
    {
        public int Id { get; set; }
        public string SupplierName { get; set; } = "";
      
        public string Mobile { get; set; } = "";
    
        public string? State { get; set; }
        public DateTime CDate { get; set; }
        public int ProductCount { get; set; }

        public string Status { get; set; } = "";
    }
}
