using Far7tnaBackend.Domain.Entities;

namespace Far7tnaBackend.Api.Domain.Entities
{
    public class RefreshToken : BaseEntity
    {
        public Guid UserId { get; set; }
        public string Token { get; set; } = null!;

        // أوقات انتهاء / إلغاء التوكن
        public DateTime ExpiresAtUtc { get; set; }
        public DateTime? RevokedAtUtc { get; set; }

        public string? ReplacedByToken { get; set; }
        public string? IpAddress { get; set; }

        public User? User { get; set; }

        // خصائص مساعدة
        public bool IsRevoked => RevokedAtUtc != null;
        public bool IsActive => RevokedAtUtc == null && ExpiresAtUtc > DateTime.UtcNow;
    }
}
