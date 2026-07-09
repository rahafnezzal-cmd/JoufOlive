using JoufOlive.Data;
using JoufOlive.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace JoufOlive.Controllers
{
    public class CartController : Controller
    {
        private readonly AppDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public CartController(AppDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var cart = await GetCartAsync();
            return View(cart);
        }

        [HttpPost]
        public async Task<IActionResult> Add(int variantId, int quantity)
        {
            var cart = await GetCartAsync();

            var item = cart.Items.FirstOrDefault(i => i.ProductVariantId == variantId);

            if (item == null)
            {
                cart.Items.Add(new CartItem
                {
                    ProductVariantId = variantId,
                    Quantity = quantity
                });
            }
            else
            {
                item.Quantity += quantity;
            }

            await _context.SaveChangesAsync();

            var returnUrl = Request.Headers["Referer"].ToString();
            return !string.IsNullOrEmpty(returnUrl)
                ? Redirect(returnUrl)
                : RedirectToAction("Index", "Products");
        }

        [HttpPost]
        public async Task<IActionResult> BuyNow(int variantId, int quantity)
        {
            await Add(variantId, quantity);
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> Remove(int itemId)
        {
            var cart = await GetCartAsync();
            var item = cart.Items.FirstOrDefault(i => i.Id == itemId);

            if (item != null)
            {
                _context.CartItems.Remove(item);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Checkout()
        {
            var cart = await GetCartAsync();

            if (!cart.Items.Any())
                return RedirectToAction(nameof(Index));

            var user = await _userManager.GetUserAsync(User);

            var order = new Order
            {
                CustomerId = user!.Id,
                TotalAmount = cart.Items.Sum(i => i.ProductVariant.Price * i.Quantity),
                Status = "New"
            };

            foreach (var item in cart.Items)
            {
                order.Items.Add(new OrderItem
                {
                    ProductVariantId = item.ProductVariantId,
                    Quantity = item.Quantity,
                    UnitPrice = item.ProductVariant.Price
                });

                item.ProductVariant.Quantity -= item.Quantity;
            }

            _context.Orders.Add(order);
            _context.CartItems.RemoveRange(cart.Items);

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Success), new { id = order.Id });
        }

        public IActionResult Success(int id)
        {
            ViewBag.OrderId = id;
            return View();
        }

        private async Task<Cart> GetCartAsync()
        {
            var cartKey = await GetCartKeyAsync();

            var cart = await _context.Carts
                .Include(c => c.Items)
                    .ThenInclude(i => i.ProductVariant)
                        .ThenInclude(v => v.Product)
                .FirstOrDefaultAsync(c => c.CustomerId == cartKey);

            if (cart == null)
            {
                cart = new Cart { CustomerId = cartKey };
                _context.Carts.Add(cart);
                await _context.SaveChangesAsync();
            }

            return cart;
        }

        private async Task<string> GetCartKeyAsync()
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                var user = await _userManager.GetUserAsync(User);
                return user!.Id;
            }

            if (!Request.Cookies.TryGetValue("GuestCartId", out var guestId))
            {
                guestId = "guest-" + Guid.NewGuid();

                Response.Cookies.Append("GuestCartId", guestId, new CookieOptions
                {
                    Expires = DateTimeOffset.Now.AddDays(7),
                    HttpOnly = true
                });
            }

            return guestId;
        }
    }
}