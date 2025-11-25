namespace Far7tnaBackend.Domain.Entities;
public class User : BaseEntity
{
    public string FullName { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string Phone { get; set; } = null!;
    public string PasswordHash { get; set; } = null!;
    public string Role { get; set; } = "Customer"; // Admin, Vendor, Customer
    public bool IsLocked { get; set; } = false;
    public string? ProfileImageUrl { get; set; }
    public DateTime? LastLoginAt { get; set; }
    //public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
