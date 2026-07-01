namespace TicketTracker.Api.Features.Tickets.CreateTicket;

public sealed record CreateTicketRequest(string Type, Guid? EpicId, string Title, string Body);
