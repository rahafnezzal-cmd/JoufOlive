using System.ComponentModel.DataAnnotations;

namespace JoufOlive.Models
{
    public class ProductVariant
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Size { get; set; } = string.Empty;

        [Range(0, 100000)]
        public decimal Price { get; set; }

        [Range(0, 100000)]
        public int Quantity { get; set; }

        public int ProductId { get; set; }
        public Product? Product { get; set; }
    }
}