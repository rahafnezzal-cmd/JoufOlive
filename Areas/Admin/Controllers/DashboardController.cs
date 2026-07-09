using JoufOlive.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace JoufOlive.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class DashboardController : Controller
    {
        private readonly AppDbContext _context;

        public DashboardController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            ViewBag.Products = await _context.Products.CountAsync();
            ViewBag.Vendors = await _context.Vendors.CountAsync();
            ViewBag.Orders = await _context.Orders.CountAsync();
            ViewBag.Customers = await _context.Users.CountAsync();

            return View();
        }
    }
}