//using System.Security.Claims;
//using Far7tnaBackend.Api.Common;
//using Far7tnaBackend.Infrastructure.Persistence;
//using Far7tnaBackend.Domain.Entities;
//using Microsoft.AspNetCore.Authorization;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.EntityFrameworkCore;

//namespace Far7tnaBackend.Api.Controllers
//{
//    [ApiController]
//    [Route("api/vendor")]
//    [Authorize(Roles = "Vendor")]
//    public class VendorCatalogController : ControllerBase
//    {
//        private readonly AppDbContext _db;
//        public VendorCatalogController(AppDbContext db) => _db = db;

//        private async Task<Guid?> MyVendorId()
//        {
//            var uid = User.UserId();
//            var v = await _db.Vendors.AsNoTracking().FirstOrDefaultAsync(x => x.OwnerUserId == uid);
//            return v?.Id;
//        }

//        [HttpGet("me")]
//        public async Task<IActionResult> Me()
//        {
//            var vid = await MyVendorId(); if (vid == null) return NotFound();
//            var v = await _db.Vendors.AsNoTracking().FirstAsync(x => x.Id == vid);
//            return Ok(new { success = true, data = v });
//        }

//        // Products
//        [HttpGet("products")]
//        public async Task<IActionResult> MyProducts(string? q, int page = 1, int pageSize = 20)
//        {
//            var vid = await MyVendorId(); if (vid == null) return NotFound();
//            var query = _db.Products.AsNoTracking().Where(p => p.VendorId == vid);
//            if (!string.IsNullOrWhiteSpace(q)) query = query.Where(p => p.Name.Contains(q));
//            var total = await query.CountAsync();
//            var data = await query.OrderByDescending(p => p.CreatedAt).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
//            return Ok(new { success = true, total, data });
//        }

//        [HttpPost("products")]
//        public async Task<IActionResult> CreateProduct([FromBody] Product p)
//        {
//            var vid = await MyVendorId(); if (vid == null) return NotFound();
//            p.Id = Guid.NewGuid(); p.VendorId = vid.Value; p.CreatedAt = DateTime.UtcNow;
//            _db.Products.Add(p); await _db.SaveChangesAsync();
//            return Ok(new { success = true, data = p.Id });
//        }

//        [HttpPut("products/{id:guid}")]
//        public async Task<IActionResult> UpdateProduct(Guid id, [FromBody] Product dto)
//        {
//            var vid = await MyVendorId(); if (vid == null) return NotFound();
//            var p = await _db.Products.FirstOrDefaultAsync(x => x.Id == id && x.VendorId == vid);
//            if (p == null) return NotFound();
//            p.Name = dto.Name; p.Description = dto.Description; p.Price = dto.Price; p.Stock = dto.Stock;
//            await _db.SaveChangesAsync(); return Ok(new { success = true });
//        }

//        [HttpDelete("products/{id:guid}")]
//        public async Task<IActionResult> DeleteProduct(Guid id)
//        {
//            var vid = await MyVendorId(); if (vid == null) return NotFound();
//            var p = await _db.Products.FirstOrDefaultAsync(x => x.Id == id && x.VendorId == vid);
//            if (p == null) return NotFound();
//            _db.Products.Remove(p); await _db.SaveChangesAsync();
//            return Ok(new { success = true });
//        }

//        // Services
//        [HttpGet("services")]
//        public async Task<IActionResult> MyServices(string? q, int page = 1, int pageSize = 20)
//        {
//            var vid = await MyVendorId(); if (vid == null) return NotFound();
//            var query = _db.Services.AsNoTracking().Where(s => s.VendorId == vid);
//            if (!string.IsNullOrWhiteSpace(q)) query = query.Where(s => s.Title.Contains(q) || (s.Description ?? "").Contains(q));
//            var total = await query.CountAsync();
//            var data = await query.OrderByDescending(s => s.CreatedAt).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
//            return Ok(new { success = true, total, data });
//        }

//        [HttpPost("services")]
//        public async Task<IActionResult> CreateService([FromBody] Service s)
//        {
//            var vid = await MyVendorId(); if (vid == null) return NotFound();
//            s.Id = Guid.NewGuid(); s.VendorId = vid.Value; s.CreatedAt = DateTime.UtcNow;
//            _db.Services.Add(s); await _db.SaveChangesAsync();
//            return Ok(new { success = true, data = s.Id });
//        }

//        [HttpPut("services/{id:guid}")]
//        public async Task<IActionResult> UpdateService(Guid id, [FromBody] Service dto)
//        {
//            var vid = await MyVendorId(); if (vid == null) return NotFound();
//            var s = await _db.Services.FirstOrDefaultAsync(x => x.Id == id && x.VendorId == vid);
//            if (s == null) return NotFound();
//            s.Title = dto.Title; s.Description = dto.Description; s.Price = dto.Price; s.IsBookable = dto.IsBookable;
//            await _db.SaveChangesAsync(); return Ok(new { success = true });
//        }

//        [HttpDelete("services/{id:guid}")]
//        public async Task<IActionResult> DeleteService(Guid id)
//        {
//            var vid = await MyVendorId(); if (vid == null) return NotFound();
//            var s = await _db.Services.FirstOrDefaultAsync(x => x.Id == id && x.VendorId == vid);
//            if (s == null) return NotFound();
//            _db.Services.Remove(s); await _db.SaveChangesAsync();
//            return Ok(new { success = true });
//        }
//    }
//}
