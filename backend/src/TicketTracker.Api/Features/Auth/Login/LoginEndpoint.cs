using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using TicketTracker.Api.Infrastructure;
using TicketTracker.Application.Common;

namespace TicketTracker.Api.Features.Auth.Login;

public static class LoginEndpoint
{
    public static void Map(IEndpointRouteBuilder app)
    {
        app.MapPost("/api/auth/login", HandleAsync)
            .RequireRateLimiting(AppPolicies.AuthRateLimit)
            .WithCsrfProtection()
            .WithRequestValidation<LoginRequest>();
    }

    private static async Task<IResult> HandleAsync(LoginRequest request, LoginHandler handler, HttpContext httpContext, CancellationToken cancellationToken)
    {
        Result<AuthUserResponse> result = await handler.HandleAsync(request, cancellationToken);
        if (result.IsFailure)
        {
            return ProblemDetailsFactory.FromError(result.Error!);
        }

        AuthUserResponse user = result.Value!;
        await SignInAsync(httpContext, user);
        return Results.Ok(user);
    }

    private static async Task SignInAsync(HttpContext httpContext, AuthUserResponse user)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Email, user.Email),
            new(AppClaimTypes.EmailVerified, "true")
        };

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        await httpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity));
    }
}
