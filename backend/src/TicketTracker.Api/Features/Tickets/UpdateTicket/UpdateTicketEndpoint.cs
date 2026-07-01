using TicketTracker.Api.Infrastructure;
using TicketTracker.Application.Common;

namespace TicketTracker.Api.Features.Tickets.UpdateTicket;

public static class UpdateTicketEndpoint
{
    public static void Map(IEndpointRouteBuilder app)
    {
        app.MapPut("/api/tickets/{id:guid}", HandleAsync)
            .WithCsrfProtection()
            .WithRequestValidation<UpdateTicketRequest>()
            .RequireAuthorization(AppPolicies.VerifiedUser);
    }

    private static async Task<IResult> HandleAsync(Guid id, UpdateTicketRequest request, UpdateTicketHandler handler, CancellationToken cancellationToken)
    {
        Result<TicketResponse> result = await handler.HandleAsync(id, request, cancellationToken);
        if (result.IsFailure)
        {
            return ProblemDetailsFactory.FromError(result.Error!);
        }

        return Results.Ok(result.Value);
    }
}
