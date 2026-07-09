namespace JoufOlive.Models
{
    public class VendorVendorType
    {
        public int VendorId { get; set; }
        public Vendor? Vendor { get; set; }

        public int VendorTypeId { get; set; }
        public VendorType? VendorType { get; set; }
    }
}