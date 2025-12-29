using Far7tnaBackend.Application.Common;
using Far7tnaBackend.Application.DTOs;
using Far7tnaBackend.Domain.Entities;
using Far7tnaBackend.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Far7tnaBackend.Infrastructure.Services;

public sealed class VendorProductService : IVendorProductService
{
    private readonly AppDbContext _db;
    private readonly IWebHostEnvironment _env;

    public VendorProductService(AppDbContext db, IWebHostEnvironment env)
    {
        _db = db;
        _env = env;
    }

    private Task<Vendor?> GetVendorForUserAsync(Guid userId, CancellationToken ct)
        => _db.Vendors.AsNoTracking()
            .FirstOrDefaultAsync(v => v.OwnerUserId == userId && !v.IsDeleted, ct);

    public async Task<ApiResponse<PagedResult<VendorProductListItemDto>>> GetMyProductsAsync(
        Guid userId, int page, int pageSize, string? search, CancellationToken ct)
    {
        page = page < 1 ? 1 : page;
        pageSize = pageSize < 1 ? 10 : pageSize;

        var vendor = await GetVendorForUserAsync(userId, ct);
        if (vendor == null)
            return ApiResponse<PagedResult<VendorProductListItemDto>>.Fail("Vendor profile not found.");

        var q = _db.Products.AsNoTracking()
            .Where(p => p.VendorId == vendor.Id && !p.IsDeleted);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.Trim();
            q = q.Where(p => p.Name.Contains(s));
        }

        var total = await q.CountAsync(ct);

        var items = await q
            .OrderByDescending(p => p.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(p => new VendorProductListItemDto
            {
                Id = p.Id,
                Name = p.Name,
                Price = p.Price,
                Stock = p.Stock,
                IsAvailable = p.IsAvailable,
                IsPurchasable = p.IsPurchasable,
                ImageUrl = p.ImageUrl,
                CategoryId = p.CategoryId,
                CreatedAt = p.CreatedAt
            })
            .ToListAsync(ct);

        return ApiResponse<PagedResult<VendorProductListItemDto>>.Ok(
            new PagedResult<VendorProductListItemDto>(items, total, page, pageSize)
        );
    }

    public async Task<ApiResponse<VendorProductDetailsDto>> GetMyProductByIdAsync(Guid userId, Guid productId, CancellationToken ct)
    {
        var vendor = await GetVendorForUserAsync(userId, ct);
        if (vendor == null)
            return ApiResponse<VendorProductDetailsDto>.Fail("Vendor profile not found.");

        var p = await _db.Products.AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == productId && x.VendorId == vendor.Id && !x.IsDeleted, ct);

        if (p == null)
            return ApiResponse<VendorProductDetailsDto>.Fail("Product not found.");

        return ApiResponse<VendorProductDetailsDto>.Ok(new VendorProductDetailsDto
        {
            Id = p.Id,
            Name = p.Name,
            Description = p.Description,
            Price = p.Price,
            Stock = p.Stock,
            IsAvailable = p.IsAvailable,
            IsPurchasable = p.IsPurchasable,
            ImageUrl = p.ImageUrl,
            CategoryId = p.CategoryId
        });
    }

    public async Task<ApiResponse<Guid>> CreateMyProductAsync(Guid userId, VendorProductCreateDto dto, CancellationToken ct)
    {
        var vendor = await _db.Vendors.FirstOrDefaultAsync(v => v.OwnerUserId == userId && !v.IsDeleted, ct);
        if (vendor == null)
            return ApiResponse<Guid>.Fail("Vendor profile not found.");

        var name = (dto.Name ?? string.Empty).Trim();
        if (string.IsNullOrWhiteSpace(name))
            return ApiResponse<Guid>.Fail("Name is required.");

        var p = new Product
        {
            Name = name,
            Description = dto.Description,
            Price = dto.Price,
            Stock = dto.Stock,
            VendorId = vendor.Id,
            CategoryId = dto.CategoryId,
            IsAvailable = dto.IsAvailable,
            IsPurchasable = dto.IsPurchasable,
        };

        _db.Products.Add(p);
        await _db.SaveChangesAsync(ct);

        return ApiResponse<Guid>.Ok(p.Id);
    }

    public async Task<ApiResponse> UpdateMyProductAsync(Guid userId, Guid productId, VendorProductUpdateDto dto, CancellationToken ct)
    {
        var vendor = await _db.Vendors.FirstOrDefaultAsync(v => v.OwnerUserId == userId && !v.IsDeleted, ct);
        if (vendor == null) return ApiResponse.Fail("Vendor profile not found.");

        var p = await _db.Products.FirstOrDefaultAsync(x => x.Id == productId && x.VendorId == vendor.Id && !x.IsDeleted, ct);
        if (p == null) return ApiResponse.Fail("Product not found.");

        var name = (dto.Name ?? string.Empty).Trim();
        if (string.IsNullOrWhiteSpace(name))
            return ApiResponse.Fail("Name is required.");

        p.Name = name;
        p.Description = dto.Description;
        p.Price = dto.Price;
        p.Stock = dto.Stock;
        p.CategoryId = dto.CategoryId;
        p.IsAvailable = dto.IsAvailable;
        p.IsPurchasable = dto.IsPurchasable;
        p.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync(ct);
        return ApiResponse.Ok("Updated successfully.");
    }

    public async Task<ApiResponse> DeleteMyProductAsync(Guid userId, Guid productId, CancellationToken ct)
    {
        var vendor = await _db.Vendors.FirstOrDefaultAsync(v => v.OwnerUserId == userId && !v.IsDeleted, ct);
        if (vendor == null) return ApiResponse.Fail("Vendor profile not found.");

        var p = await _db.Products.FirstOrDefaultAsync(x => x.Id == productId && x.VendorId == vendor.Id && !x.IsDeleted, ct);
        if (p == null) return ApiResponse.Fail("Product not found.");

        p.IsDeleted = true;
        p.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync(ct);
        return ApiResponse.Ok("Deleted successfully.");
    }

    public async Task<ApiResponse> SetFlagsAsync(Guid userId, Guid productId, VendorProductSetFlagsDto dto, CancellationToken ct)
    {
        var vendor = await _db.Vendors.FirstOrDefaultAsync(v => v.OwnerUserId == userId && !v.IsDeleted, ct);
        if (vendor == null) return ApiResponse.Fail("Vendor profile not found.");

        var p = await _db.Products.FirstOrDefaultAsync(x => x.Id == productId && x.VendorId == vendor.Id && !x.IsDeleted, ct);
        if (p == null) return ApiResponse.Fail("Product not found.");

        if (dto.IsAvailable.HasValue) p.IsAvailable = dto.IsAvailable.Value;
        if (dto.IsPurchasable.HasValue) p.IsPurchasable = dto.IsPurchasable.Value;

        p.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync(ct);

        return ApiResponse.Ok("Updated successfully.");
    }

    public async Task<ApiResponse<string>> UploadImageAsync(Guid userId, Guid productId, IFormFile file, CancellationToken ct)
    {
        if (file == null || file.Length == 0)
            return ApiResponse<string>.Fail("Empty file.");

        var vendor = await _db.Vendors.FirstOrDefaultAsync(v => v.OwnerUserId == userId && !v.IsDeleted, ct);
        if (vendor == null)
            return ApiResponse<string>.Fail("Vendor profile not found.");

        var p = await _db.Products.FirstOrDefaultAsync(x => x.Id == productId && x.VendorId == vendor.Id && !x.IsDeleted, ct);
        if (p == null)
            return ApiResponse<string>.Fail("Product not found.");

        var webRoot = _env.WebRootPath;
        if (string.IsNullOrWhiteSpace(webRoot))
            webRoot = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");

        var uploadsRoot = Path.Combine(webRoot, "uploads", "products");
        Directory.CreateDirectory(uploadsRoot);

        var ext = Path.GetExtension(file.FileName);
        if (string.IsNullOrWhiteSpace(ext)) ext = ".jpg";

        var fileName = $"{productId:N}_{DateTime.UtcNow:yyyyMMddHHmmss}{ext}";
        var fullPath = Path.Combine(uploadsRoot, fileName);

        await using (var stream = File.Create(fullPath))
            await file.CopyToAsync(stream, ct);

        p.ImageUrl = $"/uploads/products/{fileName}";
        p.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync(ct);

        return ApiResponse<string>.Ok(p.ImageUrl);
    }
}
