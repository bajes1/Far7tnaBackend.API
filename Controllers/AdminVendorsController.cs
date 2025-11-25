using Far7tnaBackend.Infrastructure.Persistence;
using Far7tnaBackend.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Far7tnaBackend.Api.Controllers
{
    [ApiController]
    [Route("api/admin/vendors")]
    [Authorize(Roles = "Admin")]
    public class AdminVendorsController : ControllerBase
    {
        private readonly AppDbContext _db;
        public AdminVendorsController(AppDbContext db) => _db = db;

        [HttpGet]
        public async Task<IActionResult> List(string? q, int page = 1, int pageSize = 20)
        {
            var query = _db.Vendors.AsNoTracking().AsQueryable();
            if (!string.IsNullOrWhiteSpace(q)) query = query.Where(v => v.Name.Contains(q));
            var total = await query.CountAsync();
            var data = await query.OrderByDescending(v => v.CreatedAt)
                .Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
            return Ok(new { success = true, total, data });
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Vendor v)
        {
            v.Id = Guid.NewGuid();
            v.CreatedAt = DateTime.UtcNow;
            _db.Vendors.Add(v);
            await _db.SaveChangesAsync();
            return Ok(new { success = true, data = v.Id });
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] Vendor dto)
        {
            var v = await _db.Vendors.FindAsync(id);
            if (v == null) return NotFound();

            v.Name = dto.Name;
            v.ContactPhone = dto.ContactPhone; // أو v.Phone = dto.Phone; إذا بدّك
            v.Address = dto.Address;
            v.OwnerUserId = dto.OwnerUserId;

            await _db.SaveChangesAsync();
            return Ok(new { success = true });
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var v = await _db.Vendors.FindAsync(id);
            if (v == null) return NotFound();
            _db.Vendors.Remove(v);
            await _db.SaveChangesAsync();
            return Ok(new { success = true });
        }
    }
}
