using System.ComponentModel.DataAnnotations;

namespace JoufOlive.Models
{
    public class VendorType
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        public List<VendorVendorType> VendorVendorTypes { get; set; } = new();
    }
}