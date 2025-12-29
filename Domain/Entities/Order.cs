using Far7tnaBackend.Domain.Entities;

public class Order : BaseEntity
{
    public Guid CustomerId { get; set; }
    public User Customer { get; set; } = default!;

    public Guid VendorId { get; set; }
    public Vendor Vendor { get; set; } = default!;

    // ممكن تشتري Product أو Service
    public Guid ItemId { get; set; }
    public string ItemType { get; set; } = "Product"; // أو "Service"

    public int Quantity { get; set; } = 1;
    public decimal UnitPrice { get; set; }
    public decimal TotalAmount { get; set; }

    public string Status { get; set; } = "Pending"; // Pending / Paid / Cancelled
}
