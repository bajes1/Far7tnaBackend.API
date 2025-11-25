using Far7tnaBackend.Infrastructure.Persistence;
using Far7tnaBackend.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Far7tnaBackend.Api.Controllers
{
    [ApiController]
    [Route("api/admin/products")]
    [Authorize(Roles = "Admin")]
    public class AdminProductsController : ControllerBase
    {
        private readonly AppDbContext _db;
        public AdminProductsController(AppDbContext db) => _db = db;

        [HttpGet]
        public async Task<IActionResult> Search(string? q, Guid? vendorId, int page = 1, int pageSize = 20)
        {
            var query = _db.Products.AsNoTracking().AsQueryable();
            if (!string.IsNullOrWhiteSpace(q)) query = query.Where(p => p.Name.Contains(q));
            if (vendorId.HasValue && vendorId != Guid.Empty) query = query.Where(p => p.VendorId == vendorId);
            var total = await query.CountAsync();
            var data = await query.OrderByDescending(p => p.CreatedAt)
                                  .Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
            return Ok(new { success = true, total, data });
        }

        [HttpPost] public async Task<IActionResult> Create([FromBody] Product p) 
        { 
            p.Id = Guid.NewGuid();
            p.CreatedAt = DateTime.UtcNow;
            _db.Products.Add(p);
            await _db.SaveChangesAsync();
            return Ok(new { success = true, data = p.Id });
        }
        [HttpPut("{id:guid}")] public async Task<IActionResult> Update(Guid id, [FromBody] Product dto) 
        { 
            var p = await _db.Products.FindAsync(id);
            if (p == null) return NotFound(); 
            p.Name = dto.Name;
            p.Description = dto.Description;
            p.Price = dto.Price;
            p.Stock = dto.Stock;
            p.VendorId = dto.VendorId;
            await _db.SaveChangesAsync();
            return Ok(new { success = true });
        }
        [HttpDelete("{id:guid}")] public async Task<IActionResult> Delete(Guid id) 
        { 
            var p = await _db.Products.FindAsync(id);
            if (p == null) return NotFound();
            _db.Products.Remove(p);
            await _db.SaveChangesAsync();
            return Ok(new { success = true });
        }
    }
}
