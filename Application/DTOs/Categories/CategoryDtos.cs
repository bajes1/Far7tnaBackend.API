using System.ComponentModel.DataAnnotations;

namespace Far7tnaBackend.Application.DTOs.Categories;

public class CategoryAdminDto
{
    public Guid Id { get; set; }
    public string NameAr { get; set; } = default!;
    public string NameEn { get; set; } = default!;
    public string? Description { get; set; }
    public string? ImageUrl { get; set; }

    public bool IsActive { get; set; }
    public bool IsDeleted { get; set; }

    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}

public class CategoryPublicDto
{
    public Guid Id { get; set; }
    public string NameAr { get; set; } = default!;
    public string NameEn { get; set; } = default!;
    public string? ImageUrl { get; set; }
}

public class CreateCategoryDto
{
    [Required, MaxLength(150)]
    public string NameAr { get; set; } = default!;

    [Required, MaxLength(150)]
    public string NameEn { get; set; } = default!;

    public string? Slug { get; set; }
    public Guid? ParentId {  get; set; }

    [MaxLength(1000)]
    public string? Description { get; set; }

    [MaxLength(500)]
    public string? ImageUrl { get; set; }

    public bool IsActive { get; set; } = true;
}

public class UpdateCategoryDto
{
    [Required, MaxLength(150)]
    public string NameAr { get; set; } = default!;

    [Required, MaxLength(150)]
    public string NameEn { get; set; } = default!;

    public Guid? ParentId { get; set; }

    public string? Slug { get; set; }

    [MaxLength(1000)]
    public string? Description { get; set; }

    [MaxLength(500)]
    public string? ImageUrl { get; set; }

    public bool IsActive { get; set; }
}

public class CategoryQueryDto
{
    public string? Search { get; set; }
    public bool? IsActive { get; set; }
    public bool IncludeDeleted { get; set; } = false;

    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
}