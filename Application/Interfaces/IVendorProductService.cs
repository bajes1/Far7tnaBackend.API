using Far7tnaBackend.Application.DTOs;
using Far7tnaBackend.Application.Common; // ApiResponse / PagedResult (عدّل النيمسبيس حسب عندك)

namespace Far7tnaBackend.Infrastructure.Services;

public interface IVendorProductService
{
    Task<ApiResponse<PagedResult<VendorProductListItemDto>>> GetMyProductsAsync(
        Guid userId, int page, int pageSize, string? search, CancellationToken ct);

    Task<ApiResponse<VendorProductDetailsDto>> GetMyProductByIdAsync(Guid userId, Guid productId, CancellationToken ct);

    Task<ApiResponse<Guid>> CreateMyProductAsync(Guid userId, VendorProductCreateDto dto, CancellationToken ct);

    Task<ApiResponse> UpdateMyProductAsync(Guid userId, Guid productId, VendorProductUpdateDto dto, CancellationToken ct);

    Task<ApiResponse> DeleteMyProductAsync(Guid userId, Guid productId, CancellationToken ct);

    Task<ApiResponse> SetFlagsAsync(Guid userId, Guid productId, VendorProductSetFlagsDto dto, CancellationToken ct);

    Task<ApiResponse<string>> UploadImageAsync(Guid userId, Guid productId, IFormFile file, CancellationToken ct);
}
