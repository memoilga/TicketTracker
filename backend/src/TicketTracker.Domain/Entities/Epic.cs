namespace TicketTracker.Domain.Entities;

public sealed class Epic
{
    private Epic()
    {
    }

    private Epic(Guid id, Guid teamId, string title, string? description, DateTimeOffset nowUtc)
    {
        Id = id;
        TeamId = teamId;
        Title = title;
        Description = description;
        CreatedAtUtc = nowUtc;
        ModifiedAtUtc = nowUtc;
    }

    public Guid Id { get; private set; }
    public Guid TeamId { get; private set; }
    public string Title { get; private set; } = null!;
    public string? Description { get; private set; }
    public DateTimeOffset CreatedAtUtc { get; private set; }
    public DateTimeOffset ModifiedAtUtc { get; private set; }

    public static Epic Create(Guid teamId, string title, string? description, DateTimeOffset nowUtc)
    {
        string trimmedTitle = title.Trim();
        if (string.IsNullOrWhiteSpace(trimmedTitle))
        {
            throw new ArgumentException("Epic title must not be empty.", nameof(title));
        }

        return new Epic(Guid.NewGuid(), teamId, trimmedTitle, NormalizeDescription(description), nowUtc);
    }

    public bool Update(string title, string? description, DateTimeOffset nowUtc)
    {
        string trimmedTitle = title.Trim();
        if (string.IsNullOrWhiteSpace(trimmedTitle))
        {
            throw new ArgumentException("Epic title must not be empty.", nameof(title));
        }

        string? normalizedDescription = NormalizeDescription(description);
        bool changed = !string.Equals(trimmedTitle, Title, StringComparison.Ordinal)
            || !string.Equals(normalizedDescription, Description, StringComparison.Ordinal);

        if (!changed)
        {
            return false;
        }

        Title = trimmedTitle;
        Description = normalizedDescription;
        ModifiedAtUtc = nowUtc;
        return true;
    }

    private static string? NormalizeDescription(string? description)
    {
        if (description is null)
        {
            return null;
        }

        string trimmed = description.Trim();
        return trimmed.Length == 0 ? null : trimmed;
    }
}
