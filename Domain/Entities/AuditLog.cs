using Far7tnaBackend.Domain.Entities;

namespace Far7tnaBackend.Api.Domain.Entities
{
    public class AuditLog : BaseEntity
    {
       // public Guid Id { get; set; }
        public DateTime OccurredAtUtc { get; set; } = DateTime.UtcNow;
        public string ActorType { get; set; } = "User";   // User/System
        public Guid? ActorId { get; set; }                // UserId إذا كان User
        public string Action { get; set; } = null!;       // Create/Update/Delete/Login/Logout...
        public string EntityType { get; set; } = null!;   // User/Vendor/Service/Product/Booking/Review/Notification/Category...
        public Guid? EntityId { get; set; }
        public string? MetadataJson { get; set; }         // تفاصيل إضافية JSON (قبل/بعد)
        public string? IpAddress { get; set; }
    }

}
