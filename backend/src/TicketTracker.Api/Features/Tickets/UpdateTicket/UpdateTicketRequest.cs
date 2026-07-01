namespace TicketTracker.Api.Features.Tickets.UpdateTicket;

public sealed record UpdateTicketRequest(Guid TeamId, Guid? EpicId, string Type, string Title, string Body, string State);
