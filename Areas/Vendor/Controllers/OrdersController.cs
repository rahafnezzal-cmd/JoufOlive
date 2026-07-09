using JoufOlive.Data;
using JoufOlive.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace JoufOlive.Areas.Vendor.Controllers
{
    [Area("Vendor")]
    [Authorize(Roles = "Vendor")]
    public class OrdersController : Controller
    {
        private readonly AppDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public OrdersController(AppDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var vendor = await GetCurrentVendorAsync();
            if (vendor == null) return Unauthorized();

            var orderItems = await _context.OrderItems
                .Include(i => i.Order).ThenInclude(o => o.Customer)
                .Include(i => i.ProductVariant).ThenInclude(v => v.Product)
                .Where(i => i.ProductVariant.Product.VendorId == vendor.Id)
                .OrderByDescending(i => i.Order.CreatedAt)
                .ToListAsync();

            return View(orderItems);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateStatus(int orderId, string status)
        {
            var order = await _context.Orders.FindAsync(orderId);
            if (order == null) return NotFound();

            order.Status = status;
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        private async Task<JoufOlive.Models.Vendor?> GetCurrentVendorAsync()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return null;

            return await _context.Vendors.FirstOrDefaultAsync(v => v.UserId == user.Id);
        }
    }
}