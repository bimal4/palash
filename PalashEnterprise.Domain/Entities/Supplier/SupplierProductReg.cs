using System;

namespace PalashEnterprise.Domain.Entities.Supplier
{
    // Maps to ENT_SupplierProductsReg_Trans
    public class SupplierProductReg
    {
        public int Id { get; set; }
        public int SupplierId { get; set; }
        public string ProductName { get; set; } = "";
        public string ProductImageName { get; set; } = "";
        public string CBy { get; set; } = "";
        public DateTime CDate { get; set; }
        public bool IsActive { get; set; }
    }
}
