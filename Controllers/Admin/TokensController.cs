using Far7tnaBackend.Api.Application.Interfaces.Auth;
using Far7tnaBackend.Application.DTOs.Auth;
using Far7tnaBackend.Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Far7tnaBackend.Api.Controllers
{
    [ApiController]
    [Route("api/tokens")]
    public class TokensController : ControllerBase
    {
        private readonly AppDbContext _db;
        private readonly IAuthService _auth;

        public TokensController(AppDbContext db, IAuthService auth)
        {
            _db = db;
            _auth = auth;
        }

        [HttpPost("refresh")]
        public async Task<ActionResult<AuthResultDto>> Refresh([FromBody] RefreshDto dto)
        {
            var stored = await _db.RefreshTokens
                .Include(x => x.User)
                .FirstOrDefaultAsync(x => x.Token == dto.RefreshToken);

            if (stored == null || stored.IsRevoked || stored.ExpiresAtUtc < DateTime.UtcNow)
                return Unauthorized("Invalid or expired refresh token.");

            var user = stored.User;
            if (user == null || user.IsDeleted)
                return Unauthorized("User not found.");

            // نعمل revoke للـ token القديم
            stored.RevokedAtUtc = DateTime.UtcNow;
            await _db.SaveChangesAsync();

            // نصدر Access + Refresh جديدين
            return await _auth.IssueTokens(user);
        }
    }
}
