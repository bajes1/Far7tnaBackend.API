using Far7tnaBackend.Application.Common;

namespace Far7tnaBackend.Application.DTOs;

public class NotificationListItemDto
{
    public Guid Id { get; set; }
    public string Title { get; set; } = null!;
    public string Body { get; set; } = null!;
    public bool IsRead { get; set; }
    public DateTime CreatedAt { get; set; }
}

/// <summary>
/// فلترة الإشعارات مع الـ Paging
/// يرث من PagedRequest الموجود عندك مسبقاً
/// </summary>
public class NotificationQueryDto : PagedRequest
{
    public bool? IsRead { get; set; }
}
