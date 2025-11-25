using Far7tnaBackend.Application.DTOs;
using Far7tnaBackend.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Far7tnaBackend.Api.Controllers
{
    [ApiController]
    [Route("api/admin/customers")]
    [Authorize(Roles = "Admin")]
    public class AdminCustomersController : ControllerBase
    {
        private readonly AppDbContext _db;
        public AdminCustomersController(AppDbContext db) => _db = db;

        [HttpGet]
        public async Task<IActionResult> Search([FromQuery] PagedRequest r)
        {
            var q = _db.Users.AsNoTracking().Where(u => u.Role == "Customer");

            if (!string.IsNullOrWhiteSpace(r.Q))
                q = q.Where(u => (u.FullName ?? "").Contains(r.Q) || u.Email.Contains(r.Q));

            var total = await q.CountAsync();
            var data = await q.OrderByDescending(u => u.CreatedAt)
                .Skip((r.Page - 1) * r.PageSize).Take(r.PageSize)
                .Select(u => new { u.Id, u.FullName, u.Email, u.Role, u.IsLocked, u.CreatedAt })
                .ToListAsync();

            return Ok(new { success = true, total, data });
        }

        [HttpPut("{id:guid}/lock")]
        public async Task<IActionResult> Lock(Guid id)
        {
            var u = await _db.Users.FindAsync(id);
            if (u == null) return NotFound();
            u.IsLocked = true;
            await _db.SaveChangesAsync();
            return Ok(new { success = true });
        }

        [HttpPut("{id:guid}/unlock")]
        public async Task<IActionResult> Unlock(Guid id)
        {
            var u = await _db.Users.FindAsync(id);
            if (u == null) return NotFound();
            u.IsLocked = false;
            await _db.SaveChangesAsync();
            return Ok(new { success = true });
        }
    }
}
