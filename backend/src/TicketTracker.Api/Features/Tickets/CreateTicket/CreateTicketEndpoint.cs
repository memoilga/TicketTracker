using System.Security.Claims;
using TicketTracker.Api.Infrastructure;
using TicketTracker.Application.Common;

namespace TicketTracker.Api.Features.Tickets.CreateTicket;

public static class CreateTicketEndpoint
{
    public static void Map(IEndpointRouteBuilder app)
    {
        app.MapPost("/api/teams/{teamId:guid}/tickets", HandleAsync)
            .WithCsrfProtection()
            .WithRequestValidation<CreateTicketRequest>()
            .RequireAuthorization(AppPolicies.VerifiedUser);
    }

    private static async Task<IResult> HandleAsync(Guid teamId, CreateTicketRequest request, CreateTicketHandler handler, ClaimsPrincipal principal, CancellationToken cancellationToken)
    {
        Result<TicketResponse> result = await handler.HandleAsync(teamId, request, principal.GetUserId(), cancellationToken);
        if (result.IsFailure)
        {
            return ProblemDetailsFactory.FromError(result.Error!);
        }

        TicketResponse ticket = result.Value!;
        return Results.Created($"/api/tickets/{ticket.Id}", ticket);
    }
}
