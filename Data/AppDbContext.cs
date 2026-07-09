using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using JoufOlive.Models;

namespace JoufOlive.Data
{
    public class AppDbContext : IdentityDbContext<ApplicationUser>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Category> Categories { get; set; }
        public DbSet<Vendor> Vendors { get; set; }
        public DbSet<VendorType> VendorTypes { get; set; }
        public DbSet<VendorVendorType> VendorVendorTypes { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<ProductVariant> ProductVariants { get; set; }
        public DbSet<Cart> Carts { get; set; }
        public DbSet<OliveBooking> OliveBookings { get; set; }
        public DbSet<CartItem> CartItems { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<VendorVendorType>()
                .HasKey(vt => new { vt.VendorId, vt.VendorTypeId });

            modelBuilder.Entity<VendorVendorType>()
                .HasOne(vt => vt.Vendor)
                .WithMany(v => v.VendorVendorTypes)
                .HasForeignKey(vt => vt.VendorId);

            modelBuilder.Entity<VendorVendorType>()
                .HasOne(vt => vt.VendorType)
                .WithMany(t => t.VendorVendorTypes)
                .HasForeignKey(vt => vt.VendorTypeId);
            modelBuilder.Entity<Vendor>()
    .HasOne(v => v.User)
    .WithMany()
    .HasForeignKey(v => v.UserId)
    .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Product>()
    .HasOne(p => p.Category)
    .WithMany()
    .HasForeignKey(p => p.CategoryId)
    .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Product>()
                .HasOne(p => p.Vendor)
                .WithMany()
                .HasForeignKey(p => p.VendorId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ProductVariant>()
                .HasOne(v => v.Product)
                .WithMany(p => p.Variants)
                .HasForeignKey(v => v.ProductId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}