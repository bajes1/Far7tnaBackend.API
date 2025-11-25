using System.Security.Claims;

namespace Far7tnaBackend.Api.Application.Interfaces
{
    public interface IAuditService
    {
        Task LogAsync(ClaimsPrincipal user, string action, string entityType, Guid? entityId, object? meta = null);
    }
}

