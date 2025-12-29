using Far7tnaBackend.Application.DTOs.Categories;

namespace Far7tnaBackend.Application.Interfaces;

public interface ICategoryService
{
    // Admin
    Task<(IReadOnlyList<CategoryAdminDto> Items, int TotalCount)> GetAllForAdminAsync(CategoryQueryDto query);
    Task<CategoryAdminDto> GetByIdForAdminAsync(Guid id);
    Task<CategoryAdminDto> CreateAsync(CreateCategoryDto dto);
    Task UpdateAsync(Guid id, UpdateCategoryDto dto);
    Task ToggleActiveAsync(Guid id, bool isActive);
    Task SoftDeleteAsync(Guid id);
    Task RestoreAsync(Guid id);
    Task HardDeleteAsync(Guid id);

    // Public
    Task<IReadOnlyList<CategoryPublicDto>> GetActiveForPublicAsync(string? search = null);
}
