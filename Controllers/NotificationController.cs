using Far7tnaBackend.Application.Common;
using Far7tnaBackend.Application.DTOs;
using Far7tnaBackend.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace Far7tnaBackend.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/notifications")]
public class NotificationsController : ControllerBase
{
    private readonly AppDbContext _db;

    public NotificationsController(AppDbContext db)
    {
        _db = db;
    }

    private Guid CurrentUserId()
        => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    /// <summary>
    /// إرجاع إشعارات المستخدم الحالي مع Paging + فلتر IsRead اختياري
    /// GET /api/notifications
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<PagedResult<NotificationListItemDto>>> Get([FromQuery] NotificationQueryDto q)
    {
        var uid = CurrentUserId();

        // أولاً: نبني الـ query بدون OrderBy
        IQueryable<Notification> query = _db.Notifications
            .AsNoTracking()
            .Where(n => n.UserId == uid);

        if (q.IsRead.HasValue)
            query = query.Where(n => n.IsRead == q.IsRead.Value);

        // ثانياً: نضيف الـ OrderBy قبل التنفيذ
        query = query.OrderByDescending(n => n.CreatedAt);

        var total = await query.CountAsync();

        var items = await query
            .Skip((q.Page - 1) * q.PageSize)
            .Take(q.PageSize)
            .Select(n => new NotificationListItemDto
            {
                Id = n.Id,
                Title = n.Title,
                Body = n.Body,
                IsRead = n.IsRead,
                CreatedAt = n.CreatedAt
            })
            .ToListAsync();

        return Ok(new PagedResult<NotificationListItemDto>(items, total, q.Page, q.PageSize));
    }

    /// <summary>
    /// تحديد إشعار واحد كمقروء
    /// POST /api/notifications/{id}/read
    /// </summary>
    [HttpPost("{id:guid}/read")]
    public async Task<IActionResult> MarkRead(Guid id)
    {
        var uid = CurrentUserId();

        var n = await _db.Notifications
            .FirstOrDefaultAsync(x => x.Id == id && x.UserId == uid);

        if (n == null)
            return NotFound();

        if (!n.IsRead)
        {
            n.IsRead = true;
            await _db.SaveChangesAsync();
        }

        return Ok(new { success = true });
    }

    /// <summary>
    /// تحديد كل إشعارات المستخدم كمقروءة
    /// POST /api/notifications/read-all
    /// </summary>
    [HttpPost("read-all")]
    public async Task<IActionResult> MarkAllRead()
    {
        var uid = CurrentUserId();

        var notifications = await _db.Notifications
            .Where(n => n.UserId == uid && !n.IsRead)
            .ToListAsync();

        if (notifications.Count == 0)
            return Ok(new { success = true, updated = 0 });

        foreach (var n in notifications)
            n.IsRead = true;

        await _db.SaveChangesAsync();

        return Ok(new { success = true, updated = notifications.Count });
    }
}
