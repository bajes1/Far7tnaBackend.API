namespace Far7tnaBackend.Domain.Entities;
public class Vendor : BaseEntity
{

    public string Name { get; set; } = default!;

    // 🔹 صاحب الحساب (User)
    public Guid OwnerUserId { get; set; }         
    public User? OwnerUser { get; set; }
    public string? Description { get; set; }
    public string? Address { get; set; }
    public string? ContactPhone { get; set; }
    public string? ContactEmail { get; set; }

    public bool IsActive { get; set; } = true;
    public string? LogoUrl { get; set; }
    public double AverageRating { get; set; } = 0.00;
}
