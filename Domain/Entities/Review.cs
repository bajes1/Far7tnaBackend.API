namespace Far7tnaBackend.Domain.Entities;
public class Review : BaseEntity
{
  

    public string TargetType { get; set; } = default!; // Product|Service|Vendor
    public Guid TargetId { get; set; }

    public Guid CustomerId { get; set; }                  // مهم
    public User Customer { get; set; } = default!;

    public int Rating { get; set; }                   // 1..5
    public string? Comment { get; set; }

    public Guid? VendorId { get; set; }
    public bool IsVisible { get; set; } = true;
    // public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
