using Far7tnaBackend.Api.Common;
using Far7tnaBackend.Application.DTOs;
using Far7tnaBackend.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Far7tnaBackend.Api.Controllers
{
    [ApiController]
    [Route("api/vendor/bookings")]
    [Authorize(Roles = "Vendor")]
    public class VendorBookingsController : ControllerBase
    {
        private readonly AppDbContext _db;
        public VendorBookingsController(AppDbContext db) => _db = db;

        private async Task<Guid?> MyVendorId()
        {
            var uid = User.UserId();
            var v = await _db.Vendors.AsNoTracking()
                                     .FirstOrDefaultAsync(x => x.OwnerUserId == uid);
            return v?.Id;
        }

        [HttpGet]
        public async Task<IActionResult> Search(string? q, string? status, int page = 1, int pageSize = 20)
        {
            var vid = await MyVendorId();
            if (vid == null) return NotFound();

            var query = _db.Bookings
                .Include(b => b.Customer)
                .Include(b => b.Service)
                .AsNoTracking()
                .Where(b => b.VendorId == vid);

            if (!string.IsNullOrWhiteSpace(status))
                query = query.Where(b => b.Status == status);

            if (!string.IsNullOrWhiteSpace(q))
                query = query.Where(b =>
                    (b.Notes ?? "").Contains(q) ||
                    (b.Customer.FullName ?? "").Contains(q) ||
                    b.Service.Title.Contains(q));

            var total = await query.CountAsync();

            var data = await query
                .OrderByDescending(b => b.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(b => new
                {
                    b.Id,
                    b.DateUtc,
                    b.Status,  // string هنا عادي
                    b.Notes,
                    customerName = b.Customer.FullName,
                    serviceTitle = b.Service.Title
                })
                .ToListAsync();

            return Ok(new { success = true, total, data });
        }

        [HttpPut("{id:guid}/status")]
        public async Task<IActionResult> UpdateStatus(Guid id, [FromBody] BookingUpdateStatusDto dto)
        {
            var vid = await MyVendorId();
            if (vid == null) return NotFound();

            var b = await _db.Bookings
                .FirstOrDefaultAsync(x => x.Id == id && x.VendorId == vid);

            if (b == null) return NotFound();

            b.Status = dto.Status.ToString();   // 👈 Enum → string
            await _db.SaveChangesAsync();

            return Ok(new { success = true });
        }
    }
}
