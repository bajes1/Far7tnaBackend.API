using System.Security.Claims;

namespace Far7tnaBackend.Api.Common
{
    public static class UserContextExtensions
    {
        public static Guid UserId(this ClaimsPrincipal u)
            => Guid.Parse(u.FindFirstValue(ClaimTypes.NameIdentifier)!);

        public static string Role(this ClaimsPrincipal u)
            => u.FindFirstValue(ClaimTypes.Role) ?? "";
    }
}
