using Far7tnaBackend.Infrastructure.Persistence;
using Far7tnaBackend.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Far7tnaBackend.Api.Controllers
{
    [ApiController]
    [Route("api/admin/services")]
    [Authorize(Roles = "Admin")]
    public class AdminServicesController : ControllerBase
    {
        private readonly AppDbContext _db;
        public AdminServicesController(AppDbContext db) => _db = db;

        [HttpGet]
        public async Task<IActionResult> Search(string? q, Guid? vendorId, int page = 1, int pageSize = 20)
        {
            var query = _db.Services.AsNoTracking().AsQueryable();
            if (!string.IsNullOrWhiteSpace(q)) query = query.Where(s => s.Title.Contains(q) || (s.Description ?? "").Contains(q));
            if (vendorId.HasValue && vendorId != Guid.Empty) query = query.Where(s => s.VendorId == vendorId);
            var total = await query.CountAsync();
            var data = await query.OrderByDescending(s => s.CreatedAt)
                                  .Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
            return Ok(new { success = true, total, data });
        }

        [HttpPost] public async Task<IActionResult> Create([FromBody] Service s)
        { 
            s.Id = Guid.NewGuid();
            s.CreatedAt = DateTime.UtcNow; 
            _db.Services.Add(s);
            await _db.SaveChangesAsync(); 
            return Ok(new { success = true, data = s.Id });
        }
        [HttpPut("{id:guid}")] public async Task<IActionResult> Update(Guid id, [FromBody] Service dto) 
        { 
            var s = await _db.Services.FindAsync(id);
            if (s == null) return NotFound(); 
            s.Title = dto.Title;
            s.Description = dto.Description;
            s.Price = dto.Price;
            s.IsBookable = dto.IsBookable;
            s.VendorId = dto.VendorId;
            await _db.SaveChangesAsync();
            return Ok(new { success = true });
        }
        [HttpDelete("{id:guid}")] public async Task<IActionResult> Delete(Guid id) 
        {
            var s = await _db.Services.FindAsync(id);
            if (s == null) return NotFound();
            _db.Services.Remove(s);
            await _db.SaveChangesAsync();
            return Ok(new { success = true });
        }
    }
}
