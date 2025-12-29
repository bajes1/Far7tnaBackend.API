////using Far7tnaBackend.Api.Application.Interfaces;
////using Far7tnaBackend.Application.Common;
////using Far7tnaBackend.Application.DTOs;
////using Far7tnaBackend.Application.Interfaces;
////using Far7tnaBackend.Domain.Entities;
////using Far7tnaBackend.Infrastructure.Persistence;
////using Microsoft.EntityFrameworkCore;

////namespace Far7tnaBackend.Infrastructure.Services
////{
////    public class BookingService : IBookingService
////    {
////        private readonly AppDbContext _db;
////        private readonly INotificationSender _notify;

////        public BookingService(AppDbContext db, INotificationSender notify)
////        {
////            _db = db;
////            _notify = notify;
////        }

////        // ========== Core Query Helper ==========

////        private IQueryable<Booking> BaseQuery()
////        {
////            return _db.Bookings
////                .AsNoTracking()
////                .Include(b => b.Service)
////                .Include(b => b.Vendor)
////                .Include(b => b.Customer)
////                .Where(b => !b.IsDeleted);
////        }

////        // ========== Create Booking ==========

////        public async Task<Guid> CreateAsync(Guid customerId, BookingCreateDto dto, CancellationToken ct = default)
////        {
////            // تأكد إن الـ Service موجود و Bookable
////            var svc = await _db.Services
////                .AsNoTracking()
////                .FirstOrDefaultAsync(s => s.Id == dto.ServiceId && !s.IsDeleted, ct);

////            if (svc == null)
////                throw new InvalidOperationException("Service not found");

////            if (!svc.IsBookable)
////                throw new InvalidOperationException("This service cannot be booked");

////            // تأكد ما في حجز بنفس التوقيت لنفس الـ Service
////            var conflict = await _db.Bookings.AnyAsync(b =>
////                    !b.IsDeleted &&
////                    b.ServiceId == dto.ServiceId &&
////                    b.DateUtc == dto.DateUtc &&
////                    b.Status != "Cancelled",
////                ct);

////            if (conflict)
////                throw new InvalidOperationException("Time slot already booked");

////            var booking = new Booking
////            {
////                Id = Guid.NewGuid(),
////                ServiceId = svc.Id,
////                VendorId = svc.VendorId,
////                CustomerId = customerId,
////                DateUtc = dto.DateUtc,
////                Notes = dto.Notes,
////                Status = dto.Status.ToString(),
////                DepositAmount = dto.DepositAmount,
////                IsRefundableDeposit = dto.IsRefundableDeposit,
////                TotalAmount = dto.DepositAmount ?? svc.Price,
////                IsPaid = false,
////                CreatedAt = DateTime.UtcNow
////            };

////            _db.Bookings.Add(booking);
////            await _db.SaveChangesAsync(ct);

////            // إشعار للتاجر
////            await _notify.SendAsync(
////                booking.VendorId,
////                "New booking",
////                $"New booking for service '{svc.Title}' on {dto.DateUtc:u}"
////            );

////            return booking.Id;
////        }

////        // ========== Queries ==========

////        public async Task<PagedResult<BookingListItemDto>> GetCustomerBookingsAsync(Guid customerId, PagedRequest request, CancellationToken ct = default)
////        {
////            var query = BaseQuery()
////                .Where(b => b.CustomerId == customerId)
////                .OrderByDescending(b => b.CreatedAt);

////            var total = await query.CountAsync(ct);

////            var pageBookings = await query
////                .Skip((request.Page - 1) * request.PageSize)
////                .Take(request.PageSize)
////                .ToListAsync(ct);

////            var items = pageBookings.Select(MapToListItem).ToList();

////            return new PagedResult<BookingListItemDto>(items, total, request.Page, request.PageSize);
////        }

////        public async Task<PagedResult<BookingListItemDto>> GetVendorBookingsAsync(Guid vendorOwnerUserId, PagedRequest request, CancellationToken ct = default)
////        {
////            var query = BaseQuery()
////                .Where(b => b.Vendor.OwnerUserId == vendorOwnerUserId)
////                .OrderByDescending(b => b.CreatedAt);

////            var total = await query.CountAsync(ct);

////            var pageBookings = await query
////                .Skip((request.Page - 1) * request.PageSize)
////                .Take(request.PageSize)
////                .ToListAsync(ct);

////            var items = pageBookings.Select(MapToListItem).ToList();

////            return new PagedResult<BookingListItemDto>(items, total, request.Page, request.PageSize);
////        }

////        public async Task<PagedResult<BookingListItemDto>> GetAllBookingsAsync(PagedRequest request, CancellationToken ct = default)
////        {
////            var query = BaseQuery()
////                .OrderByDescending(b => b.CreatedAt);

////            var total = await query.CountAsync(ct);

////            var pageBookings = await query
////                .Skip((request.Page - 1) * request.PageSize)
////                .Take(request.PageSize)
////                .ToListAsync(ct);

////            var items = pageBookings.Select(MapToListItem).ToList();

////            return new PagedResult<BookingListItemDto>(items, total, request.Page, request.PageSize);
////        }

////        // ========== Details ==========

////        public async Task<BookingDetailsDto?> GetByIdAsync(Guid bookingId, CancellationToken ct = default)
////        {
////            var b = await BaseQuery()
////                .FirstOrDefaultAsync(x => x.Id == bookingId, ct);

////            if (b == null) return null;

////            var statusEnum = Enum.TryParse<BookingStatus>(b.Status, out var st)
////                ? st
////                : BookingStatus.Pending;

////            return new BookingDetailsDto
////            {
////                Id = b.Id,
////                ServiceTitle = b.Service?.Title ?? "Unknown service",
////                ServiceDescription = b.Service?.Description ?? "",
////                VendorName = b.Vendor?.Name ?? "Unknown vendor",
////                CustomerName = b.Customer?.FullName ?? "Unknown customer",

////                DateUtc = b.DateUtc,
////                Status = statusEnum,
////                Notes = b.Notes,

////                DepositAmount = b.DepositAmount,
////                IsRefundableDeposit = b.IsRefundableDeposit,
////                TotalAmount = b.TotalAmount,
////                IsPaid = b.IsPaid,

////                CreatedAt = b.CreatedAt
////            };
////        }

////        // ========== Update Status (Vendor/Admin) ==========

////        public async Task<bool> UpdateStatusAsync(Guid bookingId,BookingStatus newStatus,CancellationToken ct = default)
////        {
////            var booking = await _db.Bookings
////                .FirstOrDefaultAsync(b => b.Id == bookingId && !b.IsDeleted, ct);

////            if (booking == null)
////                return false;

////            booking.Status = newStatus.ToString();
////            booking.UpdatedAt = DateTime.UtcNow;

////            await _db.SaveChangesAsync(ct);

////            // إشعار للزبون
////            await _notify.SendAsync(
////                booking.CustomerId,
////                "Booking status updated",
////                $"Status: {newStatus}"
////            );

////            return true;
////        }

////        // ========== Cancel By Customer ==========

////        public async Task<bool> CancelByCustomerAsync(Guid bookingId,Guid customerId,CancellationToken ct = default)
////        {
////            var booking = await _db.Bookings
////                .FirstOrDefaultAsync(b => b.Id == bookingId && !b.IsDeleted, ct);

////            if (booking == null)
////                return false;

////            if (booking.CustomerId != customerId)
////                return false; // مش صاحب الحجز

////            if (booking.Status is "Completed" or "Cancelled")
////                return false;

////            booking.Status = BookingStatus.Cancelled.ToString();
////            booking.UpdatedAt = DateTime.UtcNow;

////            await _db.SaveChangesAsync(ct);

////            await _notify.SendAsync(
////                booking.VendorId,
////                "Booking cancelled",
////                $"Customer cancelled booking on {booking.DateUtc:u}"
////            );

////            return true;
////        }

////        // ========== Mapping Helper ==========

////        private static BookingListItemDto MapToListItem(Booking b)
////        {
////            var statusEnum = Enum.TryParse<BookingStatus>(b.Status, out var st)
////                ? st
////                : BookingStatus.Pending;

////            var serviceTitle = b.Service?.Title ?? "Unknown service";
////            var vendorName = b.Vendor?.Name ?? "Unknown vendor";
////            var customerName = b.Customer?.FullName ?? "Unknown customer";

////            return new BookingListItemDto
////            {
////                Id = b.Id,
////                ServiceTitle = serviceTitle,
////                VendorName = vendorName,
////                CustomerName = customerName,
////                DateUtc = b.DateUtc,
////                Status = statusEnum,
////                Notes = b.Notes,
////                TotalAmount = b.TotalAmount,
////                DepositAmount = b.DepositAmount,
////                IsPaid = b.IsPaid
////            };
////        }

////        Task<Booking> IBookingService.CreateAsync(Guid customerId, BookingCreateDto dto, CancellationToken ct)
////        {
////            throw new NotImplementedException();
////        }
////    }
////}


//using Far7tnaBackend.Api.Application.Interfaces;
//using Far7tnaBackend.Application.Common;
//using Far7tnaBackend.Application.DTOs;
//using Far7tnaBackend.Application.Interfaces;
//using Far7tnaBackend.Domain.Entities;
//using Far7tnaBackend.Infrastructure.Persistence;
//using Microsoft.EntityFrameworkCore;

//namespace Far7tnaBackend.Infrastructure.Services
//{
//    public class BookingService : IBookingService
//    {
//        private readonly AppDbContext _db;
//        private readonly INotificationSender _notify;

//        public BookingService(AppDbContext db, INotificationSender notify)
//        {
//            _db = db;
//            _notify = notify;
//        }

//        // ================== Base Query ==================

//        private IQueryable<Booking> BaseQuery()
//        {
//            return _db.Bookings
//                .AsNoTracking()
//                .Include(b => b.Service)
//                .Include(b => b.Vendor)
//                .Include(b => b.Customer)
//                .Where(b => !b.IsDeleted);
//        }

//        // ================== Create ==================

//        public async Task<Guid> CreateAsync(Guid customerId, BookingCreateDto dto, CancellationToken ct = default)
//        {
//            var svc = await _db.Services
//                .AsNoTracking()
//                .FirstOrDefaultAsync(s => s.Id == dto.ServiceId && !s.IsDeleted, ct);

//            if (svc is null)
//                throw new InvalidOperationException("Service not found.");

//            if (!svc.IsBookable)
//                throw new InvalidOperationException("This service cannot be booked (only purchasable).");

//            // منع تضارب المواعيد
//            var conflict = await _db.Bookings.AnyAsync(b =>
//                    !b.IsDeleted &&
//                    b.ServiceId == svc.Id &&
//                    b.DateUtc == dto.DateUtc &&
//                    b.Status != BookingStatus.Cancelled.ToString() &&
//                    b.Status != BookingStatus.Rejected.ToString(),
//                ct);

//            if (conflict)
//                throw new InvalidOperationException("Time slot already booked.");

//            // TotalAmount: لو ما انبعت عربون نستخدم سعر الخدمة
//            var totalAmount = dto.DepositAmount ?? svc.Price;

//            var booking = new Booking
//            {
//                Id = Guid.NewGuid(),
//                ServiceId = svc.Id,
//                VendorId = svc.VendorId,
//                CustomerId = customerId,
//                DateUtc = dto.DateUtc,
//                Notes = dto.Notes,
//                Status = dto.Status.ToString(),
//                DepositAmount = dto.DepositAmount,
//                IsRefundableDeposit = dto.IsRefundableDeposit,
//                TotalAmount = totalAmount,
//                IsPaid = false,
//                CreatedAt = DateTime.UtcNow
//            };

//            _db.Bookings.Add(booking);
//            await _db.SaveChangesAsync(ct);

//            // إشعارات بسيطة (اختيارية – حالياً NoOp عندك)
//            // إشعار للزبون:
//            await _notify.SendAsync(
//                customerId,
//                "Booking created",
//                $"Your booking for '{svc.Title}' on {dto.DateUtc:u} was created.",
//                ct);

//            // إشعار لصاحب البائع (لو موجود)
//            var vendorOwnerId = await _db.Vendors
//                .Where(v => v.Id == svc.VendorId && !v.IsDeleted)
//                .Select(v => v.OwnerUserId)
//                .FirstOrDefaultAsync(ct);

//            if (vendorOwnerId != Guid.Empty)
//            {
//                await _notify.SendAsync(
//                    vendorOwnerId,
//                    "New booking",
//                    $"You received a new booking for '{svc.Title}' on {dto.DateUtc:u}.",
//                    ct);
//            }

//            return booking.Id;
//        }

//        // ================== Customer Bookings ==================

//        public async Task<PagedResult<BookingListItemDto>> GetCustomerBookingsAsync(
//            Guid customerId,
//            PagedRequest request,
//            CancellationToken ct = default)
//        {
//            var query = BaseQuery()
//                .Where(b => b.CustomerId == customerId)
//                .OrderByDescending(b => b.CreatedAt);

//            var total = await query.CountAsync(ct);

//            var pageBookings = await query
//                .Skip((request.Page - 1) * request.PageSize)
//                .Take(request.PageSize)
//                .ToListAsync(ct);

//            var items = pageBookings.Select(MapToListItem).ToList();

//            return new PagedResult<BookingListItemDto>(items, total, request.Page, request.PageSize);
//        }

//        // ================== Vendor Bookings ==================

//        public async Task<PagedResult<BookingListItemDto>> GetVendorBookingsAsync(
//            Guid vendorOwnerUserId,
//            PagedRequest request,
//            CancellationToken ct = default)
//        {
//            // نجيب Vendor(s) اللي هذا اليوزر هو صاحبهم
//            var vendorIds = await _db.Vendors
//                .AsNoTracking()
//                .Where(v => !v.IsDeleted && v.OwnerUserId == vendorOwnerUserId)
//                .Select(v => v.Id)
//                .ToListAsync(ct);

//            if (vendorIds.Count == 0)
//            {
//                return new PagedResult<BookingListItemDto>(
//                    new List<BookingListItemDto>(), 0, request.Page, request.PageSize);
//            }

//            var query = BaseQuery()
//                .Where(b => vendorIds.Contains(b.VendorId))
//                .OrderByDescending(b => b.CreatedAt);

//            var total = await query.CountAsync(ct);

//            var pageBookings = await query
//                .Skip((request.Page - 1) * request.PageSize)
//                .Take(request.PageSize)
//                .ToListAsync(ct);

//            var items = pageBookings.Select(MapToListItem).ToList();

//            return new PagedResult<BookingListItemDto>(items, total, request.Page, request.PageSize);
//        }

//        // ================== Admin – All Bookings ==================

//        public async Task<PagedResult<BookingListItemDto>> GetAllBookingsAsync(
//            PagedRequest request,
//            CancellationToken ct = default)
//        {
//            var query = BaseQuery()
//                .OrderByDescending(b => b.CreatedAt);

//            var total = await query.CountAsync(ct);

//            var pageBookings = await query
//                .Skip((request.Page - 1) * request.PageSize)
//                .Take(request.PageSize)
//                .ToListAsync(ct);

//            var items = pageBookings.Select(MapToListItem).ToList();

//            return new PagedResult<BookingListItemDto>(items, total, request.Page, request.PageSize);
//        }

//        // ================== Details ==================

//        public async Task<BookingDetailsDto?> GetByIdAsync(Guid bookingId, CancellationToken ct = default)
//        {
//            var b = await BaseQuery()
//                .FirstOrDefaultAsync(x => x.Id == bookingId, ct);

//            if (b is null) return null;

//            var statusEnum = Enum.TryParse<BookingStatus>(b.Status, out var st)
//                ? st
//                : BookingStatus.Pending;

//            return new BookingDetailsDto
//            {
//                Id = b.Id,
//                ServiceTitle = b.Service?.Title ?? "-",
//                ServiceDescription = b.Service?.Description ?? "",
//                VendorName = b.Vendor?.Name ?? "-",
//                CustomerName = b.Customer?.FullName ?? "-",
//                DateUtc = b.DateUtc,
//                Status = statusEnum,
//                Notes = b.Notes,
//                DepositAmount = b.DepositAmount,
//                IsRefundableDeposit = b.IsRefundableDeposit,
//                TotalAmount = b.TotalAmount,
//                IsPaid = b.IsPaid,
//                CreatedAt = b.CreatedAt
//            };
//        }

//        // ================== Update Status ==================

//        public async Task<bool> UpdateStatusAsync(
//            Guid bookingId,
//            BookingStatus newStatus,
//            Guid actorUserId,
//            CancellationToken ct = default)
//        {
//            var booking = await _db.Bookings
//                .Include(b => b.Customer)
//                .Include(b => b.Vendor)
//                .FirstOrDefaultAsync(b => b.Id == bookingId && !b.IsDeleted, ct);

//            if (booking is null)
//                return false;

//            booking.Status = newStatus.ToString();
//            if (newStatus == BookingStatus.Completed)
//                booking.IsPaid = true;

//            booking.UpdatedAt = DateTime.UtcNow;

//            await _db.SaveChangesAsync(ct);

//            // إشعار للطرف الآخر (ببساطة: نرسل للزبون)
//            await _notify.SendAsync(
//                booking.CustomerId,
//                "Booking status updated",
//                $"Your booking status is now {newStatus}",
//                ct);

//            return true;
//        }

//        // ================== Cancel By Customer ==================

//        public async Task<bool> CancelByCustomerAsync(
//            Guid bookingId,
//            Guid customerId,
//            CancellationToken ct = default)
//        {
//            var booking = await _db.Bookings
//                .Include(b => b.Vendor)
//                .FirstOrDefaultAsync(b => b.Id == bookingId && !b.IsDeleted, ct);

//            if (booking is null || booking.CustomerId != customerId)
//                return false;

//            if (Enum.TryParse<BookingStatus>(booking.Status, out var currentStatus))
//            {
//                if (currentStatus == BookingStatus.Completed ||
//                    currentStatus == BookingStatus.Cancelled)
//                {
//                    return false;
//                }
//            }

//            booking.Status = BookingStatus.Cancelled.ToString();
//            booking.UpdatedAt = DateTime.UtcNow;

//            await _db.SaveChangesAsync(ct);

//            // إشعار لصاحب البائع (لو موجود)
//            var ownerUserId = await _db.Vendors
//                .Where(v => v.Id == booking.VendorId && !v.IsDeleted)
//                .Select(v => v.OwnerUserId)
//                .FirstOrDefaultAsync(ct);

//            if (ownerUserId != Guid.Empty)
//            {
//                await _notify.SendAsync(
//                    ownerUserId,
//                    "Booking cancelled",
//                    $"A booking was cancelled on {booking.DateUtc:u}.",
//                    ct);
//            }

//            return true;
//        }

//        // ================== Mapping Helper ==================

//        private static BookingListItemDto MapToListItem(Booking b)
//        {
//            var statusEnum = Enum.TryParse<BookingStatus>(b.Status, out var st)
//                ? st
//                : BookingStatus.Pending;

//            return new BookingListItemDto
//            {
//                Id = b.Id,
//                ServiceTitle = b.Service?.Title ?? "-",
//                VendorName = b.Vendor?.Name ?? "-",
//                CustomerName = b.Customer?.FullName ?? "-",
//                DateUtc = b.DateUtc,
//                Status = statusEnum,
//                Notes = b.Notes,
//                TotalAmount = b.TotalAmount,
//                DepositAmount = b.DepositAmount,
//                IsPaid = b.IsPaid
//            };
//        }
//    }
//}

using Far7tnaBackend.Api.Application.Interfaces;
using Far7tnaBackend.Application.Common;
using Far7tnaBackend.Application.DTOs;
using Far7tnaBackend.Application.Interfaces;
using Far7tnaBackend.Domain.Entities;
using Far7tnaBackend.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Far7tnaBackend.Infrastructure.Services
{
    public class BookingService : IBookingService
    {
        private readonly AppDbContext _db;
        private readonly INotificationSender _notify;

        public BookingService(AppDbContext db, INotificationSender notify)
        {
            _db = db;
            _notify = notify;
        }

        private IQueryable<Booking> BaseQuery()
        {
            return _db.Bookings
                .AsNoTracking()
                .Include(b => b.Service)
                .Include(b => b.Vendor)
                .Include(b => b.Customer)
                .Where(b => !b.IsDeleted);
        }

        // ================== Create ==================
        public async Task<Guid> CreateAsync(Guid customerId, BookingCreateDto dto, CancellationToken ct = default)
        {
            var svc = await _db.Services
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.Id == dto.ServiceId && !s.IsDeleted, ct);

            if (svc is null)
                throw new InvalidOperationException("Service not found.");

            if (!svc.IsBookable)
                throw new InvalidOperationException("This service cannot be booked (only purchasable).");

            if (dto.DateUtc == default)
                throw new InvalidOperationException("DateUtc is required.");

            // منع تضارب المواعيد (نفس service + نفس الوقت + ليست ملغاة/مرفوضة)
            var conflict = await _db.Bookings.AnyAsync(b =>
                    !b.IsDeleted &&
                    b.ServiceId == svc.Id &&
                    b.DateUtc == dto.DateUtc &&
                    b.Status != BookingStatus.Cancelled.ToString() &&
                    b.Status != BookingStatus.Rejected.ToString(),
                ct);

            if (conflict)
                throw new InvalidOperationException("Time slot already booked.");

            var totalAmount = svc.Price; // السعر الحقيقي
            var deposit = dto.DepositAmount;

            if (deposit.HasValue)
            {
                if (deposit.Value < 0)
                    throw new InvalidOperationException("DepositAmount cannot be negative.");

                if (deposit.Value > totalAmount)
                    throw new InvalidOperationException("DepositAmount cannot be greater than total amount.");
            }

            var booking = new Booking
            {
                Id = Guid.NewGuid(),
                ServiceId = svc.Id,
                VendorId = svc.VendorId,
                CustomerId = customerId,
                DateUtc = dto.DateUtc,
                Notes = dto.Notes,

                // ✅ دائما Pending عند الإنشاء
                Status = BookingStatus.Pending.ToString(),

                DepositAmount = deposit,
                IsRefundableDeposit = dto.IsRefundableDeposit,
                TotalAmount = totalAmount,
                IsPaid = false,

                CreatedAt = DateTime.UtcNow
            };

            _db.Bookings.Add(booking);
            await _db.SaveChangesAsync(ct);

            // إشعار للزبون
            await _notify.SendAsync(
                customerId,
                "Booking created",
                $"Your booking for '{svc.Title}' on {dto.DateUtc:u} was created.",
                ct);

            // إشعار لصاحب البائع (OwnerUserId)
            var vendorOwnerId = await _db.Vendors
                .Where(v => v.Id == svc.VendorId && !v.IsDeleted)
                .Select(v => v.OwnerUserId)
                .FirstOrDefaultAsync(ct);

            if (vendorOwnerId != Guid.Empty)
            {
                await _notify.SendAsync(
                    vendorOwnerId,
                    "New booking",
                    $"You received a new booking for '{svc.Title}' on {dto.DateUtc:u}.",
                    ct);
            }

            return booking.Id;
        }

        // ================== Customer Bookings ==================
        public async Task<PagedResult<BookingListItemDto>> GetCustomerBookingsAsync(
            Guid customerId,
            PagedRequest request,
            CancellationToken ct = default)
        {
            var query = BaseQuery().Where(b => b.CustomerId == customerId);

            query = ApplyFilters(query, request);
            query = ApplySorting(query, request);

            var total = await query.CountAsync(ct);

            var pageBookings = await query
                .Skip((request.Page - 1) * request.PageSize)
                .Take(request.PageSize)
                .ToListAsync(ct);

            var items = pageBookings.Select(MapToListItem).ToList();
            return new PagedResult<BookingListItemDto>(items, total, request.Page, request.PageSize);
        }

        // ================== Vendor Bookings ==================
        public async Task<PagedResult<BookingListItemDto>> GetVendorBookingsAsync(
            Guid vendorOwnerUserId,
            PagedRequest request,
            CancellationToken ct = default)
        {
            var vendorIds = await _db.Vendors
                .AsNoTracking()
                .Where(v => !v.IsDeleted && v.OwnerUserId == vendorOwnerUserId)
                .Select(v => v.Id)
                .ToListAsync(ct);

            if (vendorIds.Count == 0)
                return new PagedResult<BookingListItemDto>(new List<BookingListItemDto>(), 0, request.Page, request.PageSize);

            var query = BaseQuery().Where(b => vendorIds.Contains(b.VendorId));

            query = ApplyFilters(query, request);
            query = ApplySorting(query, request);

            var total = await query.CountAsync(ct);

            var pageBookings = await query
                .Skip((request.Page - 1) * request.PageSize)
                .Take(request.PageSize)
                .ToListAsync(ct);

            var items = pageBookings.Select(MapToListItem).ToList();
            return new PagedResult<BookingListItemDto>(items, total, request.Page, request.PageSize);
        }

        // ================== Admin – All Bookings ==================
        public async Task<PagedResult<BookingListItemDto>> GetAllBookingsAsync(
            PagedRequest request,
            CancellationToken ct = default)
        {
            var query = BaseQuery();

            query = ApplyFilters(query, request);
            query = ApplySorting(query, request);

            var total = await query.CountAsync(ct);

            var pageBookings = await query
                .Skip((request.Page - 1) * request.PageSize)
                .Take(request.PageSize)
                .ToListAsync(ct);

            var items = pageBookings.Select(MapToListItem).ToList();
            return new PagedResult<BookingListItemDto>(items, total, request.Page, request.PageSize);
        }

        // ================== Details ==================
        public async Task<BookingDetailsDto?> GetByIdAsync(Guid bookingId, CancellationToken ct = default)
        {
            var b = await BaseQuery()
                .FirstOrDefaultAsync(x => x.Id == bookingId, ct);

            if (b is null) return null;

            var statusEnum = Enum.TryParse<BookingStatus>(b.Status, out var st)
                ? st
                : BookingStatus.Pending;

            return new BookingDetailsDto
            {
                Id = b.Id,
                ServiceTitle = b.Service?.Title ?? "-",
                ServiceDescription = b.Service?.Description ?? "",
                VendorName = b.Vendor?.Name ?? "-",
                CustomerName = b.Customer?.FullName ?? "-",
                DateUtc = b.DateUtc,
                Status = statusEnum,
                Notes = b.Notes,
                DepositAmount = b.DepositAmount,
                IsRefundableDeposit = b.IsRefundableDeposit,
                TotalAmount = b.TotalAmount,
                IsPaid = b.IsPaid,
                CreatedAt = b.CreatedAt
            };
        }

        // ================== Update Status (Vendor/Admin) ==================
        public async Task<bool> UpdateStatusAsync(
            Guid bookingId,
            BookingStatus newStatus,
            Guid actorUserId,
            CancellationToken ct = default)
        {
            var booking = await _db.Bookings
                .Include(b => b.Customer)
                .Include(b => b.Vendor)
                .FirstOrDefaultAsync(b => b.Id == bookingId && !b.IsDeleted, ct);

            if (booking is null)
                return false;

            booking.Status = newStatus.ToString();

            if (newStatus == BookingStatus.Completed)
                booking.IsPaid = true;

            booking.UpdatedAt = DateTime.UtcNow;
            booking.UpdatedBy = actorUserId;

            await _db.SaveChangesAsync(ct);

            await _notify.SendAsync(
                booking.CustomerId,
                "Booking status updated",
                $"Your booking status is now {newStatus}",
                ct);

            return true;
        }

        // ================== Cancel By Customer ==================
        public async Task<bool> CancelByCustomerAsync(
            Guid bookingId,
            Guid customerId,
            CancellationToken ct = default)
        {
            var booking = await _db.Bookings
                .Include(b => b.Vendor)
                .FirstOrDefaultAsync(b => b.Id == bookingId && !b.IsDeleted, ct);

            if (booking is null || booking.CustomerId != customerId)
                return false;

            if (Enum.TryParse<BookingStatus>(booking.Status, out var currentStatus))
            {
                if (currentStatus == BookingStatus.Completed || currentStatus == BookingStatus.Cancelled)
                    return false;
            }

            booking.Status = BookingStatus.Cancelled.ToString();
            booking.UpdatedAt = DateTime.UtcNow;
            booking.UpdatedBy = customerId;

            await _db.SaveChangesAsync(ct);

            // إشعار لصاحب البائع
            var vendorOwnerId = await _db.Vendors
                .Where(v => v.Id == booking.VendorId && !v.IsDeleted)
                .Select(v => v.OwnerUserId)
                .FirstOrDefaultAsync(ct);

            if (vendorOwnerId != Guid.Empty)
            {
                await _notify.SendAsync(
                    vendorOwnerId,
                    "Booking cancelled",
                    $"Customer cancelled booking on {booking.DateUtc:u}",
                    ct);
            }

            return true;
        }

        // ================== Helpers ==================
        private static IQueryable<Booking> ApplyFilters(IQueryable<Booking> query, PagedRequest r)
        {
            if (!string.IsNullOrWhiteSpace(r.Status))
                query = query.Where(b => b.Status == r.Status);

            if (!string.IsNullOrWhiteSpace(r.Q))
            {
                var q = r.Q.Trim();
                query = query.Where(b =>
                    (b.Notes ?? "").Contains(q) ||
                    (b.Customer != null && (b.Customer.FullName ?? "").Contains(q)) ||
                    (b.Vendor != null && b.Vendor.Name.Contains(q)) ||
                    (b.Service != null && b.Service.Title.Contains(q))
                );
            }

            return query;
        }

        private static IQueryable<Booking> ApplySorting(IQueryable<Booking> query, PagedRequest r)
        {
            return (r.Sort?.Trim().ToLower()) switch
            {
                "dateutc asc" => query.OrderBy(x => x.DateUtc),
                "dateutc desc" => query.OrderByDescending(x => x.DateUtc),
                _ => query.OrderByDescending(x => x.CreatedAt)
            };
        }

        private static BookingListItemDto MapToListItem(Booking b)
        {
            var statusEnum = Enum.TryParse<BookingStatus>(b.Status, out var st)
                ? st
                : BookingStatus.Pending;

            return new BookingListItemDto
            {
                Id = b.Id,
                ServiceTitle = b.Service?.Title ?? "-",
                VendorName = b.Vendor?.Name ?? "-",
                CustomerName = b.Customer?.FullName ?? "-",
                DateUtc = b.DateUtc,
                Status = statusEnum,
                Notes = b.Notes,
                TotalAmount = b.TotalAmount,
                DepositAmount = b.DepositAmount,
                IsPaid = b.IsPaid
            };
        }
    }
}
