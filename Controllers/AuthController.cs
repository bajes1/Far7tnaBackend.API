//using Far7tnaBackend.Api.Application.DTOs.Auth;
//using Far7tnaBackend.Domain.Entities;
//using Far7tnaBackend.Infrastructure.Persistence;
//using Microsoft.AspNetCore.Authorization;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.EntityFrameworkCore;
//using Microsoft.IdentityModel.Tokens;
//using System.IdentityModel.Tokens.Jwt;
//using System.Security.Claims;
//using System.Security.Cryptography;
//using System.Text;

//namespace Far7tnaBackend.Api.Controllers;
//[ApiController][Route("api/auth")]
//public class AuthController:ControllerBase{

//  private readonly AppDbContext _db;
//   private readonly IConfiguration _cfg;
//  public AuthController(AppDbContext db,IConfiguration cfg){_db=db;_cfg=cfg;}
//  [HttpPost("register")]
//  public async Task<IActionResult> Register(RegisterDto dto){
//    if(await _db.Users.AnyAsync(u=>u.Email==dto.Email)) return BadRequest(new{message="Email already exists"});
//    using var sha=SHA256.Create(); var pwd=Convert.ToHexString(sha.ComputeHash(Encoding.UTF8.GetBytes(dto.Password)));
//    var u=new User{FullName=dto.FullName,Email=dto.Email,Phone=dto.Phone,PasswordHash=pwd,Role=dto.Role};
//    _db.Users.Add(u); await _db.SaveChangesAsync();
//    return Ok(new{success=true,data=new{ token=Jwt(u), fullName=u.FullName, email=u.Email, role=u.Role }});
//  }
//  [HttpPost("login")]
//  public async Task<IActionResult> Login(LoginDto dto){

//        // .. ???? ???????? + ????? Access & Refresh
//        //???? RefreshToken ?? ???? RefreshTokens (UserId, Token, ExpiresAtUtc, IpAddress)
//        // return new { accessToken, refreshToken };
//        using var sha=SHA256.Create(); var pwd=Convert.ToHexString(sha.ComputeHash(Encoding.UTF8.GetBytes(dto.Password)));
//    var u=await _db.Users.FirstOrDefaultAsync(x=>x.Email==dto.Email && x.PasswordHash==pwd);
//    if(u==null) return Unauthorized(new{message="Invalid credentials"});
//    return Ok(new{success=true,data=new{ token=Jwt(u), fullName=u.FullName, email=u.Email, role=u.Role }});
//  }

//    //[HttpPost("refresh")]
//    //[AllowAnonymous]
//    //public async Task<ActionResult> Refresh(RefreshDto dto)
//    //{
//    //    // .. ???? ?? ???? ???RefreshToken ???? Active
//    //    // ???? Access ???? ??? ?????? Refresh (Rotate)
//    //    // ???? ?? Audit (Action=Refresh)
//    //}
//    private string Jwt(User u){
//    var key=new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_cfg["Jwt:Key"]!));
//    var creds=new SigningCredentials(key,SecurityAlgorithms.HmacSha256);
//    var claims=new List<Claim>{ new Claim(ClaimTypes.NameIdentifier,u.Id.ToString()), new Claim(ClaimTypes.Email,u.Email), new Claim(ClaimTypes.Role,u.Role), new Claim(ClaimTypes.Name,u.FullName)};
//    var t=new JwtSecurityToken(_cfg["Jwt:Issuer"],_cfg["Jwt:Audience"],claims,expires:DateTime.UtcNow.AddMinutes(int.Parse(_cfg["Jwt:ExpireMinutes"]??"120")),signingCredentials:creds);
//    return new JwtSecurityTokenHandler().WriteToken(t);
//  }
//}


using Far7tnaBackend.Application.DTOs.Auth;
using Far7tnaBackend.Api.Application.Interfaces.Auth;
using Far7tnaBackend.Api.Domain.Entities;
using Far7tnaBackend.Api.Services.Auth;
using Far7tnaBackend.Domain.Entities;
using Far7tnaBackend.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using System.Security.Cryptography;

namespace Far7tnaBackend.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly IPasswordHasher<User> _hasher;
    private readonly ITokenService _token;
    private readonly IConfiguration _cfg;

    public AuthController(AppDbContext db, IPasswordHasher<User> hasher, ITokenService token, IConfiguration cfg)
    {
        _db = db;
        _hasher = hasher;
        _token = token;
        _cfg = cfg;
    }

    [HttpPost("register")]
    [AllowAnonymous]
    public async Task<ActionResult<AuthResultDto>> Register([FromBody] RegisterDto dto)
    {
        if (await _db.Users.AnyAsync(u => u.Email == dto.Email))
            return Conflict("Email already exists.");

        var user = new User
        {
            Id = Guid.NewGuid(),
            FullName = dto.FullName,
            Email = dto.Email,
            Phone = dto.Phone,
            Role = dto.Role,
            CreatedAt = DateTime.UtcNow
        };
        user.PasswordHash = _hasher.HashPassword(user, dto.Password);

        _db.Users.Add(user);
        await _db.SaveChangesAsync();

        return await IssueTokens(user);
    }

    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<ActionResult<AuthResultDto>> Login([FromBody] LoginDto dto)
    {
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == dto.Email && !u.IsDeleted);
        if (user is null) return Unauthorized("Invalid credentials.");
        
        var result =  _hasher.VerifyHashedPassword(user, user.PasswordHash, dto.Password);
        if (result == PasswordVerificationResult.Failed) return Unauthorized("Invalid credentials.");

        user.LastLoginAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        return await IssueTokens(user);
    }

    [HttpPost("refresh")]
    [AllowAnonymous]
    public async Task<ActionResult<AuthResultDto>> Refresh([FromBody] RefreshDto dto)
    {
        var now = DateTime.UtcNow;
        var tokenRow = await _db.RefreshTokens.FirstOrDefaultAsync(t => t.Token == dto.RefreshToken && !t.IsDeleted);

        if (tokenRow is null || tokenRow.RevokedAtUtc != null || tokenRow.ExpiresAtUtc <= now)
            return Unauthorized("Invalid refresh token.");

        var user = await _db.Users.FindAsync(tokenRow.UserId);
        if (user is null || user.IsDeleted) return Unauthorized("User not found.");

        // Rotate refresh token
        tokenRow.RevokedAtUtc = now;
        var refreshDays = int.TryParse(_cfg["Jwt:RefreshTokenDays"], out var d) ? d : 14;
        var (newRefresh, newExp) = _token.GenerateRefreshToken(now, refreshDays);

        var rt = new RefreshToken
        {
            Id = Guid.NewGuid(),
            UserId = user.Id,
            Token = newRefresh,
            ExpiresAtUtc = newExp,
            ReplacedByToken = tokenRow.Token,
            IpAddress = HttpContext.Connection.RemoteIpAddress?.ToString(),
            CreatedAt = now
        };

        _db.RefreshTokens.Add(rt);
        await _db.SaveChangesAsync();

        var access = _token.GenerateAccessToken(user, now);
        var accessExp = now.AddMinutes(int.TryParse(_cfg["Jwt:AccessTokenMinutes"], out var m) ? m : 60);

        return Ok(new AuthResultDto
        {
            AccessToken = access,
            RefreshToken = newRefresh,
            User = new AuthUserDto
            {
                Id = user.Id,
                FullName = user.FullName,
                Email = user.Email,
                Role = user.Role
            }
        });


    }

    [HttpPost("logout")]
    [Authorize]
    public async Task<ActionResult> Logout([FromBody] RefreshDto dto)
    {
        var tokenRow = await _db.RefreshTokens.FirstOrDefaultAsync(t => t.Token == dto.RefreshToken && !t.IsDeleted);
        if (tokenRow is null) return Ok(); // already invalid

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub");
        if (Guid.TryParse(userId, out var uid))
        {
            if (tokenRow.UserId != uid) return Forbid();
        }

        tokenRow.RevokedAtUtc = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        return NoContent();
    }

    private async Task<ActionResult<AuthResultDto>> IssueTokens(User user)
    {
        var now = DateTime.UtcNow;
        var access = _token.GenerateAccessToken(user, now);
        var accessExp = now.AddMinutes(int.TryParse(_cfg["Jwt:AccessTokenMinutes"], out var m) ? m : 60);

        var refreshDays = int.TryParse(_cfg["Jwt:RefreshTokenDays"], out var d) ? d : 14;
        var (refresh, refreshExp) = _token.GenerateRefreshToken(now, refreshDays);

        _db.RefreshTokens.Add(new RefreshToken
        {
            Id = Guid.NewGuid(),
            UserId = user.Id,
            Token = refresh,
            ExpiresAtUtc = refreshExp,
            IpAddress = HttpContext.Connection.RemoteIpAddress?.ToString(),
            CreatedAt = now

        });

        await _db.SaveChangesAsync();

        return Ok(new AuthResultDto
        {
            AccessToken = access,
            RefreshToken = refresh,
            User = new AuthUserDto
            {
                Id = user.Id,
                FullName = user.FullName,
                Email = user.Email,
                Role = user.Role
            }
        });



    }
}
