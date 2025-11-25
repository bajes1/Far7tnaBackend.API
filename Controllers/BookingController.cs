using Far7tnaBackend.Api.Application.Interfaces;
using Far7tnaBackend.Application.Common;
using Far7tnaBackend.Application.DTOs;
using Far7tnaBackend.Domain.Entities;
using Far7tnaBackend.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace Far7tnaBackend.Api.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/booking")]
    public class BookingController : Controller
    {
        private readonly AppDbContext _db;
        private readonly INotificationSender _notify;

        public BookingController(AppDbContext db, INotificationSender notify)
        {
            _db = db;
            _notify = notify;
        }

        [HttpPost, Authorize(Roles = "Customer")]
        public async Task<IActionResult> Create(BookingCreateDto dto)
        {
            var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var svc = await _db.Services
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.Id == dto.ServiceId);

            if (svc == null)
                return NotFound(new { message = "Service not found" });

            var booking = new Booking
            {
                Id = Guid.NewGuid(),
                ServiceId = svc.Id,
                VendorId = svc.VendorId,
                CustomerId = userId,
                DateUtc = dto.DateUtc,
                Notes = dto.Notes,

                // 👈 نخزنها في DB كـ string
                Status = dto.Status.ToString(),

                CreatedAt = DateTime.UtcNow
            };

            _db.Bookings.Add(booking);
            await _db.SaveChangesAsync();

            await _notify.SendAsync(
                svc.VendorId,
                "New booking",
                $"Service booking on {dto.DateUtc:u}");

            return Ok(new { success = true, data = booking.Id });
        }

        [HttpGet("my"), Authorize(Roles = "Customer")]
        public async Task<ActionResult<PagedResult<BookingListItemDto>>> My([FromQuery] PagedRequest q)
        {
            var uid = MyUserId();

            var query = _db.Bookings
                .AsNoTracking()
                .Include(b => b.Service)
                .Include(b => b.Vendor)
                .Include(b => b.Customer)
                .Where(b => !b.IsDeleted && b.CustomerId == uid)
                .OrderByDescending(b => b.CreatedAt);

            var total = await query.CountAsync();

            // 1) اسحب الـ bookings من الداتا بيس كـ List عادية
            var pageBookings = await query
                .Skip((q.Page - 1) * q.PageSize)
                .Take(q.PageSize)
                .ToListAsync();

            // 2) حوّل كل Booking إلى BookingListItemDto مع تحويل الـ Status من string → enum
            var items = pageBookings
                .Select(b =>
                {
                    // حاول تحوّل string من DB إلى enum، ولو فشل خليه Pending
                    var statusEnum = Enum.TryParse<BookingStatus>(b.Status, out var st)
                        ? st
                        : BookingStatus.Pending;

                    return new BookingListItemDto
                    {
                        Id = b.Id,
                        ServiceTitle = b.Service.Title,
                        VendorName = b.Vendor.Name,
                        CustomerName = b.Customer.FullName!,
                        DateUtc = b.DateUtc,
                        Status = statusEnum,
                        Notes = b.Notes
                    };
                })
                .ToList();

            return Ok(new PagedResult<BookingListItemDto>(items, total, q.Page, q.PageSize));
        }

        [HttpPut("{id:guid}/status"), Authorize(Roles = "Vendor,Admin")]
        public async Task<IActionResult> UpdateStatus(Guid id, [FromBody] BookingUpdateStatusDto dto)
        {
            var booking = await _db.Bookings.FindAsync(id);
            if (booking == null)
                return NotFound(new { message = "Not found" });

            booking.Status = dto.Status.ToString();   // 👈 Enum → string
            await _db.SaveChangesAsync();

            await _notify.SendAsync(
                booking.CustomerId,
                "Booking status updated",
                $"Status: {dto.Status}");

            return Ok(new { success = true });
        }

        // لو عندك دالة MyUserId في BaseController استخدمها، غير هيك:
        private Guid MyUserId()
        {
            return Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        }
    }
}
