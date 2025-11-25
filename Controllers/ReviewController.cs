using Far7tnaBackend.Application.Common;
using Far7tnaBackend.Application.DTOs;
using Far7tnaBackend.Domain.Entities;
using Far7tnaBackend.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace Far7tnaBackend.Api.Controllers;

[ApiController]
[Route("api/reviews")]
public class ReviewsController : ControllerBase
{
    private readonly AppDbContext _db;

    public ReviewsController(AppDbContext db)
    {
        _db = db;
    }

    private Guid CurrentUserId()
        => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    // ================== CREATE REVIEW ==================

    /// <summary>
    /// إضافة تقييم (Customer فقط)
    /// </summary>
    [HttpPost]
    [Authorize(Roles = "Customer")]
    public async Task<IActionResult> Create([FromBody] ReviewCreateDto dto)
    {
        var uid = CurrentUserId();

        // تأكيد نوع الهدف
        var targetType = dto.TargetType?.Trim() ?? "";
        if (!string.Equals(targetType, "Service", StringComparison.OrdinalIgnoreCase) &&
            !string.Equals(targetType, "Vendor", StringComparison.OrdinalIgnoreCase))
        {
            return BadRequest("Invalid TargetType. Use 'Service' or 'Vendor'.");
        }

        // تأكيد وجود الهدف
        bool targetExists = targetType.Equals("Service", StringComparison.OrdinalIgnoreCase)
            ? await _db.Services.AnyAsync(s => s.Id == dto.TargetId && !s.IsDeleted)
            : await _db.Vendors.AnyAsync(v => v.Id == dto.TargetId && !v.IsDeleted);

        if (!targetExists)
            return BadRequest("Target not found.");

        var review = new Review
        {
            Id = Guid.NewGuid(),
            TargetType = targetType, // نخزنها بنفس النص
            TargetId = dto.TargetId,
            CustomerId = uid,
            Rating = dto.Rating,
            Comment = dto.Comment,
            CreatedAt = DateTime.UtcNow
        };

        _db.Reviews.Add(review);
        await _db.SaveChangesAsync();

        return Ok(new { success = true, data = review.Id });
    }

    // ================== LIST FOR SERVICE ==================

    /// <summary>
    /// إرجاع تقييمات خدمة معيّنة مع Paging
    /// GET /api/reviews/service/{serviceId}
    /// </summary>
    [HttpGet("service/{serviceId:guid}")]
    [AllowAnonymous]
    public async Task<ActionResult<PagedResult<ReviewListItemDto>>> ForService(
        Guid serviceId,
        [FromQuery] PagedRequest q)
    {
        var query = _db.Reviews
            .Include(r => r.Customer)
            .AsNoTracking()
            .Where(r => r.TargetType == "Service" && r.TargetId == serviceId && !r.IsDeleted)
            .OrderByDescending(r => r.CreatedAt);

        var total = await query.CountAsync();

        var items = await query
            .Skip((q.Page - 1) * q.PageSize)
            .Take(q.PageSize)
            .Select(r => new ReviewListItemDto
            {
                Id = r.Id,
                Rating = r.Rating,
                Comment = r.Comment,
                CustomerId = r.CustomerId,
                CustomerName = r.Customer.FullName,
                CreatedAt = r.CreatedAt
            })
            .ToListAsync();

        return Ok(new PagedResult<ReviewListItemDto>(items, total, q.Page, q.PageSize));
    }

    // ================== LIST FOR VENDOR ==================

    /// <summary>
    /// إرجاع تقييمات Vendor معيّن مع Paging
    /// GET /api/reviews/vendor/{vendorId}
    /// </summary>
    [HttpGet("vendor/{vendorId:guid}")]
    [AllowAnonymous]
    public async Task<ActionResult<PagedResult<ReviewListItemDto>>> ForVendor(
        Guid vendorId,
        [FromQuery] PagedRequest q)
    {
        var query = _db.Reviews
            .Include(r => r.Customer)
            .AsNoTracking()
            .Where(r => r.TargetType == "Vendor" && r.TargetId == vendorId && !r.IsDeleted)
            .OrderByDescending(r => r.CreatedAt);

        var total = await query.CountAsync();

        var items = await query
            .Skip((q.Page - 1) * q.PageSize)
            .Take(q.PageSize)
            .Select(r => new ReviewListItemDto
            {
                Id = r.Id,
                Rating = r.Rating,
                Comment = r.Comment,
                CustomerId = r.CustomerId,
                CustomerName = r.Customer.FullName,
                CreatedAt = r.CreatedAt
            })
            .ToListAsync();

        return Ok(new PagedResult<ReviewListItemDto>(items, total, q.Page, q.PageSize));
    }
}
