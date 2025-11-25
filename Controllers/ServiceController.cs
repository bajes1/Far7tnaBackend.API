using Far7tnaBackend.Application.DTOs;
using Far7tnaBackend.Application.Interfaces;
using Far7tnaBackend.Domain.Entities;
using Far7tnaBackend.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Far7tnaBackend.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ServiceController : ControllerBase
{
    //private readonly IServiceService _service;
    //public ServiceController(IServiceService service)
    //{
    //    _service = service;
    //}

    //[HttpGet]
    //public async Task<ActionResult<IEnumerable<ServiceDto>>> GetAll()
    //    => Ok(await _service.GetAllAsync());

    //[HttpGet("{id}")]
    //public async Task<ActionResult<ServiceDto>> GetById(Guid id)
    //{
    //    var item = await _service.GetByIdAsync(id);
    //    return item is null ? NotFound() : Ok(item);
    //}

    //[HttpPost]
    //public async Task<ActionResult<ServiceDto>> Create(ServiceDto dto)
    //    => Ok(await _service.CreateAsync(dto));

    //[HttpPut("{id}")]
    //public async Task<ActionResult<ServiceDto>> Update(Guid id, ServiceDto dto)
    //{
    //    var updated = await _service.UpdateAsync(id, dto);
    //    return updated is null ? NotFound() : Ok(updated);
    //}

    //[HttpDelete("{id}")]
    //public async Task<ActionResult> Delete(Guid id)
    //    => await _service.DeleteAsync(id) ? Ok() : NotFound();

    private readonly AppDbContext _db;
    public ServiceController(AppDbContext db) => _db = db;

    [HttpGet("search")]
    public async Task<IActionResult> Search(string? q, int page = 1, int pageSize = 50)
    {
        var query = _db.Services.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(q))
            query = query.Where(s => s.Title.Contains(q));
        var total = await query.CountAsync();
        var data = await query.OrderByDescending(s => s.CreatedAt)
                              .Skip((page - 1) * pageSize)
                              .Take(pageSize)
                              .ToListAsync();
        return Ok(new { success = true, total, data });
    }

    [HttpPost, Authorize(Roles = "Admin,Vendor")]
    public async Task<IActionResult> Create([FromBody] Service s)
    {
        s.Id = Guid.NewGuid();
        s.CreatedAt = DateTime.UtcNow;
        _db.Services.Add(s);
        await _db.SaveChangesAsync();
        return Ok(new { success = true, data = s.Id });
    }

    [HttpPut("{id:guid}"), Authorize(Roles = "Admin,Vendor")]
    public async Task<IActionResult> Update(Guid id, [FromBody] Service dto)
    {
        var s = await _db.Services.FindAsync(id);
        if (s == null) return NotFound();
        s.Title = dto.Title; 
        s.Description = dto.Description;
        s.Price = dto.Price; 
        s.IsBookable = dto.IsBookable;
        await _db.SaveChangesAsync();
        return Ok(new { success = true });
    }

    [HttpDelete("{id:guid}"), Authorize(Roles = "Admin,Vendor")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var s = await _db.Services.FindAsync(id);
        if (s == null) return NotFound();
        _db.Services.Remove(s);
        await _db.SaveChangesAsync();
        return Ok(new { success = true });
    }
}
