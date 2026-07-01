using System.Security.Claims;
using TicketTracker.Api.Infrastructure;
using TicketTracker.Application.Common;

namespace TicketTracker.Api.Features.Auth.CurrentUser;

public static class CurrentUserEndpoint
{
    public static void Map(IEndpointRouteBuilder app)
    {
        app.MapGet("/api/auth/me", HandleAsync)
            .RequireAuthorization(AppPolicies.VerifiedUser);
    }

    private static async Task<IResult> HandleAsync(ClaimsPrincipal principal, CurrentUserHandler handler, CancellationToken cancellationToken)
    {
        Result<AuthUserResponse> result = await handler.HandleAsync(principal.GetUserId(), cancellationToken);
        if (result.IsFailure)
        {
            return ProblemDetailsFactory.FromError(result.Error!);
        }

        return Results.Ok(result.Value);
    }
}
