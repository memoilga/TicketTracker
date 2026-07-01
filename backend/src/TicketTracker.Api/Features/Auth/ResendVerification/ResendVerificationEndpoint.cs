using TicketTracker.Api.Infrastructure;
using TicketTracker.Application.Common;

namespace TicketTracker.Api.Features.Auth.ResendVerification;

public static class ResendVerificationEndpoint
{
    public static void Map(IEndpointRouteBuilder app)
    {
        app.MapPost("/api/auth/resend-verification", HandleAsync)
            .RequireRateLimiting(AppPolicies.AuthRateLimit)
            .WithCsrfProtection()
            .WithRequestValidation<ResendVerificationRequest>();
    }

    private static async Task<IResult> HandleAsync(ResendVerificationRequest request, ResendVerificationHandler handler, CancellationToken cancellationToken)
    {
        Result result = await handler.HandleAsync(request, cancellationToken);
        if (result.IsFailure)
        {
            return ProblemDetailsFactory.FromError(result.Error!);
        }

        return Results.Accepted();
    }
}
