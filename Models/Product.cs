using System.ComponentModel.DataAnnotations;

namespace JoufOlive.Models
{
    public class Product
    {
        public int Id { get; set; }

        [Required]
        [StringLength(150)]
        public string Name { get; set; } = string.Empty;

        [StringLength(1000)]
        public string? Description { get; set; }

        public string? ImageUrl { get; set; }

        public bool IsActive { get; set; } = true;
        public bool IsFeatured { get; set; } = false;

        public int CategoryId { get; set; }
        public Category? Category { get; set; }

        public int VendorId { get; set; }
        public Vendor? Vendor { get; set; }

        public List<ProductVariant> Variants { get; set; } = new();
    }
}