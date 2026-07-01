using TicketTracker.Api.Infrastructure;
using TicketTracker.Application.Common;

namespace TicketTracker.Api.Features.Epics.UpdateEpic;

public static class UpdateEpicEndpoint
{
    public static void Map(IEndpointRouteBuilder app)
    {
        app.MapPut("/api/epics/{id:guid}", HandleAsync)
            .WithCsrfProtection()
            .WithRequestValidation<UpdateEpicRequest>()
            .RequireAuthorization(AppPolicies.VerifiedUser);
    }

    private static async Task<IResult> HandleAsync(Guid id, UpdateEpicRequest request, UpdateEpicHandler handler, CancellationToken cancellationToken)
    {
        Result<EpicResponse> result = await handler.HandleAsync(id, request, cancellationToken);
        if (result.IsFailure)
        {
            return ProblemDetailsFactory.FromError(result.Error!);
        }

        return Results.Ok(result.Value);
    }
}
