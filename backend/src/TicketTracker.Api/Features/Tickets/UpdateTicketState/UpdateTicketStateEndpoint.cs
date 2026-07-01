using TicketTracker.Api.Infrastructure;
using TicketTracker.Application.Common;

namespace TicketTracker.Api.Features.Tickets.UpdateTicketState;

public static class UpdateTicketStateEndpoint
{
    public static void Map(IEndpointRouteBuilder app)
    {
        app.MapPatch("/api/tickets/{id:guid}/state", HandleAsync)
            .WithCsrfProtection()
            .WithRequestValidation<UpdateTicketStateRequest>()
            .RequireAuthorization(AppPolicies.VerifiedUser);
    }

    private static async Task<IResult> HandleAsync(Guid id, UpdateTicketStateRequest request, UpdateTicketStateHandler handler, CancellationToken cancellationToken)
    {
        Result<TicketResponse> result = await handler.HandleAsync(id, request, cancellationToken);
        if (result.IsFailure)
        {
            return ProblemDetailsFactory.FromError(result.Error!);
        }

        return Results.Ok(result.Value);
    }
}
