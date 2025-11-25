namespace Far7tnaBackend.Application.DTOs.Categories
{
    public record CategoryCreateDto(string Name, string? Slug, string? Description, bool IsActive = true);
    public record CategoryUpdateDto(string Name, string? Slug, string? Description, bool IsActive = true);
    public record CategoryQueryDto(int Page = 1, int PageSize = 20, string? Search = null, bool? IsActive = null);
    public record CategoryListItemDto(Guid Id, string Name, string? Slug, bool IsActive, DateTime CreatedAt);
}
