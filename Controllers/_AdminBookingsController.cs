//using Far7tnaBackend.Application.DTOs;
//using Far7tnaBackend.Infrastructure.Persistence;
//using Microsoft.AspNetCore.Authorization;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.EntityFrameworkCore;

//namespace Far7tnaBackend.Api.Controllers
//{
//    [ApiController]
//    [Route("api/admin/bookings")]
//    [Authorize(Roles = "Admin")]
//    public class _AdminBookingsController : ControllerBase
//    {
//        private readonly AppDbContext _db;
//        public _AdminBookingsController(AppDbContext db) => _db = db;

//        [HttpGet]
//        public async Task<IActionResult> Search([FromQuery] PagedRequest r)
//        {
//            var q = _db.Bookings
//                .Include(b => b.Customer)
//                .Include(b => b.Vendor)
//                .Include(b => b.Service)
//                .AsNoTracking()
//                .AsQueryable();

//            // نفس القديم: الفلترة حسب string الموجود في PagedRequest.Status
//            if (!string.IsNullOrWhiteSpace(r.Status))
//                q = q.Where(b => b.Status == r.Status);

//            if (!string.IsNullOrWhiteSpace(r.Q))
//                q = q.Where(b =>
//                    (b.Notes ?? "").Contains(r.Q) ||
//                    (b.Customer.FullName ?? "").Contains(r.Q) ||
//                    b.Vendor.Name.Contains(r.Q) ||
//                    b.Service.Title.Contains(r.Q));

//            q = (r.Sort?.ToLower()) switch
//            {
//                "dateutc asc" => q.OrderBy(x => x.DateUtc),
//                "dateutc desc" => q.OrderByDescending(x => x.DateUtc),
//                _ => q.OrderByDescending(x => x.CreatedAt)
//            };

//            var total = await q.CountAsync();

//            var data = await q
//                .Skip((r.Page - 1) * r.PageSize)
//                .Take(r.PageSize)
//                .Select(b => new
//                {
//                    b.Id,
//                    b.CreatedAt,
//                    b.DateUtc,
//                    b.Status,   // تظل string هنا
//                    b.Notes,
//                    customerName = b.Customer.FullName,
//                    vendorName = b.Vendor.Name,
//                    serviceTitle = b.Service.Title
//                })
//                .ToListAsync();

//            return Ok(new { success = true, total, data });
//        }

//        [HttpPut("{id:guid}/status")]
//        public async Task<IActionResult> UpdateStatus(Guid id, [FromBody] BookingUpdateStatusDto dto)
//        {
//            var b = await _db.Bookings.FindAsync(id);
//            if (b == null) return NotFound();

//            // 👈 تحويل Enum إلى string
//            b.Status = dto.Status.ToString();

//            await _db.SaveChangesAsync();
//            return Ok(new { success = true });
//        }
//    }
//}
