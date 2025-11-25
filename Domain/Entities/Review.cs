namespace Far7tnaBackend.Domain.Entities;
public class Review : BaseEntity
{
    //public Guid TargetId { get; set; } // Service or Product
    //public string TargetType { get; set; } = "Service"; // "Service" | "Product"
    //public Guid CustomerId { get; set; }
    //public User Customer { get; set; } = null!;
    //public int Rating { get; set; } // 1-5
    //public string? Comment { get; set; }

  //  public Guid Id { get; set; }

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
