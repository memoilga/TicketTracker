using Microsoft.EntityFrameworkCore;
using TicketTracker.Application.Abstractions;
using TicketTracker.Application.Common;
using TicketTracker.Domain.Entities;

namespace TicketTracker.Api.Features.Comments.AddComment;

public sealed class AddCommentHandler(IAppDbContext dbContext, IClock clock)
{
    public async Task<Result<CommentResponse>> HandleAsync(Guid ticketId, AddCommentRequest request, Guid userId, CancellationToken cancellationToken)
    {
        bool ticketExists = await dbContext.Tickets.AnyAsync(ticket => ticket.Id == ticketId, cancellationToken);
        if (!ticketExists)
        {
            return Result<CommentResponse>.Failure(AppError.NotFound("Ticket not found."));
        }

        User? author = await dbContext.Users.FirstOrDefaultAsync(user => user.Id == userId, cancellationToken);
        if (author is null)
        {
            return Result<CommentResponse>.Failure(AppError.Unauthorized("The current session is no longer valid."));
        }

        Comment comment = Comment.Create(ticketId, userId, request.Body, clock.UtcNow);
        dbContext.Comments.Add(comment);
        await dbContext.SaveChangesAsync(cancellationToken);

        return Result<CommentResponse>.Success(new CommentResponse(
            comment.Id,
            comment.Body,
            comment.CreatedAtUtc,
            new CommentAuthorResponse(author.Id, author.Email)));
    }
}
