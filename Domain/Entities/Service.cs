using Far7tnaBackend.Api.Domain.Entities;

namespace Far7tnaBackend.Domain.Entities;
public class Service : BaseEntity
{
    public string Title { get; set; } = null!;
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public bool IsBookable { get; set; } = true;

    public bool IsPurchasable { get; set; }
    public Guid VendorId { get; set; }
    public Vendor Vendor { get; set; } = null!;

    public string? ImageUrl { get; set; }
    public Category? Category { get; set; }
    public int? DurationInHours { get; set; }

    public Guid? CategoryId { get; set; }
   
}
