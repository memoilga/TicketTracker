namespace TicketTracker.Api.Features.Comments;

public sealed record CommentResponse(Guid Id, string Body, DateTimeOffset CreatedAtUtc, CommentAuthorResponse Author);

public sealed record CommentAuthorResponse(Guid Id, string Email);
