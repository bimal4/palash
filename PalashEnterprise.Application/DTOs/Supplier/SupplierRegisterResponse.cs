namespace PalashEnterprise.Application.DTOs.Supplier
{
    public class SupplierRegisterResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; } = "";
        public int SupplierId { get; set; }
    }
}
