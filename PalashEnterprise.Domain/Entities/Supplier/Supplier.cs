using System;

namespace PalashEnterprise.Domain.Entities.Supplier
{
    public class Supplier
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string ContactPerson { get; set; } = "";
        public string Mobile { get; set; } = "";
        public string? Email { get; set; }
        public string? Gst { get; set; }
        public string? DealsIn { get; set; }
        public string Address { get; set; } = "";
        public string? City { get; set; }
        public string? State { get; set; }
        public string? PinCode { get; set; }
        public string? Remarks { get; set; }
        public bool IsActive { get; set; }
        public string CBy { get; set; } = "";
        public DateTime CDate { get; set; }
        public bool IsDelete { get; set; }
        public bool? IsVerify { get; set; }
    }
}
