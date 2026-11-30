using System.Security.Claims;

namespace Notes.Api.Extensions
{
    public static class ClaimsPrincipalExtensions
    {
        public static Guid GetUserId(this ClaimsPrincipal user)
        {
            var sub = user.FindFirstValue("sub");

            if (!Guid.TryParse(sub, out Guid userId))
                throw new UnauthorizedAccessException();

            return userId;
        }
    }
}
