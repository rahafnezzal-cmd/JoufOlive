using System.ComponentModel.DataAnnotations;

namespace JoufOlive.Models
{
    public class Vendor
    {
        public int Id { get; set; }

        [Required]
        [StringLength(150)]
        public string Name { get; set; } = string.Empty;

        [StringLength(100)]
        public string? City { get; set; }

        [StringLength(20)]
        public string? Phone { get; set; }

        [EmailAddress]
        [StringLength(150)]
        public string? Email { get; set; }

        [StringLength(1000)]
        public string? Description { get; set; }

        public string? LogoUrl { get; set; }
        public string? CoverImageUrl { get; set; }

        public List<VendorVendorType> VendorVendorTypes { get; set; } = new();
        public string? UserId { get; set; }

        public ApplicationUser? User { get; set; }
    }
}