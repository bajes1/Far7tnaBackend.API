using AutoMapper;
using AutoMapper.QueryableExtensions;
using Far7tnaBackend.Application.DTOs.Categories;
using Far7tnaBackend.Application.Interfaces;
using Far7tnaBackend.Domain.Entities;
using Far7tnaBackend.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Far7tnaBackend.Infrastructure.Services;

public class CategoryService : ICategoryService
{
    private readonly AppDbContext _db;
    private readonly IMapper _mapper;

    public CategoryService(AppDbContext db, IMapper mapper)
    {
        _db = db;
        _mapper = mapper;
    }

    // ================== Admin ==================

    public async Task<(IReadOnlyList<CategoryAdminDto> Items, int TotalCount)> GetAllForAdminAsync(CategoryQueryDto query)
    {
        var q = _db.Categories.AsNoTracking().AsQueryable();

        if (!query.IncludeDeleted)
            q = q.Where(x => !x.IsDeleted);

        if (query.IsActive.HasValue)
            q = q.Where(x => x.IsActive == query.IsActive.Value);

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var s = query.Search.Trim();
            q = q.Where(x =>
                x.NameAr.Contains(s) ||
                x.NameEn.Contains(s));
        }

        var total = await q.CountAsync();

        var page = query.Page <= 0 ? 1 : query.Page;
        var pageSize = query.PageSize <= 0 ? 20 : Math.Min(query.PageSize, 200);

        var items = await q
            .OrderByDescending(x => x.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ProjectTo<CategoryAdminDto>(_mapper.ConfigurationProvider)
            .ToListAsync();

        return (items, total);
    }

    public async Task<CategoryAdminDto> GetByIdForAdminAsync(Guid id)
    {
        //var category = await _db.Categories.AsNoTracking()
        //    .FirstOrDefaultAsync(x => x.Id == id);
        var category = await _db.Categories
    .IgnoreQueryFilters()
    .AsNoTracking()
    .FirstOrDefaultAsync(x => x.Id == id);

        if (category is null)
            throw new KeyNotFoundException("Category not found.");

        return _mapper.Map<CategoryAdminDto>(category);
    }

    public async Task<CategoryAdminDto> CreateAsync(CreateCategoryDto dto)
    {
        var nameAr = dto.NameAr.Trim();
        var nameEn = dto.NameEn.Trim();
        var slug = string.IsNullOrWhiteSpace(dto.Slug)
            ? GenerateSlug(nameEn)
            : dto.Slug.Trim();

        if (dto.ParentId.HasValue)
        {
            var parentExists = await _db.Categories.AnyAsync(x => x.Id == dto.ParentId);
            if (!parentExists)
                throw new InvalidOperationException("Parent category not found.");
        }

        var exists = await _db.Categories
            .IgnoreQueryFilters()
            .AnyAsync(x =>
                !x.IsDeleted &&
                (x.NameAr == nameAr || x.NameEn == nameEn || x.Slug == slug));

        if (exists)
            throw new InvalidOperationException("Category already exists.");

        var entity = new Category
        {
            Id = Guid.NewGuid(),
            NameAr = nameAr,
            NameEn = nameEn,
            Slug = slug,
            Description = dto.Description?.Trim(),
            ImageUrl = dto.ImageUrl?.Trim(),
            ParentId = dto.ParentId,
            IsActive = dto.IsActive,
            CreatedAt = DateTime.UtcNow,
            IsDeleted = false
        };

        _db.Categories.Add(entity);
        await _db.SaveChangesAsync();

        return _mapper.Map<CategoryAdminDto>(entity);
    }

    public async Task UpdateAsync(Guid id, UpdateCategoryDto dto)
    {
        var category = await _db.Categories
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(x => x.Id == id);

        if (category is null)
            throw new KeyNotFoundException("Category not found.");

        if (category.IsDeleted)
            throw new InvalidOperationException("Cannot update deleted category.");

        if (dto.ParentId == id)
            throw new InvalidOperationException("Category cannot be its own parent.");

        if (dto.ParentId.HasValue)
        {
            var parentExists = await _db.Categories.AnyAsync(x => x.Id == dto.ParentId);
            if (!parentExists)
                throw new InvalidOperationException("Parent category not found.");
        }

        var nameAr = dto.NameAr.Trim();
        var nameEn = dto.NameEn.Trim();
        var slug = string.IsNullOrWhiteSpace(dto.Slug)
            ? GenerateSlug(nameEn)
            : dto.Slug.Trim();

        var exists = await _db.Categories
            .IgnoreQueryFilters()
            .AnyAsync(x =>
                x.Id != id &&
                !x.IsDeleted &&
                (x.NameAr == nameAr || x.NameEn == nameEn || x.Slug == slug));

        if (exists)
            throw new InvalidOperationException("Category already exists.");

        category.NameAr = nameAr;
        category.NameEn = nameEn;
        category.Slug = slug;
        category.Description = dto.Description?.Trim();
        category.ImageUrl = dto.ImageUrl?.Trim();
        category.ParentId = dto.ParentId;
        category.IsActive = dto.IsActive;
        category.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync();
    }

    public async Task ToggleActiveAsync(Guid id, bool isActive)
    {
        var category = await _db.Categories.FirstOrDefaultAsync(x => x.Id == id);
        if (category is null)
            throw new KeyNotFoundException("Category not found.");

        if (category.IsDeleted)
            throw new InvalidOperationException("Cannot activate/deactivate a deleted category.");

        category.IsActive = isActive;
        category.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync();
    }

    public async Task SoftDeleteAsync(Guid id)
    {
        var category = await _db.Categories.FirstOrDefaultAsync(x => x.Id == id);
        if (category is null)
            throw new KeyNotFoundException("Category not found.");

        if (category.IsDeleted) return;

        category.IsDeleted = true;
        category.IsActive = false;
        category.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync();
    }

    public async Task RestoreAsync(Guid id)
    {
        var category = await _db.Categories.FirstOrDefaultAsync(x => x.Id == id);
        if (category is null)
            throw new KeyNotFoundException("Category not found.");

        if (!category.IsDeleted) return;

        category.IsDeleted = false;
        category.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync();
    }

    public async Task HardDeleteAsync(Guid id)
    {
        var category = await _db.Categories.FirstOrDefaultAsync(x => x.Id == id);
        if (category is null)
            throw new KeyNotFoundException("Category not found.");

        _db.Categories.Remove(category);
        await _db.SaveChangesAsync();
    }

    // ================== Public ==================

    public async Task<IReadOnlyList<CategoryPublicDto>> GetActiveForPublicAsync(string? search = null)
    {
        var q = _db.Categories.AsNoTracking()
            .Where(x => !x.IsDeleted && x.IsActive);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.Trim();
            q = q.Where(x => x.NameAr.Contains(s) || x.NameEn.Contains(s));
        }

        return await q
            .OrderBy(x => x.NameEn)
            .ProjectTo<CategoryPublicDto>(_mapper.ConfigurationProvider)
            .ToListAsync();
    }
    private static string GenerateSlug(string input)
    {
        var s = input.Trim().ToLowerInvariant();
        s = string.Concat(s.Select(ch => char.IsLetterOrDigit(ch) ? ch : '-'));
        while (s.Contains("--")) s = s.Replace("--", "-");
        return s.Trim('-');
    }

}
