using Far7tnaBackend.Application.DTOs.Auth;
using Far7tnaBackend.Domain.Entities;

namespace Far7tnaBackend.Api.Application.Interfaces.Auth
{
    public interface IAuthService
    {
        Task<AuthResponseDto> RegisterAsync(RegisterDto dto);
        Task<AuthResponseDto?> LoginAsync(LoginDto dto);

        // إصدار Access + Refresh tokens (تستخدمها TokensController)
        Task<AuthResultDto> IssueTokens(User user);
    }
}
