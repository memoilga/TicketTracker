using System.Security.Claims;
using TicketTracker.Api.Infrastructure;
using TicketTracker.Application.Common;

namespace TicketTracker.Api.Features.Comments.AddComment;

public static class AddCommentEndpoint
{
    public static void Map(IEndpointRouteBuilder app)
    {
        app.MapPost("/api/tickets/{ticketId:guid}/comments", HandleAsync)
            .WithCsrfProtection()
            .WithRequestValidation<AddCommentRequest>()
            .RequireAuthorization(AppPolicies.VerifiedUser);
    }

    private static async Task<IResult> HandleAsync(Guid ticketId, AddCommentRequest request, AddCommentHandler handler, ClaimsPrincipal principal, CancellationToken cancellationToken)
    {
        Result<CommentResponse> result = await handler.HandleAsync(ticketId, request, principal.GetUserId(), cancellationToken);
        if (result.IsFailure)
        {
            return ProblemDetailsFactory.FromError(result.Error!);
        }

        CommentResponse comment = result.Value!;
        return Results.Created($"/api/tickets/{ticketId}/comments/{comment.Id}", comment);
    }
}
