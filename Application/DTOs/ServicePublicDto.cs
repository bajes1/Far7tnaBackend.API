namespace Far7tnaBackend.Application.DTOs.Public;

public class ServicePublicDto
{
    public Guid Id { get; set; }
    public string Title { get; set; } = null!;
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public bool IsBookable { get; set; }
    public bool IsPurchasable { get; set; }
    public int? DurationInHours { get; set; }

    public Guid VendorId { get; set; }
    public string VendorName { get; set; } = null!;

    public Guid? CategoryId { get; set; }
    public string? CategoryName { get; set; }
}

public class ProductPublicDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = null!;
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public bool IsAvailable { get; set; }
    public int Stock { get; set; }

    public Guid VendorId { get; set; }
    public string VendorName { get; set; } = null!;

    public Guid? CategoryId { get; set; }
    public string? CategoryName { get; set; }
}

public class ProductsAndServicesDto
{
    public List<ServicePublicDto> Services { get; set; } = [];
    public List<ProductPublicDto> Products { get; set; } = [];
}
