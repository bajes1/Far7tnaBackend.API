//using Far7tnaBackend.Application.Common;
//using Far7tnaBackend.Application.DTOs;

//namespace Far7tnaBackend.Api.Application.Interfaces
//{
//    public interface IBookingService
//    {
//        // إنشاء حجز جديد (Customer)
//        Task<Guid> CreateAsync(Guid customerId, BookingCreateDto dto, CancellationToken ct = default);

//        // حجوزات الزبون
//        Task<PagedResult<BookingListItemDto>> GetCustomerBookingsAsync(Guid customerId,PagedRequest request,CancellationToken ct = default);

//        // حجوزات البائع (حسب OwnerUserId)
//        Task<PagedResult<BookingListItemDto>> GetVendorBookingsAsync(
//            Guid vendorOwnerUserId,
//            PagedRequest request,
//            CancellationToken ct = default);

//        // كل الحجوزات (Admin)
//        Task<PagedResult<BookingListItemDto>> GetAllBookingsAsync(
//            PagedRequest request,
//            CancellationToken ct = default);

//        // تفاصيل حجز واحد
//        Task<BookingDetailsDto?> GetByIdAsync(
//            Guid bookingId,
//            CancellationToken ct = default);

//        // تحديث حالة الحجز (Vendor / Admin)
//        Task<bool> UpdateStatusAsync(
//            Guid bookingId,
//            BookingStatus newStatus,
//            Guid actorUserId,
//            CancellationToken ct = default);

//        // إلغاء من الزبون
//        Task<bool> CancelByCustomerAsync(
//            Guid bookingId,
//            Guid customerId,
//            CancellationToken ct = default);
//    }
//}

using Far7tnaBackend.Application.Common;
using Far7tnaBackend.Application.DTOs;

namespace Far7tnaBackend.Application.Interfaces
{
    public interface IBookingService
    {
        // إنشاء حجز جديد (Customer)
        Task<Guid> CreateAsync(
            Guid customerId,
            BookingCreateDto dto,
            CancellationToken ct = default);

        // حجوزات الزبون
        Task<PagedResult<BookingListItemDto>> GetCustomerBookingsAsync(
            Guid customerId,
            PagedRequest request,
            CancellationToken ct = default);

        // حجوزات البائع (حسب OwnerUserId)
        Task<PagedResult<BookingListItemDto>> GetVendorBookingsAsync(
            Guid vendorOwnerUserId,
            PagedRequest request,
            CancellationToken ct = default);

        // كل الحجوزات (Admin)
        Task<PagedResult<BookingListItemDto>> GetAllBookingsAsync(
            PagedRequest request,
            CancellationToken ct = default);

        // تفاصيل حجز واحد
        Task<BookingDetailsDto?> GetByIdAsync(
            Guid bookingId,
            CancellationToken ct = default);

        // تحديث حالة الحجز (Admin / Vendor)
        // actorUserId = Admin UserId أو Vendor OwnerUserId
        Task<bool> UpdateStatusAsync(
            Guid bookingId,
            BookingStatus newStatus,
            Guid actorUserId,
            CancellationToken ct = default);

        // إلغاء الحجز من قبل الزبون
        Task<bool> CancelByCustomerAsync(
            Guid bookingId,
            Guid customerId,
            CancellationToken ct = default);
    }
}
