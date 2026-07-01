using TicketTracker.Api.Infrastructure;
using TicketTracker.Application.Common;

namespace TicketTracker.Api.Features.Auth.VerifyEmail;

public static class VerifyEmailEndpoint
{
    public static void Map(IEndpointRouteBuilder app)
    {
        app.MapPost("/api/auth/verify-email", HandleAsync)
            .WithCsrfProtection()
            .WithRequestValidation<VerifyEmailRequest>();
    }

    private static async Task<IResult> HandleAsync(VerifyEmailRequest request, VerifyEmailHandler handler, CancellationToken cancellationToken)
    {
        Result result = await handler.HandleAsync(request, cancellationToken);
        if (result.IsFailure)
        {
            return ProblemDetailsFactory.FromError(result.Error!);
        }

        return Results.Ok();
    }
}
