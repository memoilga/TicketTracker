namespace TicketTracker.Domain.Entities;

public sealed class Comment
{
    private Comment()
    {
    }

    private Comment(Guid id, Guid ticketId, Guid authorUserId, string body, DateTimeOffset nowUtc)
    {
        Id = id;
        TicketId = ticketId;
        AuthorUserId = authorUserId;
        Body = body;
        CreatedAtUtc = nowUtc;
    }

    public Guid Id { get; private set; }
    public Guid TicketId { get; private set; }
    public Guid AuthorUserId { get; private set; }
    public string Body { get; private set; } = null!;
    public DateTimeOffset CreatedAtUtc { get; private set; }

    public static Comment Create(Guid ticketId, Guid authorUserId, string body, DateTimeOffset nowUtc)
    {
        string trimmed = body.Trim();
        if (string.IsNullOrWhiteSpace(trimmed))
        {
            throw new ArgumentException("Comment body must not be empty.", nameof(body));
        }

        return new Comment(Guid.NewGuid(), ticketId, authorUserId, trimmed, nowUtc);
    }
}
