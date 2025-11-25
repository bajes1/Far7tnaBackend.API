using Far7tnaBackend.Api.Application.Interfaces;
using Far7tnaBackend.Api.Domain.Entities;
using Far7tnaBackend.Api.Infrastructure.Services;
using Far7tnaBackend.Application.Common;
using Far7tnaBackend.Application.DTOs.Categories;
using Far7tnaBackend.Domain.Entities;
using Far7tnaBackend.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Far7tnaBackend.Api.Controllers.Admin;

[ApiController]
[Route("api/admin/categories")]
[Authorize(Roles = "Admin")]
public class CategoryController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly IAuditService _audit;

    public CategoryController(AppDbContext db, IAuditService audit)
    {
        _db = db;
        _audit = audit;
    }

    [HttpGet]
    public async Task<ActionResult<PagedResult<CategoryListItemDto>>> Get([FromQuery] CategoryQueryDto q)
    {
        var query = _db.Categories.AsNoTracking().Where(c => !c.IsDeleted);

        if (!string.IsNullOrWhiteSpace(q.Search))
            query = query.Where(c => c.Name.Contains(q.Search) || (c.Slug ?? "").Contains(q.Search));

        if (q.IsActive is not null)
            query = query.Where(c => c.IsActive == q.IsActive);

        var total = await query.CountAsync();
        var items = await query
            .OrderByDescending(c => c.CreatedAt)
            .Skip((q.Page - 1) * q.PageSize)
            .Take(q.PageSize)
            .Select(c => new CategoryListItemDto(c.Id, c.Name, c.Slug, c.IsActive, c.CreatedAt))
            .ToListAsync();

        ////return Ok(new PagedResult<CategoryListItemDto>(items, total, q.Page, q.PageSize));
        //return Ok(new { success = true, total, items });
        return Ok(
    new PagedResult<CategoryListItemDto>(
        items,
        total,
        q.Page,
        q.PageSize
    )
);


    }

    [HttpPost]
    public async Task<ActionResult> Create([FromBody] CategoryCreateDto dto)
    {
        var c = new Category
        {
            Id = Guid.NewGuid(),
            Name = dto.Name,
            Slug = string.IsNullOrWhiteSpace(dto.Slug) ? dto.Name.Trim().ToLower().Replace(' ', '-') : dto.Slug,
            Description = dto.Description,
            IsActive = dto.IsActive,
            CreatedAt = DateTime.UtcNow
        };
        _db.Categories.Add(c);
        await _db.SaveChangesAsync();
        await _audit.LogAsync(User, "Create", "Category", c.Id, new { dto });

        return CreatedAtAction(nameof(Get), new { id = c.Id }, c);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult> Update(Guid id, [FromBody] CategoryUpdateDto dto)
    {
        var c = await _db.Categories.FindAsync(id);
        if (c is null || c.IsDeleted) return NotFound();

        c.Name = dto.Name;
        c.Slug = string.IsNullOrWhiteSpace(dto.Slug) ? c.Name.Trim().ToLower().Replace(' ', '-') : dto.Slug;
        c.Description = dto.Description;
        c.IsActive = dto.IsActive;
        c.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync();
        await _audit.LogAsync(User, "Update", "Category", c.Id, new { dto });

        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    public async Task<ActionResult> Delete(Guid id)
    {
        var c = await _db.Categories.FindAsync(id);
        if (c is null || c.IsDeleted) return NotFound();

        c.IsDeleted = true;
        c.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        await _audit.LogAsync(User, "Delete", "Category", c.Id);

        return NoContent();
    }
}
