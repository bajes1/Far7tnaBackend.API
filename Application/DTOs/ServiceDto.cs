namespace Far7tnaBackend.Application.DTOs;

// DTO للعرض في الواجهات (قراءة)
public class ServiceDto
{
    public Guid Id { get; set; }
    public string Title { get; set; } = null!;
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public bool IsBookable { get; set; }
    public Guid VendorId { get; set; }

    public string? VendorName { get; set; }      // اختياري للـ UI
    public string? ImageUrl { get; set; }
    public string? Category { get; set; }
    public int? DurationInHours { get; set; }
}

// DTO للإنشاء
public class ServiceCreateDto
{
    public string Title { get; set; } = null!;
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public bool IsBookable { get; set; } = true;
    public Guid VendorId { get; set; }

    public string? ImageUrl { get; set; }
    public string? Category { get; set; }
    public int? DurationInHours { get; set; }
}

// DTO للتعديل
public class ServiceUpdateDto
{
    public Guid Id { get; set; }
    public string Title { get; set; } = null!;
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public bool IsBookable { get; set; }

    public string? ImageUrl { get; set; }
    public string? Category { get; set; }
    public int? DurationInHours { get; set; }
}
