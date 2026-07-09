using JoufOlive.Data;
using JoufOlive.Models;
using JoufOlive.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace JoufOlive.Controllers
{
    [Authorize(Roles = "Customer")]
    public class OliveBookingsController : Controller
    {
        private readonly AppDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public OliveBookingsController(
            AppDbContext context,
            UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new CreateOliveBookingViewModel
            {
                BookingDate = DateTime.Today
            });
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateOliveBookingViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            // لا نمنع الحجز إلا إذا كان الموعد مؤكد أو مكتمل
            var exists = await _context.OliveBookings.AnyAsync(b =>
    b.BookingDate.Date == model.BookingDate.Date &&
    b.BookingTime == model.BookingTime &&
    b.Status == "Confirmed");

            if (exists)
            {
                ModelState.AddModelError("", "هذا الموعد تم تأكيده مسبقًا، الرجاء اختيار وقت آخر.");
                return View(model);
            }

            var user = await _userManager.GetUserAsync(User);

            if (user == null)
                return Unauthorized();

            var booking = new OliveBooking
            {
                CustomerId = user.Id,
                BookingDate = model.BookingDate,
                BookingTime = model.BookingTime,
                OliveWeightKg = model.OliveWeightKg,
                Phone = model.Phone,
                Notes = model.Notes,
                Status = "New"
            };

            _context.OliveBookings.Add(booking);
            await _context.SaveChangesAsync();

            TempData["Success"] = "تم إرسال طلب الحجز بنجاح، وسيتم مراجعته من قبل الإدارة.";

            return RedirectToAction(nameof(MyBookings));
        }

        public async Task<IActionResult> MyBookings()
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
                return Unauthorized();

            var bookings = await _context.OliveBookings
                .Where(x => x.CustomerId == user.Id)
                .OrderByDescending(x => x.BookingDate)
                .ToListAsync();

            return View(bookings);
        }
    }
}