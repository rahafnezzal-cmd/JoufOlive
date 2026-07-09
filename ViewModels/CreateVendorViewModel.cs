using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace JoufOlive.ViewModels
{
    public class CreateVendorViewModel
    {
        [Required]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string Password { get; set; } = string.Empty;

        [Required]
        public string Name { get; set; } = string.Empty;

        public string? City { get; set; }
        public string? Phone { get; set; }
        public string? Description { get; set; }

        public List<int> SelectedVendorTypeIds { get; set; } = new();

        public List<SelectListItem> VendorTypes { get; set; } = new();
    }
}