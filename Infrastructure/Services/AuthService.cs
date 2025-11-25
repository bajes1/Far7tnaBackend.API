using Far7tnaBackend.Api.Application.Interfaces.Auth;
using Far7tnaBackend.Api.Domain.Entities;
using Far7tnaBackend.Application.DTOs.Auth;
using Far7tnaBackend.Domain.Entities;
using Far7tnaBackend.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace Far7tnaBackend.Infrastructure.Services
{
    public class AuthService : IAuthService
    {
        private readonly AppDbContext _db;
        private readonly IConfiguration _cfg;

        public AuthService(AppDbContext db, IConfiguration cfg)
        {
            _db = db;
            _cfg = cfg;
        }

        // =================== Register ===================
        public async Task<AuthResponseDto> RegisterAsync(RegisterDto dto)
        {
            if (await _db.Users.AnyAsync(u => u.Email == dto.Email))
                throw new InvalidOperationException("Email already exists");

            var user = new User
            {
                FullName = dto.FullName,
                Email = dto.Email,
                Phone = dto.Phone,
                PasswordHash = Hash(dto.Password),
                Role = string.IsNullOrWhiteSpace(dto.Role) ? "Customer" : dto.Role
            };

            _db.Users.Add(user);
            await _db.SaveChangesAsync();

            var token = GenerateJwtToken(user);
            return new AuthResponseDto(token, user.FullName, user.Email, user.Role);
        }

        // ==================== Login =====================
        public async Task<AuthResponseDto?> LoginAsync(LoginDto dto)
        {
            var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == dto.Email && !u.IsDeleted);
            if (user == null) return null;

            if (user.PasswordHash != Hash(dto.Password))
                return null;

            var token = GenerateJwtToken(user);
            return new AuthResponseDto(token, user.FullName, user.Email, user.Role);
        }

        // =============== Helpers: Hash + JWT ============
        private static string Hash(string input)
        {
            using var sha = SHA256.Create();
            var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(input));
            return Convert.ToHexString(bytes);
        }

        private string GenerateJwtToken(User user)
        {
            var key = _cfg["Jwt:Key"] ?? "dev-secret-key-change";
            var creds = new SigningCredentials(
                new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)),
                SecurityAlgorithms.HmacSha256);

            var claims = new List<Claim>
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.FullName),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.Role)
            };

            var jwt = new JwtSecurityToken(
                claims: claims,
                expires: DateTime.UtcNow.AddDays(7),
                signingCredentials: creds);

            return new JwtSecurityTokenHandler().WriteToken(jwt);
        }

        // ============== IssueTokens (Access + Refresh) ==============
        public async Task<AuthResultDto> IssueTokens(User user)
        {
            var accessToken = GenerateJwtToken(user);

            var refresh = new RefreshToken
            {
                UserId = user.Id,
                Token = Guid.NewGuid().ToString("N"),
                ExpiresAtUtc = DateTime.UtcNow.AddDays(7),
                // RevokedAtUtc = null (افتراضياً null)
                IpAddress = null
            };

            _db.RefreshTokens.Add(refresh);
            await _db.SaveChangesAsync();

            return new AuthResultDto
            {
                AccessToken = accessToken,
                RefreshToken = refresh.Token,
                User = new AuthUserDto
                {
                    Id = user.Id,
                    FullName = user.FullName,
                    Email = user.Email,
                    Role = user.Role
                }
            };
        }
    }
}
