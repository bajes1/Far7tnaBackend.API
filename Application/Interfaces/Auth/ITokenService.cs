using Far7tnaBackend.Domain.Entities;

namespace Far7tnaBackend.Api.Application.Interfaces.Auth
{
    public interface ITokenService
    {
        string GenerateAccessToken(User user, DateTime nowUtc);
        (string token, DateTime expiresAtUtc) GenerateRefreshToken(DateTime nowUtc, int refreshDays);
    }
}
