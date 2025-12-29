using Far7tnaBackend.Api.Domain.Entities;

namespace Far7tnaBackend.Domain.Entities;
using System;
public class Vendor : BaseEntity
{

    //public string Name { get; set; } = default!;

    //// 🔹 صاحب الحساب (User)
    //public Guid OwnerUserId { get; set; }         
    //public User? OwnerUser { get; set; }
    //public string? Description { get; set; }
    //public string? Address { get; set; }
    //public string? ContactPhone { get; set; }
    //public string? ContactEmail { get; set; }

    //public bool IsActive { get; set; } = true;
    //public string? LogoUrl { get; set; }
    //public decimal AverageRating { get; set; } = 0;
    public string Name { get; set; } = default!;

    // User who owns this vendor account
    public Guid OwnerUserId { get; set; }
    public User? OwnerUser { get; set; }

    public string? Description { get; set; }

    // Category
    public Guid? CategoryId { get; set; }
    public Category? Category { get; set; } = default!;

    public string City { get; set; } = default!;
    public string? Address { get; set; }

    public string? ContactPhone { get; set; }
    public string? ContactEmail { get; set; }

    public bool IsActive { get; set; } = true;
    public string? LogoUrl { get; set; }

    // decimal is safer for rating
    public decimal? AverageRating { get; set; }

    // Navigation
    public List<Listing> Listings { get; set; } = new();
}
