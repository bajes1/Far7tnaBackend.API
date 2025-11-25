using Far7tnaBackend.Api.Application.Interfaces;
using Far7tnaBackend.Api.Domain.Entities;
using Far7tnaBackend.Infrastructure.Persistence;
using System.Security.Claims;

namespace Far7tnaBackend.Api.Infrastructure.Services
{
    public class AuditService : IAuditService
    {
        private readonly AppDbContext _db;
        public AuditService(AppDbContext db) { _db = db; }

        public async Task LogAsync(ClaimsPrincipal user, string action, string entityType, Guid? entityId, object? meta = null)
        {
            var actorId = user?.FindFirst("sub")?.Value;
            var log = new AuditLog
            {
                Id = Guid.NewGuid(),
                ActorType = string.IsNullOrEmpty(actorId) ? "System" : "User",
                ActorId = string.IsNullOrEmpty(actorId) ? null : Guid.Parse(actorId),
                Action = action,
                EntityType = entityType,
                EntityId = entityId,
                OccurredAtUtc = DateTime.UtcNow,
                MetadataJson = meta is null ? null : System.Text.Json.JsonSerializer.Serialize(meta),
                CreatedAt = DateTime.UtcNow
            };
            _db.AuditLogs.Add(log);
            await _db.SaveChangesAsync();
        }
    }
}
