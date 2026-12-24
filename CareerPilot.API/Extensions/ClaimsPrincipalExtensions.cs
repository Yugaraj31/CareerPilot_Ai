using System.Security.Claims;

namespace CareerPilot.API.Extensions;

public static class ClaimsPrincipalExtensions
{
    public static Guid GetRequiredUserId(this ClaimsPrincipal user)
    {
        var claim = user.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(claim, out var userId))
        {
            throw new UnauthorizedAccessException("Authenticated user identifier is missing.");
        }

        return userId;
    }
}