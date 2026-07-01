using Microsoft.EntityFrameworkCore;
using TicketTracker.Application.Abstractions;
using TicketTracker.Application.Common;

namespace TicketTracker.Api.Features.Comments.ListComments;

public sealed class ListCommentsHandler(IAppDbContext dbContext)
{
    public async Task<Result<List<CommentResponse>>> HandleAsync(Guid ticketId, CancellationToken cancellationToken)
    {
        bool ticketExists = await dbContext.Tickets.AnyAsync(ticket => ticket.Id == ticketId, cancellationToken);
        if (!ticketExists)
        {
            return Result<List<CommentResponse>>.Failure(AppError.NotFound("Ticket not found."));
        }

        List<CommentResponse> comments = await dbContext.Comments
            .Where(comment => comment.TicketId == ticketId)
            .OrderBy(comment => comment.CreatedAtUtc)
            .Join(
                dbContext.Users,
                comment => comment.AuthorUserId,
                user => user.Id,
                (comment, user) => new CommentResponse(
                    comment.Id,
                    comment.Body,
                    comment.CreatedAtUtc,
                    new CommentAuthorResponse(user.Id, user.Email)))
            .ToListAsync(cancellationToken);

        return Result<List<CommentResponse>>.Success(comments);
    }
}
