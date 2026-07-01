using TicketTracker.Api.Infrastructure;
using TicketTracker.Application.Common;

namespace TicketTracker.Api.Features.Comments.ListComments;

public static class ListCommentsEndpoint
{
    public static void Map(IEndpointRouteBuilder app)
    {
        app.MapGet("/api/tickets/{ticketId:guid}/comments", HandleAsync)
            .RequireAuthorization(AppPolicies.VerifiedUser);
    }

    private static async Task<IResult> HandleAsync(Guid ticketId, ListCommentsHandler handler, CancellationToken cancellationToken)
    {
        Result<List<CommentResponse>> result = await handler.HandleAsync(ticketId, cancellationToken);
        if (result.IsFailure)
        {
            return ProblemDetailsFactory.FromError(result.Error!);
        }

        return Results.Ok(result.Value);
    }
}
