//using Far7tnaBackend.Application.DTOs;

//namespace Far7tnaBackend.Application.Interfaces
//{
//    public interface IListingService
//    {
//        Task<IEnumerable<ListingDto>> GetAllAsync(CancellationToken ct = default);
//        Task<ListingDto?> GetByIdAsync(Guid id, CancellationToken ct = default);
//        Task<ListingDto> CreateAsync(ListingCreateDto dto, CancellationToken ct = default);
//        Task<ListingDto?> UpdateAsync(Guid id, ListingUpdateDto dto, CancellationToken ct = default);
//        Task<bool> DeleteAsync(Guid id, CancellationToken ct = default); // حذف منطقي أو فعلي حسب ما نعمل تحت
//    }
//}

using Far7tnaBackend.Application.DTOs;

namespace Far7tnaBackend.Application.Interfaces
{
    public interface IListingService
    {
        Task<IEnumerable<ListingDto>> GetAllAsync(CancellationToken ct = default);
        Task<ListingDto?> GetByIdAsync(Guid id, CancellationToken ct = default);
        Task<ListingDto> CreateAsync(ListingCreateDto dto, CancellationToken ct = default);
        Task<ListingDto?> UpdateAsync(Guid id, ListingUpdateDto dto, CancellationToken ct = default);
        Task<bool> DeleteAsync(Guid id, CancellationToken ct = default); // Soft delete
    }
}

