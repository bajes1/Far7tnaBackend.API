//using Far7tnaBackend.Domain.Entities;
//using Microsoft.EntityFrameworkCore;

//namespace Far7tnaBackend.Infrastructure.Persistence;

//public class AppDbContext : DbContext
//{
//    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

//    public DbSet<User> Users => Set<User>();
//    public DbSet<Vendor> Vendors => Set<Vendor>();
//    public DbSet<Service> Services => Set<Service>();
//    public DbSet<Product> Products => Set<Product>();
//    public DbSet<Booking> Bookings => Set<Booking>();
//    public DbSet<Review> Reviews => Set<Review>();
//    public DbSet<Notification> Notifications => Set<Notification>();

//    protected override void OnModelCreating(ModelBuilder b)
//    {
//        // ---------- Users ----------
//        b.Entity<User>(e =>
//        {
//            e.HasIndex(x => x.Email).IsUnique();
//        });

//        // ---------- Vendors ----------
//        b.Entity<Vendor>(e =>
//        {
//            // FK إلى مالك الحساب (User)
//            e.HasOne(v => v.OwnerUser)
//             .WithMany()
//             .HasForeignKey(v => v.OwnerUserId)
//             .OnDelete(DeleteBehavior.Restrict);

//            e.Property(v => v.Name).IsRequired().HasMaxLength(200);
//            e.Property(v => v.ContactPhone)    // <-- إذا عندك Phone بدل ContactPhone بدّلها هنا
//             .HasMaxLength(50);
//            e.Property(v => v.Address).HasMaxLength(300);
//            e.HasIndex(v => v.OwnerUserId);
//        });

//        // ---------- Products ----------
//        b.Entity<Product>(e =>
//        {
//            e.HasOne(p => p.Vendor)
//             .WithMany()
//             .HasForeignKey(p => p.VendorId)
//             .OnDelete(DeleteBehavior.Restrict);

//            e.Property(p => p.Name).IsRequired().HasMaxLength(200);
//            e.HasIndex(p => new { p.VendorId, p.Name });
//        });

//        // ---------- Services ----------
//        b.Entity<Service>(e =>
//        {
//            e.HasOne(s => s.Vendor)
//             .WithMany()
//             .HasForeignKey(s => s.VendorId)
//             .OnDelete(DeleteBehavior.Restrict);

//            e.Property(s => s.Title).IsRequired().HasMaxLength(200);
//            e.HasIndex(s => new { s.VendorId, s.Title });
//        });

//        // ---------- Bookings ----------
//        b.Entity<Booking>(e =>
//        {
//            e.HasOne(bk => bk.Service)
//             .WithMany()
//             .HasForeignKey(bk => bk.ServiceId)
//             .OnDelete(DeleteBehavior.Restrict);

//            e.HasOne(bk => bk.Vendor)
//             .WithMany()
//             .HasForeignKey(bk => bk.VendorId)
//             .OnDelete(DeleteBehavior.Restrict);

//            e.HasOne(bk => bk.Customer)
//             .WithMany()
//             .HasForeignKey(bk => bk.CustomerId)
//             .OnDelete(DeleteBehavior.Restrict);

//            e.Property(bk => bk.Status).HasMaxLength(50);
//            e.HasIndex(bk => new { bk.VendorId, bk.DateUtc });
//        });

//        // ---------- Reviews ----------
//        b.Entity<Review>(e =>
//        {
//            e.HasOne(r => r.Customer)
//             .WithMany()
//             .HasForeignKey(r => r.CustomerId)
//             .OnDelete(DeleteBehavior.Restrict);

//            e.Property(r => r.TargetType).IsRequired().HasMaxLength(30);
//            e.HasIndex(r => new { r.TargetType, r.TargetId });
//        });

//        // ---------- Notifications ----------
//        b.Entity<Notification>(e =>
//        {
//            e.HasOne(n => n.User)
//             .WithMany()
//             .HasForeignKey(n => n.UserId)
//             .OnDelete(DeleteBehavior.NoAction);

//            e.HasIndex(n => new { n.UserId, n.IsRead });
//        });

//    }
//}

using Far7tnaBackend.Api.Domain.Entities;
using Far7tnaBackend.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Far7tnaBackend.Infrastructure.Persistence;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<Vendor> Vendors => Set<Vendor>();
    public DbSet<Service> Services => Set<Service>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Booking> Bookings => Set<Booking>();
    public DbSet<Review> Reviews => Set<Review>();
    public DbSet<Notification> Notifications => Set<Notification>();

    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        //// ---------- Users ----------
        //b.Entity<User>(e =>
        //{
        //    e.HasIndex(x => x.Email).IsUnique();
        //});

        //// ---------- Vendors ----------
        //b.Entity<Vendor>(e =>
        //{
        //    // مالك التاجر (User)
        //    e.HasOne(v => v.OwnerUser)
        //     .WithMany()
        //     .HasForeignKey(v => v.OwnerUserId)
        //     .OnDelete(DeleteBehavior.Restrict);

        //    e.Property(v => v.Name).IsRequired().HasMaxLength(200);
        //    e.Property(v => v.ContactPhone).HasMaxLength(50);
        //    e.Property(v => v.Address).HasMaxLength(300);

        //    e.HasIndex(v => v.OwnerUserId);
        //});

        //// ---------- Products ----------
        //b.Entity<Product>(e =>
        //{
        //    e.HasOne(p => p.Vendor)
        //     .WithMany()
        //     .HasForeignKey(p => p.VendorId)
        //     .OnDelete(DeleteBehavior.Restrict);

        //    e.Property(p => p.Name).IsRequired().HasMaxLength(200);

        //    // الدقّة المالية
        //    e.Property(p => p.Price).HasPrecision(18, 2);

        //    e.HasIndex(p => new { p.VendorId, p.Name });
        //});

        //// ---------- Services ----------
        //b.Entity<Service>(e =>
        //{
        //    e.HasOne(s => s.Vendor)
        //     .WithMany()
        //     .HasForeignKey(s => s.VendorId)
        //     .OnDelete(DeleteBehavior.Restrict);

        //    e.Property(s => s.Title).IsRequired().HasMaxLength(200);

        //    // الدقّة المالية
        //    e.Property(s => s.Price).HasPrecision(18, 2);

        //    e.HasIndex(s => new { s.VendorId, s.Title });
        //});

        //// ---------- Bookings ----------
        //b.Entity<Booking>(e =>
        //{
        //    e.HasOne(bk => bk.Service)
        //     .WithMany()
        //     .HasForeignKey(bk => bk.ServiceId)
        //     .OnDelete(DeleteBehavior.Restrict);

        //    e.HasOne(bk => bk.Vendor)
        //     .WithMany()
        //     .HasForeignKey(bk => bk.VendorId)
        //     .OnDelete(DeleteBehavior.Restrict);

        //    e.HasOne(bk => bk.Customer)
        //     .WithMany()
        //     .HasForeignKey(bk => bk.CustomerId)
        //     .OnDelete(DeleteBehavior.Restrict);

        //    e.Property(bk => bk.Status).HasMaxLength(50);

        //    // الدقّة المالية
        //    e.Property(bk => bk.DepositAmount).HasPrecision(18, 2);
        //    e.Property(bk => bk.TotalAmount).HasPrecision(18, 2);

        //    e.HasIndex(bk => new { bk.VendorId, bk.DateUtc });
        //});

        //// ---------- Reviews ----------
        //b.Entity<Review>(e =>
        //{
        //    e.HasOne(r => r.Customer)
        //     .WithMany()
        //     .HasForeignKey(r => r.CustomerId)
        //     .OnDelete(DeleteBehavior.Restrict);

        //    e.Property(r => r.TargetType).IsRequired().HasMaxLength(30);
        //    e.HasIndex(r => new { r.TargetType, r.TargetId });
        //});

        //// ---------- Notifications ----------
        //b.Entity<Notification>(e =>
        //{
        //    // ربط واحد صريح يمنع UserId1 الظلّي
        //    e.HasOne(n => n.User)
        //     .WithMany()
        //     .HasForeignKey(n => n.UserId)
        //     .OnDelete(DeleteBehavior.NoAction);

        //    e.HasIndex(n => new { n.UserId, n.IsRead });
        //});

        // RefreshToken
        b.Entity<RefreshToken>(e =>
        {
            e.HasOne(rt => rt.User)
             .WithMany()
             .HasForeignKey(rt => rt.UserId)
             .OnDelete(DeleteBehavior.Cascade);

            e.Property(rt => rt.Token).IsRequired().HasMaxLength(500);
            e.Property(rt => rt.ReplacedByToken).HasMaxLength(500);
            e.Property(rt => rt.IpAddress).HasMaxLength(64);

            e.HasIndex(rt => new { rt.UserId, rt.ExpiresAtUtc, rt.RevokedAtUtc });
            e.HasIndex(rt => rt.Token).IsUnique();
        });

        // Category
        b.Entity<Category>(e =>
        {
            e.Property(c => c.Name).IsRequired().HasMaxLength(120);
            e.Property(c => c.Slug).HasMaxLength(140);

            e.HasIndex(c => c.Name);
            e.HasIndex(c => c.Slug).IsUnique(false);
        });

        // AuditLog
        b.Entity<AuditLog>(e =>
        {
            e.Property(a => a.ActorType).IsRequired().HasMaxLength(20);
            e.Property(a => a.Action).IsRequired().HasMaxLength(40);
            e.Property(a => a.EntityType).IsRequired().HasMaxLength(40);
            e.Property(a => a.IpAddress).HasMaxLength(64);

            e.HasIndex(a => new { a.OccurredAtUtc, a.EntityType, a.EntityId });
            e.HasIndex(a => new { a.ActorType, a.ActorId });
        });

        // Service → Category
        b.Entity<Service>(e =>
        {
            e.HasOne(s => s.Category)
             .WithMany()
             .HasForeignKey(s => s.CategoryId)
             .OnDelete(DeleteBehavior.SetNull);
        });

        // Product → Category
        b.Entity<Product>(e =>
        {
            e.HasOne(p => p.Category)
             .WithMany()
             .HasForeignKey(p => p.CategoryId)
             .OnDelete(DeleteBehavior.SetNull);
        });

    }
}

