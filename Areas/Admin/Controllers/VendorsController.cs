using JoufOlive.Data;
using JoufOlive.Models;
using JoufOlive.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace JoufOlive.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class VendorsController : Controller
    {
        private readonly AppDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public VendorsController(AppDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var vendors = await _context.Vendors
                .Include(v => v.VendorVendorTypes)
                .ThenInclude(vt => vt.VendorType)
                .ToListAsync();

            return View(vendors);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            return View(new CreateVendorViewModel
            {
                VendorTypes = await GetVendorTypesAsync()
            });
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateVendorViewModel model)
        {
            if (!ModelState.IsValid)
            {
                model.VendorTypes = await GetVendorTypesAsync();
                return View(model);
            }

            var user = new ApplicationUser
            {
                UserName = model.Email,
                Email = model.Email,
                FullName = model.Name,
                EmailConfirmed = true
            };

            var result = await _userManager.CreateAsync(user, model.Password);

            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                    ModelState.AddModelError("", error.Description);

                model.VendorTypes = await GetVendorTypesAsync();
                return View(model);
            }

            await _userManager.AddToRoleAsync(user, "Vendor");

            var vendor = new JoufOlive.Models.Vendor
            {
                Name = model.Name,
                City = model.City,
                Phone = model.Phone,
                Description = model.Description,
                Email = model.Email,
                UserId = user.Id
            };

            _context.Vendors.Add(vendor);
            await _context.SaveChangesAsync();

            foreach (var typeId in model.SelectedVendorTypeIds)
            {
                _context.VendorVendorTypes.Add(new VendorVendorType
                {
                    VendorId = vendor.Id,
                    VendorTypeId = typeId
                });
            }

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        private async Task<List<SelectListItem>> GetVendorTypesAsync()
        {
            return await _context.VendorTypes
                .Select(t => new SelectListItem
                {
                    Value = t.Id.ToString(),
                    Text = t.Name
                })
                .ToListAsync();
        }
    }
}