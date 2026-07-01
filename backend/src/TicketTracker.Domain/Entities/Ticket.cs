using TicketTracker.Domain.Enums;

namespace TicketTracker.Domain.Entities;

public sealed class Ticket
{
    private Ticket()
    {
    }

    private Ticket(Guid id, Guid teamId, Guid? epicId, TicketType type, TicketState state, string title, string body, Guid createdByUserId, DateTimeOffset nowUtc)
    {
        Id = id;
        TeamId = teamId;
        EpicId = epicId;
        Type = type;
        State = state;
        Title = title;
        Body = body;
        CreatedByUserId = createdByUserId;
        CreatedAtUtc = nowUtc;
        ModifiedAtUtc = nowUtc;
    }

    public Guid Id { get; private set; }
    public Guid TeamId { get; private set; }
    public Guid? EpicId { get; private set; }
    public TicketType Type { get; private set; }
    public TicketState State { get; private set; }
    public string Title { get; private set; } = null!;
    public string Body { get; private set; } = null!;
    public DateTimeOffset CreatedAtUtc { get; private set; }
    public DateTimeOffset ModifiedAtUtc { get; private set; }
    public Guid CreatedByUserId { get; private set; }

    public static bool IsEpicTeamConsistent(Guid teamId, Guid epicTeamId)
    {
        return teamId == epicTeamId;
    }

    public static Ticket Create(Guid teamId, Guid? epicId, TicketType type, string title, string body, Guid createdByUserId, DateTimeOffset nowUtc)
    {
        string trimmedTitle = title.Trim();
        if (string.IsNullOrWhiteSpace(trimmedTitle))
        {
            throw new ArgumentException("Ticket title must not be empty.", nameof(title));
        }

        if (string.IsNullOrWhiteSpace(body))
        {
            throw new ArgumentException("Ticket body must not be empty.", nameof(body));
        }

        return new Ticket(Guid.NewGuid(), teamId, epicId, type, TicketState.New, trimmedTitle, body, createdByUserId, nowUtc);
    }

    public bool ChangeState(TicketState state, DateTimeOffset nowUtc)
    {
        if (State == state)
        {
            return false;
        }

        State = state;
        ModifiedAtUtc = nowUtc;
        return true;
    }

    public bool Update(Guid teamId, Guid? epicId, TicketType type, TicketState state, string title, string body, DateTimeOffset nowUtc)
    {
        string trimmedTitle = title.Trim();
        if (string.IsNullOrWhiteSpace(trimmedTitle))
        {
            throw new ArgumentException("Ticket title must not be empty.", nameof(title));
        }

        if (string.IsNullOrWhiteSpace(body))
        {
            throw new ArgumentException("Ticket body must not be empty.", nameof(body));
        }

        bool changed = TeamId != teamId
            || EpicId != epicId
            || Type != type
            || State != state
            || !string.Equals(trimmedTitle, Title, StringComparison.Ordinal)
            || !string.Equals(body, Body, StringComparison.Ordinal);

        if (!changed)
        {
            return false;
        }

        TeamId = teamId;
        EpicId = epicId;
        Type = type;
        State = state;
        Title = trimmedTitle;
        Body = body;
        ModifiedAtUtc = nowUtc;
        return true;
    }
}
