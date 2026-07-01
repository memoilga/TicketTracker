using TicketTracker.Api.Infrastructure;
using TicketTracker.Application.Common;

namespace TicketTracker.Api.Features.Epics.CreateEpic;

public static class CreateEpicEndpoint
{
    public static void Map(IEndpointRouteBuilder app)
    {
        app.MapPost("/api/teams/{teamId:guid}/epics", HandleAsync)
            .WithCsrfProtection()
            .WithRequestValidation<CreateEpicRequest>()
            .RequireAuthorization(AppPolicies.VerifiedUser);
    }

    private static async Task<IResult> HandleAsync(Guid teamId, CreateEpicRequest request, CreateEpicHandler handler, CancellationToken cancellationToken)
    {
        Result<EpicResponse> result = await handler.HandleAsync(teamId, request, cancellationToken);
        if (result.IsFailure)
        {
            return ProblemDetailsFactory.FromError(result.Error!);
        }

        EpicResponse epic = result.Value!;
        return Results.Created($"/api/epics/{epic.Id}", epic);
    }
}
