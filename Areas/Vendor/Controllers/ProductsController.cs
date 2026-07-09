using JoufOlive.Data;
using JoufOlive.Models;
using JoufOlive.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace JoufOlive.Areas.Vendor.Controllers
{
    [Area("Vendor")]
    [Authorize(Roles = "Vendor")]
    public class ProductsController : Controller
    {
        private readonly AppDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public ProductsController(AppDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var vendor = await GetCurrentVendorAsync();
            if (vendor == null) return Unauthorized();

            var products = await _context.Products
                .Include(p => p.Category)
                .Include(p => p.Variants)
                .Where(p => p.VendorId == vendor.Id)
                .ToListAsync();

            return View(products);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            return View(new CreateProductViewModel
            {
                Categories = await GetCategoriesAsync()
            });
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateProductViewModel model)
        {
            if (!ModelState.IsValid)
            {
                model.Categories = await GetCategoriesAsync();
                return View(model);
            }

            var vendor = await GetCurrentVendorAsync();
            if (vendor == null) return Unauthorized();

            var imageUrl = await SaveImageAsync(model.ImageFile);

            var product = new Product
            {
                Name = model.Name,
                Description = model.Description,
                ImageUrl = imageUrl,
                CategoryId = model.CategoryId,
                VendorId = vendor.Id,
                IsActive = true
            };

            _context.Products.Add(product);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Variants), new { id = product.Id });
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var vendor = await GetCurrentVendorAsync();
            if (vendor == null) return Unauthorized();

            var product = await _context.Products
                .FirstOrDefaultAsync(p => p.Id == id && p.VendorId == vendor.Id);

            if (product == null) return NotFound();

            var model = new CreateProductViewModel
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                CategoryId = product.CategoryId,
                Categories = await GetCategoriesAsync()
            };

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(CreateProductViewModel model)
        {
            if (!ModelState.IsValid)
            {
                model.Categories = await GetCategoriesAsync();
                return View(model);
            }

            var vendor = await GetCurrentVendorAsync();
            if (vendor == null) return Unauthorized();

            var product = await _context.Products
                .FirstOrDefaultAsync(p => p.Id == model.Id && p.VendorId == vendor.Id);

            if (product == null) return NotFound();

            product.Name = model.Name;
            product.Description = model.Description;
            product.CategoryId = model.CategoryId;

            var newImageUrl = await SaveImageAsync(model.ImageFile);
            if (!string.IsNullOrEmpty(newImageUrl))
            {
                product.ImageUrl = newImageUrl;
            }

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var vendor = await GetCurrentVendorAsync();
            if (vendor == null) return Unauthorized();

            var product = await _context.Products
                .Include(p => p.Variants)
                .FirstOrDefaultAsync(p => p.Id == id && p.VendorId == vendor.Id);

            if (product == null) return NotFound();

            _context.ProductVariants.RemoveRange(product.Variants);
            _context.Products.Remove(product);

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Variants(int id)
        {
            var vendor = await GetCurrentVendorAsync();
            if (vendor == null) return Unauthorized();

            var product = await _context.Products
                .Include(p => p.Variants)
                .Include(p => p.Category)
                .FirstOrDefaultAsync(p => p.Id == id && p.VendorId == vendor.Id);

            if (product == null) return NotFound();

            return View(product);
        }

        [HttpGet]
        public async Task<IActionResult> AddVariant(int productId)
        {
            var vendor = await GetCurrentVendorAsync();
            if (vendor == null) return Unauthorized();

            var productExists = await _context.Products
                .AnyAsync(p => p.Id == productId && p.VendorId == vendor.Id);

            if (!productExists) return NotFound();

            return View(new CreateProductVariantViewModel
            {
                ProductId = productId
            });
        }

        [HttpPost]
        public async Task<IActionResult> AddVariant(CreateProductVariantViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var vendor = await GetCurrentVendorAsync();
            if (vendor == null) return Unauthorized();

            var productExists = await _context.Products
                .AnyAsync(p => p.Id == model.ProductId && p.VendorId == vendor.Id);

            if (!productExists) return NotFound();

            var variant = new ProductVariant
            {
                ProductId = model.ProductId,
                Size = model.Size,
                Price = model.Price,
                Quantity = model.Quantity
            };

            _context.ProductVariants.Add(variant);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Variants), new { id = model.ProductId });
        }
        [HttpGet]
        public async Task<IActionResult> EditVariant(int id)
        {
            var vendor = await GetCurrentVendorAsync();
            if (vendor == null) return Unauthorized();

            var variant = await _context.ProductVariants
                .Include(v => v.Product)
                .FirstOrDefaultAsync(v => v.Id == id && v.Product!.VendorId == vendor.Id);

            if (variant == null) return NotFound();

            var model = new CreateProductVariantViewModel
            {
                ProductId = variant.ProductId,
                Size = variant.Size,
                Price = variant.Price,
                Quantity = variant.Quantity
            };

            ViewBag.VariantId = variant.Id;

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> EditVariant(int id, CreateProductVariantViewModel model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.VariantId = id;
                return View(model);
            }

            var vendor = await GetCurrentVendorAsync();
            if (vendor == null) return Unauthorized();

            var variant = await _context.ProductVariants
                .Include(v => v.Product)
                .FirstOrDefaultAsync(v => v.Id == id && v.Product!.VendorId == vendor.Id);

            if (variant == null) return NotFound();

            variant.Size = model.Size;
            variant.Price = model.Price;
            variant.Quantity = model.Quantity;

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Variants), new { id = variant.ProductId });
        }

        [HttpPost]
        public async Task<IActionResult> DeleteVariant(int id)
        {
            var vendor = await GetCurrentVendorAsync();
            if (vendor == null) return Unauthorized();

            var variant = await _context.ProductVariants
                .Include(v => v.Product)
                .FirstOrDefaultAsync(v => v.Id == id && v.Product!.VendorId == vendor.Id);

            if (variant == null) return NotFound();

            var productId = variant.ProductId;

            _context.ProductVariants.Remove(variant);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Variants), new { id = productId });
        }
        private async Task<JoufOlive.Models.Vendor?> GetCurrentVendorAsync()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return null;

            return await _context.Vendors
                .FirstOrDefaultAsync(v => v.UserId == user.Id);
        }

        private async Task<List<SelectListItem>> GetCategoriesAsync()
        {
            return await _context.Categories
                .Select(c => new SelectListItem
                {
                    Value = c.Id.ToString(),
                    Text = c.Name
                })
                .ToListAsync();
        }

        private async Task<string?> SaveImageAsync(IFormFile? imageFile)
        {
            if (imageFile == null || imageFile.Length == 0)
                return null;

            var uploadsFolder = Path.Combine(
                Directory.GetCurrentDirectory(),
                "wwwroot",
                "uploads",
                "products"
            );

            if (!Directory.Exists(uploadsFolder))
                Directory.CreateDirectory(uploadsFolder);

            var fileName = Guid.NewGuid() + Path.GetExtension(imageFile.FileName);
            var filePath = Path.Combine(uploadsFolder, fileName);

            using var stream = new FileStream(filePath, FileMode.Create);
            await imageFile.CopyToAsync(stream);

            return "/uploads/products/" + fileName;
        }
    }
}