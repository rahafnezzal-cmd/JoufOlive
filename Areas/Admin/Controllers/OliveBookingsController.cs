using JoufOlive.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace JoufOlive.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class OliveBookingsController : Controller
    {
        private readonly AppDbContext _context;

        public OliveBookingsController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var bookings = await _context.OliveBookings
                .Include(b => b.Customer)
                .OrderByDescending(b => b.BookingDate)
                .ToListAsync();

            return View(bookings);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateStatus(int id, string status)
        {
            var booking = await _context.OliveBookings.FindAsync(id);

            if (booking == null)
                return NotFound();

            booking.Status = status;

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
    }
}