using System.Security.Claims;

namespace TicketTracker.Api.Infrastructure;

public static class AppClaimTypes
{
    public const string EmailVerified = "email_verified";
}

public static class ClaimsPrincipalExtensions
{
    public static Guid GetUserId(this ClaimsPrincipal principal)
    {
        string? value = principal.FindFirstValue(ClaimTypes.NameIdentifier);
        if (Guid.TryParse(value, out Guid id))
        {
            return id;
        }

        throw new InvalidOperationException("The authenticated principal does not contain a valid user identifier.");
    }

    public static string GetEmail(this ClaimsPrincipal principal)
    {
        return principal.FindFirstValue(ClaimTypes.Email)
            ?? throw new InvalidOperationException("The authenticated principal does not contain an email claim.");
    }
}
