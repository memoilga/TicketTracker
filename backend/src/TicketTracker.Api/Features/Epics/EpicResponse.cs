namespace TicketTracker.Api.Features.Epics;

public sealed record EpicResponse(
    Guid Id,
    Guid TeamId,
    string Title,
    string? Description,
    int TicketCount,
    DateTimeOffset CreatedAtUtc,
    DateTimeOffset ModifiedAtUtc);
