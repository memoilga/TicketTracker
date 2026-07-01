namespace TicketTracker.Domain.Entities;

public sealed class Team
{
    private Team()
    {
    }

    private Team(Guid id, string name, string nameNormalized, DateTimeOffset nowUtc)
    {
        Id = id;
        Name = name;
        NameNormalized = nameNormalized;
        CreatedAtUtc = nowUtc;
        ModifiedAtUtc = nowUtc;
    }

    public Guid Id { get; private set; }
    public string Name { get; private set; } = null!;
    public string NameNormalized { get; private set; } = null!;
    public DateTimeOffset CreatedAtUtc { get; private set; }
    public DateTimeOffset ModifiedAtUtc { get; private set; }

    public static string NormalizeName(string name)
    {
        return name.Trim().ToLowerInvariant();
    }

    public static Team Create(string name, DateTimeOffset nowUtc)
    {
        string trimmed = name.Trim();
        if (string.IsNullOrWhiteSpace(trimmed))
        {
            throw new ArgumentException("Team name must not be empty.", nameof(name));
        }

        return new Team(Guid.NewGuid(), trimmed, NormalizeName(trimmed), nowUtc);
    }

    public bool Rename(string name, DateTimeOffset nowUtc)
    {
        string trimmed = name.Trim();
        if (string.IsNullOrWhiteSpace(trimmed))
        {
            throw new ArgumentException("Team name must not be empty.", nameof(name));
        }

        if (string.Equals(trimmed, Name, StringComparison.Ordinal))
        {
            return false;
        }

        Name = trimmed;
        NameNormalized = NormalizeName(trimmed);
        ModifiedAtUtc = nowUtc;
        return true;
    }
}
