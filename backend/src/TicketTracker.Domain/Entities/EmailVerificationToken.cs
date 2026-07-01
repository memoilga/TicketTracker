namespace TicketTracker.Domain.Entities;

public sealed class EmailVerificationToken
{
    public static readonly TimeSpan Lifetime = TimeSpan.FromHours(24);

    private EmailVerificationToken()
    {
    }

    private EmailVerificationToken(Guid id, Guid userId, string tokenHash, DateTimeOffset nowUtc)
    {
        Id = id;
        UserId = userId;
        TokenHash = tokenHash;
        CreatedAtUtc = nowUtc;
        ExpiresAtUtc = nowUtc.Add(Lifetime);
        ConsumedAtUtc = null;
    }

    public Guid Id { get; private set; }
    public Guid UserId { get; private set; }
    public string TokenHash { get; private set; } = null!;
    public DateTimeOffset ExpiresAtUtc { get; private set; }
    public DateTimeOffset CreatedAtUtc { get; private set; }
    public DateTimeOffset? ConsumedAtUtc { get; private set; }

    public bool IsConsumed => ConsumedAtUtc is not null;

    public static EmailVerificationToken Issue(Guid userId, string tokenHash, DateTimeOffset nowUtc)
    {
        if (string.IsNullOrWhiteSpace(tokenHash))
        {
            throw new ArgumentException("Token hash must not be empty.", nameof(tokenHash));
        }

        return new EmailVerificationToken(Guid.NewGuid(), userId, tokenHash, nowUtc);
    }

    public bool IsExpired(DateTimeOffset nowUtc)
    {
        return nowUtc >= ExpiresAtUtc;
    }

    public void Consume(DateTimeOffset nowUtc)
    {
        if (IsConsumed)
        {
            throw new InvalidOperationException("Token has already been consumed.");
        }

        ConsumedAtUtc = nowUtc;
    }
}
