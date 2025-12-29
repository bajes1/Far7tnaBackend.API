using Microsoft.AspNetCore.Mvc;

namespace Far7tnaBackend.Application.DTOs;

// Removed the duplicate record declaration
public record ProductDto : IEquatable<ProductDto>
{
    public Guid Id { get; init; }
    public string Name { get; init; }= string.Empty;
    public string? Description { get; init; }
    public decimal Price { get; init; }
    public string? ImageUrl { get; init; }
    public int Stock { get; init; }
    public Guid VendorId { get; init; }
}
// DTO للعرض
//public class ProductDto
//{
//    public Guid Id { get; set; }
//    public string Name { get; set; } = null!;
//    public string? Description { get; set; }
//    public decimal Price { get; set; }
//    public int Stock { get; set; }

//    public Guid VendorId { get; set; }
//    public string? VendorName { get; set; }   // اختياري للـ UI
//    public string? ImageUrl { get; set; }
//    public string? Category { get; set; }
//}

// DTO للإنشاء
public class ProductCreateDto
{
    public string Name { get; set; } = null!;
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public int Stock { get; set; }
    public Guid VendorId { get; set; }

    public string? ImageUrl { get; set; }
    public string? Category { get; set; }
}

// DTO للتعديل
public class ProductUpdateDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = null!;
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public int Stock { get; set; }

    public string? ImageUrl { get; set; }
    public string? Category { get; set; }
}

public sealed class VendorProductListItemDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = null!;
    public decimal Price { get; set; }
    public int Stock { get; set; }
    public bool IsAvailable { get; set; }
    public bool IsPurchasable { get; set; }
    public string? ImageUrl { get; set; }
    public Guid? CategoryId { get; set; }
    public DateTime CreatedAt { get; set; }
}

public sealed class VendorProductDetailsDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = null!;
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public int Stock { get; set; }
    public bool IsAvailable { get; set; }
    public bool IsPurchasable { get; set; }
    public string? ImageUrl { get; set; }
    public Guid? CategoryId { get; set; }
}
public sealed class VendorProductImageUploadRequest
{
    [FromForm(Name = "file")]
    public IFormFile File { get; set; } = default!;
}

public sealed class VendorProductCreateDto
{
    public string Name { get; set; } = null!;
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public int Stock { get; set; }
    public Guid? CategoryId { get; set; }
    public bool IsAvailable { get; set; } = true;
    public bool IsPurchasable { get; set; } = false;
}

public sealed class VendorProductUpdateDto
{
    public string Name { get; set; } = null!;
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public int Stock { get; set; }
    public Guid? CategoryId { get; set; }
    public bool IsAvailable { get; set; } = true;
    public bool IsPurchasable { get; set; } = false;
}

public sealed class VendorProductSetFlagsDto
{
    public bool? IsAvailable { get; set; }
    public bool? IsPurchasable { get; set; }
}