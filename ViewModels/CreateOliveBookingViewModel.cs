using System.ComponentModel.DataAnnotations;

namespace JoufOlive.ViewModels
{
    public class CreateOliveBookingViewModel
    {
        [Required]
        public DateTime BookingDate { get; set; }

        [Required]
        public string BookingTime { get; set; } = string.Empty;

        [Required]
        [Range(1, 100000)]
        public int OliveWeightKg { get; set; }

        [Required]
        [StringLength(20)]
        public string Phone { get; set; } = string.Empty;

        [StringLength(1000)]
        public string? Notes { get; set; }
    }
}