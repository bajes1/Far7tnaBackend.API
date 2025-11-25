using Far7tnaBackend.Domain.Entities;

public class Notification : BaseEntity
{
    public Guid UserId { get; set; }          // FK الحقيقي
    public User? User { get; set; }           // Navigation

    public string Title { get; set; } = "";
    public string Body { get; set; } = "";
    public bool IsRead { get; set; }

    public string? Type { get; set; }         // اختياري
    public Guid? ReferenceId { get; set; }    // اختياري
}

