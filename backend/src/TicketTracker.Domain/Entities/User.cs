namespace TicketTracker.Domain.Entities;

public sealed class User
{
    public const int MaxEmailLength = 320;

    private User()
    {
    }

    private User(Guid id, string email, string emailNormalized, string passwordHash, DateTimeOffset nowUtc)
    {
        Id = id;
        Email = email;
        EmailNormalized = emailNormalized;
        PasswordHash = passwordHash;
        IsEmailVerified = false;
        CreatedAtUtc = nowUtc;
        ModifiedAtUtc = nowUtc;
    }

    public Guid Id { get; private set; }
    public string Email { get; private set; } = null!;
    public string EmailNormalized { get; private set; } = null!;
    public string PasswordHash { get; private set; } = null!;
    public bool IsEmailVerified { get; private set; }
    public DateTimeOffset CreatedAtUtc { get; private set; }
    public DateTimeOffset ModifiedAtUtc { get; private set; }

    public static string NormalizeEmail(string email)
    {
        return email.Trim().ToLowerInvariant();
    }

    public static User Create(string email, string passwordHash, DateTimeOffset nowUtc)
    {
        string trimmedEmail = email.Trim();
        if (string.IsNullOrWhiteSpace(trimmedEmail))
        {
            throw new ArgumentException("Email must not be empty.", nameof(email));
        }

        if (string.IsNullOrWhiteSpace(passwordHash))
        {
            throw new ArgumentException("Password hash must not be empty.", nameof(passwordHash));
        }

        return new User(Guid.NewGuid(), trimmedEmail, NormalizeEmail(trimmedEmail), passwordHash, nowUtc);
    }

    public bool MarkEmailVerified(DateTimeOffset nowUtc)
    {
        if (IsEmailVerified)
        {
            return false;
        }

        IsEmailVerified = true;
        ModifiedAtUtc = nowUtc;
        return true;
    }
}
