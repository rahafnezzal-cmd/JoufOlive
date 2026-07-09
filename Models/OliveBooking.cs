using System.ComponentModel.DataAnnotations;

namespace JoufOlive.Models
{
    public class OliveBooking
    {
        public int Id { get; set; }

        public string CustomerId { get; set; } = string.Empty;
        public ApplicationUser Customer { get; set; } = null!;

        [Required]
        public DateTime BookingDate { get; set; }

        [Required]
        public string BookingTime { get; set; } = string.Empty;

        [Required]
        public int OliveWeightKg { get; set; }

        [Required]
        [StringLength(20)]
        public string Phone { get; set; } = string.Empty;

        [StringLength(1000)]
        public string? Notes { get; set; }

        public string Status { get; set; } = "New";
    }
}