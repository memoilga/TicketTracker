using TicketTracker.Api.Infrastructure;
using TicketTracker.Application.Common;

namespace TicketTracker.Api.Features.Auth.SignUp;

public static class SignUpEndpoint
{
    public static void Map(IEndpointRouteBuilder app)
    {
        app.MapPost("/api/auth/signup", HandleAsync)
            .RequireRateLimiting(AppPolicies.AuthRateLimit)
            .WithCsrfProtection()
            .WithRequestValidation<SignUpRequest>();
    }

    private static async Task<IResult> HandleAsync(SignUpRequest request, SignUpHandler handler, CancellationToken cancellationToken)
    {
        Result result = await handler.HandleAsync(request, cancellationToken);
        if (result.IsFailure)
        {
            return ProblemDetailsFactory.FromError(result.Error!);
        }

        return Results.StatusCode(StatusCodes.Status201Created);
    }
}
