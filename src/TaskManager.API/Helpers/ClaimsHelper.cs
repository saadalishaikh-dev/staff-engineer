using System.Security.Claims;

namespace TaskManager.API.Helpers;

/// <summary>
/// Helper to extract user identity from JWT claims.
/// Interview topic: How does ASP.NET Core resolve the current user from a JWT?
/// The JwtBearer middleware decodes the token and populates HttpContext.User (ClaimsPrincipal).
/// </summary>
public static class ClaimsHelper
{
    public static int GetUserId(ClaimsPrincipal user)
    {
        var claim = user.FindFirst(ClaimTypes.NameIdentifier)
                 ?? user.FindFirst("sub");

        if (claim is null || !int.TryParse(claim.Value, out var userId))
            throw new UnauthorizedAccessException("Invalid or missing user claim.");

        return userId;
    }

    public static string GetEmail(ClaimsPrincipal user)
    {
        return user.FindFirst(ClaimTypes.Email)?.Value
            ?? throw new UnauthorizedAccessException("Email claim not found.");
    }
}
