//using Far7tnaBackend.Application.DTOs;

//namespace Far7tnaBackend.Application.Interfaces;
//public interface IVendorService
//{
//    Task<IEnumerable<VendorDto>> GetAllAsync();
//    Task<VendorDto?> GetByIdAsync(Guid id);
//    Task<VendorDto> CreateAsync(VendorDto dto);
//    Task<VendorDto?> UpdateAsync(Guid id, VendorDto dto);
//    Task<bool> DeleteAsync(Guid id);
//}

//using Far7tnaBackend.Application.DTOs;

//namespace Far7tnaBackend.Application.Interfaces
//{
//    public interface IVendorService
//    {
//        Task<IEnumerable<VendorDto>> GetAllAsync(CancellationToken ct = default);
//        Task<VendorDto?> GetByIdAsync(Guid id, CancellationToken ct = default);

//        Task<VendorDto> CreateAsync(VendorDto dto, CancellationToken ct = default);
//        Task<VendorDto?> UpdateAsync(Guid id, VendorDto dto, CancellationToken ct = default);

//        /// <summary>Soft delete (إلغاء تفعيل) وليس حذف فعلي من الداتا بيس.</summary>
//        Task<bool> DeleteAsync(Guid id, CancellationToken ct = default);
//    }
//}

using Far7tnaBackend.Application.Common;

namespace Far7tnaBackend.Application.Vendors;

public interface IVendorService
{
    Task<PagedResult<VendorListItemDto>> GetPagedAsync(
        int page,
        int pageSize,
        string? search,
        bool? onlyActive,
        CancellationToken ct = default);

    Task<VendorDetailDto?> GetByIdAsync(Guid id, CancellationToken ct = default);

    Task<VendorDetailDto> CreateAsync(VendorCreateDto dto, CancellationToken ct = default);

    Task<VendorDetailDto?> UpdateAsync(Guid id, VendorUpdateDto dto, CancellationToken ct = default);

    Task<bool> SoftDeleteAsync(Guid id, CancellationToken ct = default);

    // ===== NEW: Public =====
    Task<PagedResult<VendorListItemDto>> GetPublicPagedAsync(
        int page,
        int pageSize,
        string? search,
        CancellationToken ct = default);

}
