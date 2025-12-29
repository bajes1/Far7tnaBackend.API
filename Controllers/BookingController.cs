//using Far7tnaBackend.Api.Application.Interfaces;
//using Far7tnaBackend.Application.Common;
//using Far7tnaBackend.Application.DTOs;
//using Far7tnaBackend.Domain.Entities;
//using Far7tnaBackend.Infrastructure.Persistence;
//using Microsoft.AspNetCore.Authorization;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.EntityFrameworkCore;
//using System.Security.Claims;

//namespace Far7tnaBackend.Api.Controllers
//{
//    [Authorize]
//    [ApiController]
//    [Route("api/booking")]
//    public class BookingController : ControllerBase
//    {
//        private readonly AppDbContext _db;
//        private readonly INotificationSender _notify;

//        public BookingController(AppDbContext db, INotificationSender notify)
//        {
//            _db = db;
//            _notify = notify;
//        }

//        private Guid MyUserId()
//            => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

//        // -------------------------------------------------------------
//        // POST /api/booking   (العميل يعمل حجز على Service)
//        // -------------------------------------------------------------
//        [HttpPost, Authorize(Roles = "Customer")]
//        public async Task<IActionResult> Create([FromBody] BookingCreateDto dto)
//        {
//            var userId = MyUserId();

//            var svc = await _db.Services
//                .Include(s => s.Vendor)
//                .FirstOrDefaultAsync(s => s.Id == dto.ServiceId);

//            if (svc == null)
//                return NotFound(new { message = "Service not found" });

//            // تحويل Enum → string للتخزين
//            var statusString = dto.Status.ToString();

//            var booking = new Booking
//            {
//                Id = Guid.NewGuid(),
//                ServiceId = svc.Id,
//                VendorId = svc.VendorId,
//                CustomerId = userId,
//                DateUtc = dto.DateUtc,
//                Notes = dto.Notes,

//                Status = statusString,

//                DepositAmount = dto.DepositAmount,
//                IsRefundableDeposit = dto.IsRefundableDeposit,
//                TotalAmount = dto.TotalAmount ?? svc.Price, // لو عندك Price في Service
//                IsPaid = false,

//                CreatedAt = DateTime.UtcNow
//            };

//            _db.Bookings.Add(booking);
//            await _db.SaveChangesAsync();

//            await _notify.SendAsync(
//                svc.VendorId,
//                "New booking",
//                $"Service booking on {dto.DateUtc:u}");

//            return Ok(new { success = true, data = booking.Id });
//        }

//        // -------------------------------------------------------------
//        // GET /api/booking/my   (حجوزات العميل الحالي)
//        // -------------------------------------------------------------
//        [HttpGet("my"), Authorize(Roles = "Customer")]
//        public async Task<ActionResult<PagedResult<BookingListItemDto>>> My([FromQuery] PagedRequest q)
//        {
//            var uid = MyUserId();

//            var query = _db.Bookings
//                .AsNoTracking()
//                .Include(b => b.Service)
//                .Include(b => b.Vendor)
//                .Include(b => b.Customer)
//                .Where(b => !b.IsDeleted && b.CustomerId == uid)
//                .OrderByDescending(b => b.CreatedAt);

//            var total = await query.CountAsync();

//            var pageBookings = await query
//                .Skip((q.Page - 1) * q.PageSize)
//                .Take(q.PageSize)
//                .ToListAsync();

//            var items = pageBookings
//                .Select(b =>
//                {
//                    // string → enum
//                    var statusEnum = Enum.TryParse<BookingStatus>(b.Status, out var st)
//                        ? st
//                        : BookingStatus.Pending;

//                    return new BookingListItemDto
//                    {
//                        Id = b.Id,
//                        ServiceTitle = b.Service.Title,
//                        VendorName = b.Vendor.Name,
//                        CustomerName = b.Customer.FullName!,
//                        DateUtc = b.DateUtc,
//                        Status = statusEnum,
//                        Notes = b.Notes,
//                        DepositAmount = b.DepositAmount,
//                        TotalAmount = b.TotalAmount,
//                        IsPaid = b.IsPaid,
//                        IsRefundableDeposit = b.IsRefundableDeposit
//                    };
//                })
//                .ToList();

//            return Ok(new PagedResult<BookingListItemDto>(items, total, q.Page, q.PageSize));
//        }

//        // -------------------------------------------------------------
//        // PUT /api/booking/{id}/status   (Vendor/Admin يغيّر حالة الحجز)
//        // -------------------------------------------------------------
//        [HttpPut("{id:guid}/status"), Authorize(Roles = "Vendor,Admin")]
//        public async Task<IActionResult> UpdateStatus(Guid id, [FromBody] BookingUpdateStatusDto dto)
//        {
//            var booking = await _db.Bookings.FindAsync(id);
//            if (booking == null)
//                return NotFound(new { message = "Not found" });

//            booking.Status = dto.Status.ToString();

//            // مثال: لو Completed نعلمه كـ مدفوع
//            if (dto.Status == BookingStatus.Completed)
//            {
//                booking.IsPaid = true;
//            }

//            await _db.SaveChangesAsync();

//            await _notify.SendAsync(
//                booking.CustomerId,
//                "Booking status updated",
//                $"Status: {dto.Status}");

//            return Ok(new { success = true });
//        }
//    }
//}

//using Far7tnaBackend.Api.Application.Interfaces; // عشان INotificationSender
//using Far7tnaBackend.Application.Common;
//using Far7tnaBackend.Application.DTOs;
//using Far7tnaBackend.Application.Interfaces;
//using Far7tnaBackend.Infrastructure.Services;
//using Microsoft.AspNetCore.Authorization;
//using Microsoft.AspNetCore.Mvc;
//using System.Security.Claims;

//namespace Far7tnaBackend.Api.Controllers
//{
//    [Authorize]
//    [ApiController]
//    [Route("api/booking")]
//    public class BookingController : ControllerBase
//    {
//        private readonly IBookingService _bookings;
//        private readonly INotificationSender _notify;

//        public BookingController(IBookingService bookings,INotificationSender notify)
//        {
//            _bookings = bookings;
//            _notify = notify;
//        }

//        // POST: api/booking
//        // إنشاء حجز بواسطة الزبون
//        [HttpPost]
//        [Authorize(Roles = "Customer")]
//        public async Task<IActionResult> Create([FromBody] BookingCreateDto dto, CancellationToken ct)
//        {
//            var userId = GetUserId();

//            var booking = await _bookings.CreateAsync(userId, dto, ct);

//            // إشعار البائع
//            await _notify.SendAsync(
//                booking.VendorId,
//                "New booking",
//                $"Service booking on {dto.DateUtc:u}");

//            return Ok(new { success = true, data = booking.Id });
//        }

//        // GET: api/booking/my
//        // حجوزات الزبون الحالي
//        [HttpGet("my")]
//        [Authorize(Roles = "Customer")]
//        public async Task<ActionResult<PagedResult<BookingListItemDto>>> My([FromQuery] PagedRequest q, CancellationToken ct)
//        {
//            var uid = GetUserId();
//            var result = await _bookings.GetCustomerBookingsAsync(uid, q, ct);
//            return Ok(result);
//        }

//        [HttpGet("vendor"), Authorize(Roles = "Vendor")]
//        public async Task<ActionResult<PagedResult<BookingListItemDto>>> VendorBookings([FromQuery] PagedRequest q,CancellationToken ct)
//        {
//            var uid = GetUserId(); // هذا هو OwnerUserId من جدول Users
//            var result = await _bookings.GetVendorBookingsAsync(uid, q, ct);
//            return Ok(result);
//        }

//        [HttpGet, Authorize(Roles = "Admin")]
//        public async Task<ActionResult<PagedResult<BookingListItemDto>>> All([FromQuery] PagedRequest q,CancellationToken ct)
//        {
//            var result = await _bookings.GetAllBookingsAsync(q, ct);
//            return Ok(result);
//        }


//        // PUT: api/booking/{id}/status
//        // تحديث حالة الحجز (Vendor/Admin)
//        [HttpPut("{id:guid}/status")]
//        [Authorize(Roles = "Vendor,Admin")]
//        public async Task<IActionResult> UpdateStatus(Guid id, [FromBody] BookingUpdateStatusDto dto, CancellationToken ct)
//        {
//            var ok = await _bookings.UpdateStatusAsync(id, dto.Status, ct);
//            if (!ok)
//                return NotFound(new { message = "Booking not found" });

//            // TODO: ممكن نبعت إشعار للزبون لاحقًا

//            return Ok(new { success = true });
//        }

//        // ========== Details (أي Role مسموح) ==========

//        [HttpGet("{id:guid}")]
//        public async Task<ActionResult<BookingDetailsDto>> GetById(Guid id, CancellationToken ct)
//        {
//            var booking = await _bookings.GetByIdAsync(id, ct);
//            if (booking == null) return NotFound();

//            return Ok(booking);
//        }

//        private Guid GetUserId()
//        {
//            var idStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
//            return Guid.Parse(idStr!);
//        }
//    }
//}


using Far7tnaBackend.Api.Application.Interfaces;
using Far7tnaBackend.Application.Common;
using Far7tnaBackend.Application.DTOs;
using Far7tnaBackend.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Far7tnaBackend.Api.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/booking")]
    public class BookingController : ControllerBase
    {
        private readonly IBookingService _service;

        public BookingController(IBookingService service)
        {
            _service = service;
        }

        private Guid MyUserId()
        {
            return Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        }

        // ============= Customer: Create Booking =============

        [HttpPost]
        [Authorize(Roles = "Customer")]
        public async Task<IActionResult> Create(
            [FromBody] BookingCreateDto dto,
            CancellationToken ct)
        {
            var id = await _service.CreateAsync(MyUserId(), dto, ct);
            return Ok(new { success = true, id });
        }

        // ============= Customer: My Bookings =============

        [HttpGet("my")]
        [Authorize(Roles = "Customer")]
        public async Task<ActionResult<PagedResult<BookingListItemDto>>> My(
            [FromQuery] PagedRequest q,
            CancellationToken ct)
        {
            var result = await _service.GetCustomerBookingsAsync(MyUserId(), q, ct);
            return Ok(result);
        }

        // ============= Vendor: My Bookings =============

        [HttpGet("vendor/my")]
        [Authorize(Roles = "Vendor")]
        public async Task<ActionResult<PagedResult<BookingListItemDto>>> VendorBookings(
            [FromQuery] PagedRequest q,
            CancellationToken ct)
        {
            // VendorOwnerUserId هو نفس الـ UserId للي لوجِن
            var result = await _service.GetVendorBookingsAsync(MyUserId(), q, ct);
            return Ok(result);
        }

        // ============= Admin: All Bookings =============

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<PagedResult<BookingListItemDto>>> All(
            [FromQuery] PagedRequest q,
            CancellationToken ct)
        {
            var result = await _service.GetAllBookingsAsync(q, ct);
            return Ok(result);
        }

        // ============= Any Role: Booking Details =============

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<BookingDetailsDto>> GetById(
            Guid id,
            CancellationToken ct)
        {
            var booking = await _service.GetByIdAsync(id, ct);
            if (booking is null) return NotFound();
            return Ok(booking);
        }

        // ============= Vendor/Admin: Update Status =============

        [HttpPut("{id:guid}/status")]
        [Authorize(Roles = "Vendor,Admin")]
        public async Task<IActionResult> UpdateStatus(
            Guid id,
            [FromBody] BookingUpdateStatusDto dto,
            CancellationToken ct)
        {
            var ok = await _service.UpdateStatusAsync(id, dto.Status, MyUserId(), ct);
            return ok ? Ok(new { success = true }) : NotFound();
        }

        // ============= Customer: Cancel Booking =============

        [HttpDelete("{id:guid}")]
        [Authorize(Roles = "Customer")]
        public async Task<IActionResult> Cancel(
            Guid id,
            CancellationToken ct)
        {
            var ok = await _service.CancelByCustomerAsync(id, MyUserId(), ct);
            if (!ok)
                return BadRequest(new { success = false, message = "Cannot cancel this booking" });

            return Ok(new { success = true });
        }
    }
}


