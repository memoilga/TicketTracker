namespace TicketTracker.Api.Features.Tickets;

public sealed record TicketResponse(
    Guid Id,
    Guid TeamId,
    Guid? EpicId,
    string Type,
    string State,
    string Title,
    string Body,
    DateTimeOffset CreatedAtUtc,
    DateTimeOffset ModifiedAtUtc,
    TicketCreatorResponse CreatedBy);

public sealed record TicketCreatorResponse(Guid Id, string Email);
