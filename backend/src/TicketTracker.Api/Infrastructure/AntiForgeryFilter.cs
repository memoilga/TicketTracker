using System.Security.Cryptography;
using System.Text;

namespace TicketTracker.Api.Infrastructure;

public static class AntiForgery
{
    public const string CookieName = "csrf-token";
    public const string HeaderName = "X-CSRF-Token";
    private const int TokenByteLength = 32;

    public static IApplicationBuilder UseCsrfCookie(this IApplicationBuilder app)
    {
        return app.Use(async (context, next) =>
        {
            if (!context.Request.Cookies.ContainsKey(CookieName))
            {
                string token = Convert.ToBase64String(RandomNumberGenerator.GetBytes(TokenByteLength))
                    .Replace('+', '-')
                    .Replace('/', '_')
                    .TrimEnd('=');
                context.Response.Cookies.Append(CookieName, token, new CookieOptions
                {
                    HttpOnly = false,
                    SameSite = SameSiteMode.Strict,
                    Secure = context.Request.IsHttps,
                    Path = "/"
                });
            }

            await next();
        });
    }
}

public sealed class AntiForgeryFilter : IEndpointFilter
{
    public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
    {
        HttpRequest request = context.HttpContext.Request;
        string? cookieToken = request.Cookies[AntiForgery.CookieName];
        string? headerToken = request.Headers[AntiForgery.HeaderName];

        if (string.IsNullOrEmpty(cookieToken) || string.IsNullOrEmpty(headerToken) || !TokensMatch(cookieToken, headerToken))
        {
            return Results.Problem(detail: "Anti-forgery token is missing or invalid.", statusCode: StatusCodes.Status403Forbidden);
        }

        return await next(context);
    }

    private static bool TokensMatch(string cookieToken, string headerToken)
    {
        byte[] cookieBytes = Encoding.UTF8.GetBytes(cookieToken);
        byte[] headerBytes = Encoding.UTF8.GetBytes(headerToken);
        return CryptographicOperations.FixedTimeEquals(cookieBytes, headerBytes);
    }
}

public static class AntiForgeryFilterExtensions
{
    public static RouteHandlerBuilder WithCsrfProtection(this RouteHandlerBuilder builder)
    {
        return builder.AddEndpointFilter<AntiForgeryFilter>();
    }
}
