using System.ComponentModel.DataAnnotations;

namespace JoufOlive.ViewModels
{
    public class CreateProductVariantViewModel
    {
        public int ProductId { get; set; }

        [Required]
        [StringLength(100)]
        public string Size { get; set; } = string.Empty;

        [Range(0, 100000)]
        public decimal Price { get; set; }

        [Range(0, 100000)]
        public int Quantity { get; set; }
    }
}