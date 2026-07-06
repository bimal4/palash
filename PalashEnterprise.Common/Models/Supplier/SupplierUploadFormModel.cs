using Microsoft.AspNetCore.Http;
using System.Collections.Generic;

namespace PalashEnterprise.Common.Models.Supplier
{
   
    public class SupplierUploadFormModel
    {
        public string SupplierName { get; set; } = "";
        //public string ContactPerson { get; set; } = "";
        public string Mobile { get; set; } = "";
        public string? Email { get; set; }
        public string? Gstin { get; set; }
        //public string? DealsIn { get; set; }
        public string Address { get; set; } = "";
        public string? City { get; set; }
        public string? State { get; set; }
        public string? PinCode { get; set; }
        public string? Remarks { get; set; }

        public List<string> ProductNames { get; set; } = new();
        public List<IFormFile?> ProductImages { get; set; } = new();
    }
}
