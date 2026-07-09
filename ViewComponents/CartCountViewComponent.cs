using JoufOlive.Data;
using JoufOlive.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace JoufOlive.ViewComponents
{
    public class CartCountViewComponent : ViewComponent
    {
        private readonly AppDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public CartCountViewComponent(AppDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            if (!User.Identity?.IsAuthenticated ?? true)
                return View(0);

            var user = await _userManager.GetUserAsync(HttpContext.User);

            var count = await _context.Carts
                .Where(c => c.CustomerId == user!.Id)
                .SelectMany(c => c.Items)
                .SumAsync(i => i.Quantity);

            return View(count);
        }
    }
}