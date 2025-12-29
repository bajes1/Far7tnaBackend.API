namespace Far7tnaBackend.Application.DTOs.Auth
{
    public class RegisterDto
    {
        public string FullName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Phone { get; set; } = null!;
        public string Password { get; set; } = null!;
        public string Role { get; set; } = "Customer";
    }

    public class LoginDto
    {
        public string Email { get; set; } = null!;
        public string Password { get; set; } = null!;
    }

    public class RefreshDto
    {
        public string RefreshToken { get; set; } = null!;
    }

    // معلومات المستخدم داخل نتيجة الـ Auth
    public class AuthUserDto
    {
        public Guid Id { get; set; }
        public string FullName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Role { get; set; } = null!;
    }

    // نتيجة Login / Refresh (JWT + Refresh + User)
    public class AuthResultDto
    {
        public string AccessToken { get; set; } = null!;
        public string RefreshToken { get; set; } = null!;
        public AuthUserDto User { get; set; } = null!;
    }

    // نتيجة بسيطة للـ Register/Login القديم اللي برجع فقط JWT
    public record AuthResponseDto(string Token, string FullName, string Email, string Role);
}
