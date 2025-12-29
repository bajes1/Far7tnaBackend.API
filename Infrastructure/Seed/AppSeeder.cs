using Far7tnaBackend.Api.Domain.Entities;
using Far7tnaBackend.Domain.Entities;
using Far7tnaBackend.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace Far7tnaBackend.Infrastructure.Seed
{
    public static class AppSeeder
    {
        public static async Task SeedAsync(AppDbContext db, IPasswordHasher<User> hasher)
        {
            // لو في Users، اعتبر الداتا موجودة
            if (await db.Users.AnyAsync())
                return;
            // ========== USERS ==========
            var admin = new User
            {
                FullName = "Platform Admin",
                Email = "admin@far7tna.com",
                Phone = "0590000001",
                PasswordHash = hasher.HashPassword(null!, "Admin123!"),
                Role = "Admin"
            };
            var vendorUser1 = new User
            {
                FullName = "Vendor One",
                Email = "vendor1@far7tna.com",
                Phone = "0590000002",
                PasswordHash = hasher.HashPassword(null!, "Vendor123!"),
                Role = "Vendor"
            };
            var vendorUser2 = new User
            {
                FullName = "Vendor Two",
                Email = "vendor2@far7tna.com",
                Phone = "0590000003",
                PasswordHash = hasher.HashPassword(null!, "Vendor123!"),
                Role = "Vendor"
            };
            var customer = new User
            {
                FullName = "Test Customer",
                Email = "customer@far7tna.com",
                Phone = "0590000004",
                PasswordHash = hasher.HashPassword(null!, "Customer123!"),
                Role = "Customer"
            };
            
            db.Users.AddRange(admin, vendorUser1, vendorUser2, customer);
            await db.SaveChangesAsync();

            // ========== CATEGORIES ==========
            var cat1 = new Category { NameEn = "Wedding Halls", Slug = "halls", IsActive = true };
            var cat2 = new Category { NameEn = "Photography", Slug = "photography", IsActive = true };
            var cat3 = new Category { NameEn = "Flowers", Slug = "flowers", IsActive = true };
            var cat4 = new Category { NameEn = "Music Bands", Slug = "bands", IsActive = true };

            db.Categories.AddRange(cat1, cat2, cat3, cat4);
            await db.SaveChangesAsync();

            // ========== VENDORS ==========
            var vendor1 = new Vendor
            {
                Name = "Luxury Wedding Hall",
                OwnerUserId = vendorUser1.Id,
                ContactPhone = "0591111111",
                ContactEmail = "hall@far7tna.com",
                Address = "Ramallah - Main Street",
                City = "Ramallah",                // ✅ لازم City لأنها Required
                Description = "Premium wedding hall with modern design",
                CategoryId = cat1.Id,             // اختياري بس مفيد
                IsActive = true
            };

            var vendor2 = new Vendor
            {
                Name = "Pro Photo Studio",
                OwnerUserId = vendorUser2.Id,
                ContactPhone = "0592222222",
                ContactEmail = "photo@far7tna.com",
                Address = "Nablus - City Center",
                City = "Nablus",
                Description = "Professional wedding photography",
                CategoryId = cat2.Id,
                IsActive = true
            };

            db.Vendors.AddRange(vendor1, vendor2);
            await db.SaveChangesAsync();

            // ========== SERVICES ==========
            var services = new List<Service>
            {
                new Service {
                    Title = "Full Wedding Package",
                    Description = "Hall + decoration + staff",
                    Price = 5000,
                    VendorId = vendor1.Id,
                    CategoryId = cat1.Id,
                    IsBookable = true,
                    IsPurchasable = false,  // حجز فقط
                    DurationInHours = 6
                },
                new Service {
                    Title = "Photography - Gold Package",
                    Description = "10 hours shooting + album",
                    Price = 2000,
                    VendorId = vendor2.Id,
                    CategoryId = cat2.Id,
                    IsBookable = true,
                    IsPurchasable = true,   // تقدر تعتبرها باكدج شراء
                    DurationInHours = 10
                },
                new Service {
                    Title = "Flower Decoration",
                    Description = "Stage + entrance flowers",
                    Price = 1200,
                    VendorId = vendor1.Id,
                    CategoryId = cat3.Id,
                    IsBookable = true,
                    IsPurchasable = true
                }
            };

            db.Services.AddRange(services);
            await db.SaveChangesAsync();

            // ========== PRODUCTS (اختياري بس مفيد للـ UI) ==========
            var products = new List<Product>
            {
                new Product {
                    Name = "Red Rose Wedding Bouquet",
                    Price = 150,
                    Stock = 10,
                    VendorId = vendor1.Id,
                    CategoryId = cat3.Id,
                    IsAvailable = true
                },
                new Product {
                    Name = "LED Stage Lights",
                    Price = 800,
                    Stock = 5,
                    VendorId = vendor1.Id,
                    CategoryId = cat1.Id,
                    IsAvailable = true
                }
            };

            db.Products.AddRange(products);
            await db.SaveChangesAsync();

            // ========== SAMPLE NOTIFICATION ==========
            db.Notifications.Add(new Notification
            {
                UserId = vendorUser1.Id,
                Title = "Welcome",
                Body = "Your vendor account is active.",
                IsRead = false
            });

            await db.SaveChangesAsync();
        }
    }
}
