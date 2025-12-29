//using Far7tnaBackend.Api.Domain.Entities;
//using Far7tnaBackend.Domain.Entities;
//using Microsoft.EntityFrameworkCore;
//using System.Reflection;

//namespace Far7tnaBackend.Infrastructure.Persistence
//{
//    public class AppDbContext : DbContext
//    {
//        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

//        // --------- DbSets ---------
//        public DbSet<User> Users => Set<User>();
//        public DbSet<Vendor> Vendors => Set<Vendor>();
//        public DbSet<Listing> Listings => Set<Listing>();
//        public DbSet<Service> Services => Set<Service>();
//        public DbSet<Product> Products => Set<Product>();
//        public DbSet<Booking> Bookings => Set<Booking>();
//        public DbSet<Review> Reviews => Set<Review>();
//        public DbSet<Notification> Notifications => Set<Notification>();
//        public DbSet<Category> Categories => Set<Category>();
//        public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
//        public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

//        protected override void OnModelCreating(ModelBuilder b)
//        {
//            base.OnModelCreating(b);

//            // =======================
//            // Users
//            // =======================
//            b.Entity<User>(e =>
//            {
//                e.Property(u => u.FullName).IsRequired().HasMaxLength(200);
//                e.Property(u => u.Email).IsRequired().HasMaxLength(256);
//                e.Property(u => u.Phone).IsRequired().HasMaxLength(32);
//                e.Property(u => u.PasswordHash).IsRequired().HasMaxLength(256);
//                e.Property(u => u.Role).IsRequired().HasMaxLength(32);

//                e.HasIndex(u => u.Email).IsUnique();
//            });

//            // =======================
//            // Vendors
//            // =======================
//            b.Entity<Vendor>(e =>
//            {
//                ////Old 27/11/2025
//                ////e.Property(v => v.Name).IsRequired().HasMaxLength(200);
//                ////e.Property(v => v.Address).HasMaxLength(400);
//                ////e.Property(v => v.ContactPhone).HasMaxLength(32);
//                ////e.Property(v => v.ContactEmail).HasMaxLength(256);
//                ////e.Property(v => v.LogoUrl).HasMaxLength(512);

//                ////// OwnerUser (Admin صاحب الحساب)
//                ////e.HasOne(v => v.OwnerUser)
//                //// .WithMany()
//                //// .HasForeignKey(v => v.OwnerUserId)
//                //// .OnDelete(DeleteBehavior.Restrict);

//                ////e.HasIndex(v => v.OwnerUserId);

//                e.HasKey(x => x.Id);

//                e.Property(x => x.Name).IsRequired().HasMaxLength(200);

//                e.Property(x => x.City).IsRequired().HasMaxLength(100);

//                e.Property(x => x.ContactPhone).HasMaxLength(32);

//                e.Property(x => x.ContactEmail).HasMaxLength(200);

//                e.Property(x => x.AverageRating).HasPrecision(4, 2);

//                e.HasOne(x => x.Category).WithMany().HasForeignKey(x => x.CategoryId) .OnDelete(DeleteBehavior.Restrict);

//            });

//            // =======================
//            // Category
//            // =======================
//            b.Entity<Category>(e =>
//            {
//                e.Property(c => c.Name).IsRequired().HasMaxLength(200);
//                e.Property(c => c.Slug).HasMaxLength(200);
//                e.Property(c => c.Description).HasMaxLength(2000);

//                e.HasIndex(c => c.Slug);
//                e.HasIndex(c => c.IsActive);

//                // علاقات مع Service و Product (اختيارية)
//                e.HasMany(c => c.Services)
//                 .WithOne(s => s.Category!)
//                 .HasForeignKey(s => s.CategoryId)
//                 .OnDelete(DeleteBehavior.SetNull);

//                e.HasMany(c => c.Products)
//                 .WithOne(p => p.Category!)
//                 .HasForeignKey(p => p.CategoryId)
//                 .OnDelete(DeleteBehavior.SetNull);
//            });

//            // =======================
//            // Services
//            // =======================
//            b.Entity<Service>(e =>
//            {
//                e.Property(s => s.Title).IsRequired().HasMaxLength(200);
//                e.Property(s => s.ImageUrl).HasMaxLength(512);

//                e.Property(s => s.Price)
//                 .HasColumnType("decimal(18,2)");

//                e.HasOne(s => s.Vendor)
//                 .WithMany()
//                 .HasForeignKey(s => s.VendorId)
//                 .OnDelete(DeleteBehavior.Restrict);

//                e.HasOne(s => s.Category)
//                 .WithMany(c => c.Services!)
//                 .HasForeignKey(s => s.CategoryId)
//                 .OnDelete(DeleteBehavior.SetNull);

//                e.HasIndex(s => new { s.VendorId, s.Title });
//            });

//            // =======================
//            // Products
//            // =======================
//            b.Entity<Product>(e =>
//            {
//                e.Property(p => p.Name).IsRequired().HasMaxLength(200);
//                e.Property(p => p.ImageUrl).HasMaxLength(512);

//                e.Property(p => p.Price)
//                 .HasColumnType("decimal(18,2)");

//                e.HasOne(p => p.Vendor)
//                 .WithMany()
//                 .HasForeignKey(p => p.VendorId)
//                 .OnDelete(DeleteBehavior.Restrict);

//                e.HasOne(p => p.Category)
//                 .WithMany(c => c.Products!)
//                 .HasForeignKey(p => p.CategoryId)
//                 .OnDelete(DeleteBehavior.SetNull);

//                e.HasIndex(p => new { p.VendorId, p.Name });
//            });

//            // =======================
//            // Bookings
//            // =======================
//            b.Entity<Booking>(e =>
//            {
//                e.Property(bk => bk.Status)
//                 .IsRequired()
//                 .HasMaxLength(32);

//                e.Property(bk => bk.Notes)
//                 .HasMaxLength(4000);

//                e.Property(bk => bk.DepositAmount)
//                 .HasColumnType("decimal(18,2)");

//                e.Property(bk => bk.TotalAmount)
//                 .HasColumnType("decimal(18,2)");

//                e.HasOne(bk => bk.Service)
//                 .WithMany()
//                 .HasForeignKey(bk => bk.ServiceId)
//                 .OnDelete(DeleteBehavior.Restrict);

//                e.HasOne(bk => bk.Vendor)
//                 .WithMany()
//                 .HasForeignKey(bk => bk.VendorId)
//                 .OnDelete(DeleteBehavior.Restrict);

//                e.HasOne(bk => bk.Customer)
//                 .WithMany()
//                 .HasForeignKey(bk => bk.CustomerId)
//                 .OnDelete(DeleteBehavior.Restrict);

//                e.HasIndex(bk => new { bk.VendorId, bk.DateUtc });
//                e.HasIndex(bk => bk.CustomerId);
//            });

//            // =======================
//            // Reviews
//            // =======================
//            b.Entity<Review>(e =>
//            {
//                e.Property(r => r.TargetType)
//                 .IsRequired()
//                 .HasMaxLength(30);

//                e.Property(r => r.Comment)
//                 .HasMaxLength(2000);

//                e.HasOne(r => r.Customer)
//                 .WithMany()
//                 .HasForeignKey(r => r.CustomerId)
//                 .OnDelete(DeleteBehavior.Restrict);

//                e.HasIndex(r => new { r.TargetType, r.TargetId });
//                e.HasIndex(r => r.VendorId);
//            });

//            // =======================
//            // Notifications
//            // =======================
//            b.Entity<Notification>(e =>
//            {
//                e.Property(n => n.Title).IsRequired().HasMaxLength(200);
//                e.Property(n => n.Body).IsRequired().HasMaxLength(2000);
//                e.Property(n => n.Type).HasMaxLength(64);

//                e.HasOne(n => n.User)
//                 .WithMany()
//                 .HasForeignKey(n => n.UserId)
//                 .OnDelete(DeleteBehavior.Cascade);

//                e.HasIndex(n => new { n.UserId, n.IsRead });
//            });

//            // =======================
//            // RefreshTokens
//            // =======================
//            b.Entity<RefreshToken>(e =>
//            {
//                e.Property(r => r.Token)
//                 .IsRequired()
//                 .HasMaxLength(200);

//                e.HasOne(r => r.User)
//                 .WithMany()
//                 .HasForeignKey(r => r.UserId)
//                 .OnDelete(DeleteBehavior.Cascade);

//                e.HasIndex(r => new { r.UserId, r.IsDeleted });
//            });

//            // =======================
//            // AuditLog
//            // =======================
//            b.Entity<AuditLog>(e =>
//            {
//                e.Property(a => a.ActorType)
//                 .IsRequired()
//                 .HasMaxLength(32);

//                e.Property(a => a.Action)
//                 .IsRequired()
//                 .HasMaxLength(64);

//                e.Property(a => a.EntityType)
//                 .IsRequired()
//                 .HasMaxLength(64);

//                e.Property(a => a.IpAddress)
//                 .HasMaxLength(64);

//                // Indexes مفيدة للاستعلامات
//                e.HasIndex(a => a.OccurredAtUtc);
//                e.HasIndex(a => new { a.EntityType, a.EntityId });
//                e.HasIndex(a => a.ActorId);
//            });

//            // =======================
//            // Listing
//            // =======================

//            b.Entity<Listing>(e =>
//            {
//                e.HasKey(x => x.Id);

//                e.Property(x => x.Title)
//                    .IsRequired()
//                    .HasMaxLength(200);

//                e.Property(x => x.City)
//                    .IsRequired()
//                    .HasMaxLength(100);

//                e.Property(x => x.Currency)
//                    .IsRequired()
//                    .HasMaxLength(3);

//                e.Property(x => x.BasePrice)
//                    .HasPrecision(18, 2);

//                e.HasOne(x => x.Vendor)
//                    .WithMany(v => v.Listings)
//                    .HasForeignKey(x => x.VendorId)
//                    .OnDelete(DeleteBehavior.Cascade);

//                e.HasOne(x => x.Category)
//                    .WithMany()
//                    .HasForeignKey(x => x.CategoryId)
//                    .OnDelete(DeleteBehavior.Restrict);
//            });

//            // =======================
//            // Soft Delete Filters
//            // =======================
//            b.Entity<User>().HasQueryFilter(x => !x.IsDeleted);
//            b.Entity<Vendor>().HasQueryFilter(x => !x.IsDeleted);
//            b.Entity<Service>().HasQueryFilter(x => !x.IsDeleted);
//            b.Entity<Product>().HasQueryFilter(x => !x.IsDeleted);
//            b.Entity<Booking>().HasQueryFilter(x => !x.IsDeleted);
//            b.Entity<Review>().HasQueryFilter(x => !x.IsDeleted);
//            b.Entity<Notification>().HasQueryFilter(x => !x.IsDeleted);
//            b.Entity<Category>().HasQueryFilter(x => !x.IsDeleted);
//            b.Entity<RefreshToken>().HasQueryFilter(x => !x.IsDeleted);
//            b.Entity<AuditLog>().HasQueryFilter(x => !x.IsDeleted);
//        }
//    }
//}

using Far7tnaBackend.Api.Domain.Entities;
using Far7tnaBackend.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Far7tnaBackend.Infrastructure.Persistence
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        // --------- DbSets ---------
        public DbSet<User> Users => Set<User>();
        public DbSet<Vendor> Vendors => Set<Vendor>();
        public DbSet<Service> Services => Set<Service>();
        public DbSet<Product> Products => Set<Product>();
        public DbSet<Booking> Bookings => Set<Booking>();
        public DbSet<Review> Reviews => Set<Review>();
        public DbSet<Notification> Notifications => Set<Notification>();
        public DbSet<Category> Categories => Set<Category>();
        public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
        public DbSet<AuditLog> AuditLogs => Set<AuditLog>();
        public DbSet<Listing> Listings => Set<Listing>();

        public DbSet<Purchase> Purchases => Set<Purchase>();

        public DbSet<PaymentTransaction> PaymentTransactions => Set<PaymentTransaction>();

        protected override void OnModelCreating(ModelBuilder b)
        {
            base.OnModelCreating(b);




            // =======================
            // PaymentTransactions
            // =======================
            b.Entity<PaymentTransaction>(e =>
            {
                e.Property(x => x.Provider).IsRequired().HasMaxLength(50);
                e.Property(x => x.Reference).IsRequired().HasMaxLength(200);
                e.Property(x => x.Status).IsRequired().HasMaxLength(32);
                e.Property(x => x.Amount).HasColumnType("decimal(18,2)");
                e.Property(x => x.CheckoutUrl).HasMaxLength(1000);

                e.HasOne(x => x.Purchase)
                  .WithMany()
                  .HasForeignKey(x => x.PurchaseId)
                  .OnDelete(DeleteBehavior.Cascade);

                e.HasIndex(x => x.Reference).IsUnique();
                e.HasIndex(x => new { x.PurchaseId, x.CreatedAt });
            });

           



            // =======================
            // Users
            // =======================
            b.Entity<User>(e =>
            {
                e.Property(u => u.FullName).IsRequired().HasMaxLength(200);
                e.Property(u => u.Email).IsRequired().HasMaxLength(256);
                e.Property(u => u.Phone).IsRequired().HasMaxLength(32);
                e.Property(u => u.PasswordHash).IsRequired().HasMaxLength(256);
                e.Property(u => u.Role).IsRequired().HasMaxLength(32);

                e.HasIndex(u => u.Email).IsUnique();
            });

            // =======================
            // Purchase
            // =======================

            b.Entity<Purchase>(e =>
            {
                e.HasKey(p => p.Id);

                e.Property(p => p.Quantity)
                    .IsRequired();

                e.Property(p => p.UnitPrice)
                    .HasColumnType("decimal(18,2)");

                e.Property(p => p.TotalAmount)
                    .HasColumnType("decimal(18,2)");

                e.Property(p => p.Status)
                    .IsRequired()
                    .HasMaxLength(32);

                e.Property(p => p.PaymentReference)
                    .HasMaxLength(200);

                e.Property(p => p.Notes)
                    .HasMaxLength(2000);

                // Relations
                e.HasOne(p => p.User)
                    .WithMany()
                    .HasForeignKey(p => p.UserId)
                    .OnDelete(DeleteBehavior.Restrict);

                e.HasOne(p => p.Product)
                    .WithMany()
                    .HasForeignKey(p => p.ProductId)
                    .OnDelete(DeleteBehavior.Restrict);

                e.HasOne(p => p.Vendor)
                    .WithMany()
                    .HasForeignKey(p => p.VendorId)
                    .OnDelete(DeleteBehavior.Restrict);

                // Indexes
                e.HasIndex(p => new { p.UserId, p.CreatedAt });
                e.HasIndex(p => new { p.VendorId, p.CreatedAt });
                e.HasIndex(p => p.ProductId);
            });


            // =======================
            // Vendors
            // =======================
            b.Entity<Vendor>(e =>
            {
                e.Property(v => v.Name).IsRequired().HasMaxLength(200);
                e.Property(v => v.Address).HasMaxLength(400);
                e.Property(v => v.ContactPhone).HasMaxLength(32);
                e.Property(v => v.ContactEmail).HasMaxLength(256);
                e.Property(v => v.LogoUrl).HasMaxLength(512);

                // AverageRating double => نخليه بدقة محترمة
                e.Property(v => v.AverageRating).HasPrecision(4, 2);

                // صاحب الحساب (User)
                e.HasOne(v => v.OwnerUser)
                 .WithMany()
                 .HasForeignKey(v => v.OwnerUserId)
                 .OnDelete(DeleteBehavior.Restrict);

                e.HasIndex(v => v.OwnerUserId);
                e.HasIndex(v => v.IsActive);
            });

            // =======================
            // Category
            // =======================
            b.Entity<Category>(e =>
            {
                e.Property(c => c.NameAr).IsRequired().HasMaxLength(200);
                e.Property(c => c.NameEn).IsRequired().HasMaxLength(200);

                e.Property(c => c.Slug).HasMaxLength(200);
                e.Property(c => c.Description).HasMaxLength(2000);
                e.Property(c => c.ImageUrl).HasMaxLength(500);
                e.HasIndex(c => c.Slug).IsUnique();
                e.HasIndex(c => c.IsActive);
                e.HasIndex(c => c.ParentId);

                // ✅ Self-referencing (Parent/Children)
                e.HasOne(c => c.Parent)
                 .WithMany(p => p.Children)
                 .HasForeignKey(c => c.ParentId)
                 .OnDelete(DeleteBehavior.Restrict); // مهم لتفادي cascade loops

                // علاقات مع Service و Product (اختيارية)
                e.HasMany(c => c.Services!)
                 .WithOne(s => s.Category!)
                 .HasForeignKey(s => s.CategoryId)
                 .OnDelete(DeleteBehavior.SetNull);

                e.HasMany(c => c.Products!)
                 .WithOne(p => p.Category!)
                 .HasForeignKey(p => p.CategoryId)
                 .OnDelete(DeleteBehavior.SetNull);
            });

            // =======================
            // Services
            // =======================
            b.Entity<Service>(e =>
            {
                e.Property(s => s.Title).IsRequired().HasMaxLength(200);
                e.Property(s => s.ImageUrl).HasMaxLength(512);

                e.Property(s => s.Price)
                 .HasColumnType("decimal(18,2)");

                e.HasOne(s => s.Vendor)
                 .WithMany()
                 .HasForeignKey(s => s.VendorId)
                 .OnDelete(DeleteBehavior.Restrict);

                e.HasOne(s => s.Category)
                 .WithMany(c => c.Services!)
                 .HasForeignKey(s => s.CategoryId)
                 .OnDelete(DeleteBehavior.SetNull);

                e.HasIndex(s => new { s.VendorId, s.Title });
            });

            // =======================
            // Products
            // =======================
            b.Entity<Product>(e =>
            {
                e.Property(p => p.Name).IsRequired().HasMaxLength(200);
                e.Property(p => p.ImageUrl).HasMaxLength(512);

                e.Property(p => p.Price)
                 .HasColumnType("decimal(18,2)");

                e.HasOne(p => p.Vendor)
                 .WithMany()
                 .HasForeignKey(p => p.VendorId)
                 .OnDelete(DeleteBehavior.Restrict);

                e.HasOne(p => p.Category)
                 .WithMany(c => c.Products!)
                 .HasForeignKey(p => p.CategoryId)
                 .OnDelete(DeleteBehavior.SetNull);

                e.HasIndex(p => new { p.VendorId, p.Name });

                e.HasIndex(p => p.IsAvailable);
                e.HasIndex(p => p.IsPurchasable);
            });

            // =======================
            // Bookings
            // =======================
            b.Entity<Booking>(e =>
            {
                e.Property(bk => bk.Status)
                 .IsRequired()
                 .HasMaxLength(32);

                e.Property(bk => bk.Notes)
                 .HasMaxLength(4000);

                e.Property(bk => bk.DepositAmount)
                 .HasColumnType("decimal(18,2)");

                e.Property(bk => bk.TotalAmount)
                 .HasColumnType("decimal(18,2)");

                e.HasOne(bk => bk.Service)
                 .WithMany()
                 .HasForeignKey(bk => bk.ServiceId)
                 .OnDelete(DeleteBehavior.Restrict);

                e.HasOne(bk => bk.Vendor)
                 .WithMany()
                 .HasForeignKey(bk => bk.VendorId)
                 .OnDelete(DeleteBehavior.Restrict);

                e.HasOne(bk => bk.Customer)
                 .WithMany()
                 .HasForeignKey(bk => bk.CustomerId)
                 .OnDelete(DeleteBehavior.Restrict);

                e.HasIndex(bk => new { bk.VendorId, bk.DateUtc });
                e.HasIndex(bk => bk.CustomerId);
            });

            // =======================
            // Reviews
            // =======================
            b.Entity<Review>(e =>
            {
                e.Property(r => r.TargetType)
                 .IsRequired()
                 .HasMaxLength(30);

                e.Property(r => r.Comment)
                 .HasMaxLength(2000);

                e.HasOne(r => r.Customer)
                 .WithMany()
                 .HasForeignKey(r => r.CustomerId)
                 .OnDelete(DeleteBehavior.Restrict);

                e.HasIndex(r => new { r.TargetType, r.TargetId });
                e.HasIndex(r => r.VendorId);
            });

            // =======================
            // Notifications
            // =======================
            b.Entity<Notification>(e =>
            {
                e.Property(n => n.Title).IsRequired().HasMaxLength(200);
                e.Property(n => n.Body).IsRequired().HasMaxLength(2000);
                e.Property(n => n.Type).HasMaxLength(64);

                e.HasOne(n => n.User)
                 .WithMany()
                 .HasForeignKey(n => n.UserId)
                 .OnDelete(DeleteBehavior.Cascade);

                e.HasIndex(n => new { n.UserId, n.IsRead });
            });

            // =======================
            // RefreshTokens
            // =======================
            b.Entity<RefreshToken>(e =>
            {
                e.Property(r => r.Token)
                 .IsRequired()
                 .HasMaxLength(200);

                e.HasOne(r => r.User)
                 .WithMany()
                 .HasForeignKey(r => r.UserId)
                 .OnDelete(DeleteBehavior.Cascade);

                e.HasIndex(r => new { r.UserId, r.IsDeleted });
            });

            // =======================
            // AuditLog
            // =======================
            b.Entity<AuditLog>(e =>
            {
                e.Property(a => a.ActorType)
                 .IsRequired()
                 .HasMaxLength(32);

                e.Property(a => a.Action)
                 .IsRequired()
                 .HasMaxLength(64);

                e.Property(a => a.EntityType)
                 .IsRequired()
                 .HasMaxLength(64);

                e.Property(a => a.IpAddress)
                 .HasMaxLength(64);

                e.HasIndex(a => a.OccurredAtUtc);
                e.HasIndex(a => new { a.EntityType, a.EntityId });
                e.HasIndex(a => a.ActorId);
            });

            // =======================
            // Listings
            // =======================
            b.Entity<Listing>(e =>
            {
                e.HasKey(x => x.Id);

                e.Property(x => x.Title)
                    .IsRequired()
                    .HasMaxLength(200);

                e.Property(x => x.City)
                    .IsRequired()
                    .HasMaxLength(100);

                e.Property(x => x.Currency)
                    .IsRequired()
                    .HasMaxLength(3);

                e.Property(x => x.BasePrice)
                    .HasPrecision(18, 2);

                e.HasOne(x => x.Vendor)
                    .WithMany()              // لاحظ: بدون v.Listings لأن Vendor ما فيها هذه الـ collection
                    .HasForeignKey(x => x.VendorId)
                    .OnDelete(DeleteBehavior.Cascade);

                e.HasOne(x => x.Category)
                    .WithMany()
                    .HasForeignKey(x => x.CategoryId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // =======================
            // Global Soft Delete Filters
            // =======================
            b.Entity<User>().HasQueryFilter(x => !x.IsDeleted);
            b.Entity<Vendor>().HasQueryFilter(x => !x.IsDeleted);
            b.Entity<Service>().HasQueryFilter(x => !x.IsDeleted);
            b.Entity<Product>().HasQueryFilter(x => !x.IsDeleted);
            b.Entity<Booking>().HasQueryFilter(x => !x.IsDeleted);
            b.Entity<Review>().HasQueryFilter(x => !x.IsDeleted);
            b.Entity<Notification>().HasQueryFilter(x => !x.IsDeleted);
            b.Entity<Category>().HasQueryFilter(x => !x.IsDeleted);
            b.Entity<RefreshToken>().HasQueryFilter(x => !x.IsDeleted);
            b.Entity<AuditLog>().HasQueryFilter(x => !x.IsDeleted);
            b.Entity<Listing>().HasQueryFilter(x => !x.IsDeleted);
            b.Entity<Purchase>().HasQueryFilter(x => !x.IsDeleted);
            b.Entity<PaymentTransaction>().HasQueryFilter(x => !x.IsDeleted);

        }
    }
}

