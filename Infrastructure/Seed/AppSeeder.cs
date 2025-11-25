using Far7tnaBackend.Api.Domain.Entities;
using Far7tnaBackend.Domain.Entities;
using Far7tnaBackend.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Far7tnaBackend.Infrastructure.Seed
{
    public static class AppSeeder
    {
        public static async Task SeedAsync(AppDbContext db, IPasswordHasher<User> hasher)
        {
            // إنشاء Admin user لو مش موجود
            if (!await db.Users.AnyAsync(u => u.Role == "Admin"))
            {
                var admin = new User
                {
                    Id = Guid.NewGuid(),
                    FullName = "System Admin",
                    Email = "admin@far7tna.local",
                    Phone = "000000000",
                    PasswordHash = hasher.HashPassword(null!, "Admin@123"),
                    Role = "Admin",
                    CreatedAt = DateTime.UtcNow
                };
                db.Users.Add(admin);
            }

            // فئات (Categories) افتراضية
            if (!await db.Categories.AnyAsync())
            {
                db.Categories.AddRange(
                    new Category { Id = Guid.NewGuid(), Name = "Venues", Slug = "venues", CreatedAt = DateTime.UtcNow },
                    new Category { Id = Guid.NewGuid(), Name = "Photography", Slug = "photography", CreatedAt = DateTime.UtcNow },
                    new Category { Id = Guid.NewGuid(), Name = "Music Bands", Slug = "music-bands", CreatedAt = DateTime.UtcNow }
                );
            }

            // سجل أولي في الـAuditLogs
            if (!await db.AuditLogs.AnyAsync())
            {
                db.AuditLogs.Add(new AuditLog
                {
                    Id = Guid.NewGuid(),
                    ActorType = "System",
                    Action = "Seed",
                    EntityType = "System",
                    OccurredAtUtc = DateTime.UtcNow,
                    MetadataJson = "{\"message\":\"Initial seeding completed\"}",
                    CreatedAt = DateTime.UtcNow
                });
            }

            await db.SaveChangesAsync();
        }
    }
}
