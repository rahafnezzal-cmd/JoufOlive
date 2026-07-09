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
    public class DashboardController : Controller
    {
        private readonly AppDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public DashboardController(AppDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);

            var vendor = await _context.Vendors
                .FirstOrDefaultAsync(v => v.UserId == user!.Id);

            if (vendor == null)
                return Unauthorized();

            var products = await _context.Products
                .Include(p => p.Variants)
                .Where(p => p.VendorId == vendor.Id)
                .ToListAsync();

            var soldItems = await _context.OrderItems
                .Include(i => i.ProductVariant)
                    .ThenInclude(v => v.Product)
                .Where(i => i.ProductVariant.Product.VendorId == vendor.Id)
                .ToListAsync();

            var soldByProduct = soldItems
                .GroupBy(i => i.ProductVariant.ProductId)
                .ToDictionary(
                    g => g.Key,
                    g => g.Sum(x => x.Quantity)
                );

            ViewBag.ProductsCount = products.Count;
            ViewBag.RemainingQuantity = products.Sum(p => p.Variants.Sum(v => v.Quantity));
            ViewBag.SoldQuantity = soldItems.Sum(i => i.Quantity);
            ViewBag.OrdersCount = soldItems.Select(i => i.OrderId).Distinct().Count();
            ViewBag.Products = products;
            ViewBag.SoldByProduct = soldByProduct;

            return View();
        }
    }
}