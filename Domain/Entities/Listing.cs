using Far7tnaBackend.Api.Domain.Entities;
using System;

namespace Far7tnaBackend.Domain.Entities
{
    public sealed class Listing : BaseEntity
    {
        // المفتاح الأساسي
       // public Guid Id { get; set; } = Guid.NewGuid();

        // علاقات
        public Guid VendorId { get; set; }
        public Vendor Vendor { get; set; } = default!;

        public Guid CategoryId { get; set; }
        public Category Category { get; set; } = default!;

        // بيانات الإعلان
        public string Title { get; set; } = null!;
        public string? Description { get; set; }
        public string City { get; set; } = null!;

        public decimal BasePrice { get; set; }

        // العملة (الكنترولر بيستخدمها)
        public string Currency { get; set; } = "ILS";

        public bool IsActive { get; set; } = true;
        //public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // ===== constructors =====

        // EF + الـ code العادي يحتاج ctor public فاضي
        public Listing() { }

        public Listing(
            Guid vendorId,
            Guid categoryId,
            string title,
            string city,
            decimal basePrice,
            string? description = null,
            string currency = "ILS")
        {
            Id = Guid.NewGuid();
            VendorId = vendorId;
            CategoryId = categoryId;
            Title = title;
            City = city;
            BasePrice = basePrice;
            Description = description;
            Currency = currency;
            IsActive = true;
            CreatedAt = DateTime.UtcNow;
        }
    }
}
