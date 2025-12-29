
namespace Far7tnaBackend.Domain.Entities;
public class Product : BaseEntity
{
    public string Name { get; set; } = null!;
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public int Stock { get; set; }
    public Guid VendorId { get; set; }
    public Vendor Vendor { get; set; } = null!;

    public string? ImageUrl { get; set; }
    public Guid? CategoryId { get; set; }
    public bool IsPurchasable { get; set; } = true;

    public Category? Category { get; set; }
    public bool IsAvailable { get; set; } = true;

   
    
}
