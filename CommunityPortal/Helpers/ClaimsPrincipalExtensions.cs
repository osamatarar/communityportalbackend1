using System.Security.Claims;

namespace CommunityPortal.Helpers
{
    public static class ClaimsPrincipalExtensions
    {
        public static long GetUserId(this ClaimsPrincipal user)
        {
            var claim = user.FindFirst("UserId")?.Value;
            return long.TryParse(claim, out var id) ? id : 0;
        }

        public static long GetRoleId(this ClaimsPrincipal user)
        {
            var claim = user.FindFirst("RoleId")?.Value;
            return long.TryParse(claim, out var id) ? id : 0;
        }
        public static string? GetFullName(this ClaimsPrincipal user)
        {
            return user.Identity?.Name;
        }
    }
}
