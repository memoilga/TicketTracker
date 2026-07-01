namespace TicketTracker.Api.Features.Teams;

public sealed record TeamResponse(
    Guid Id,
    string Name,
    int TicketCount,
    int EpicCount,
    DateTimeOffset CreatedAtUtc,
    DateTimeOffset ModifiedAtUtc);
