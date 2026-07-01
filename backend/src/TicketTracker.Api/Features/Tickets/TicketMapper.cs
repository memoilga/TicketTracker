using TicketTracker.Domain.Entities;
using TicketTracker.Domain.Enums;

namespace TicketTracker.Api.Features.Tickets;

public static class TicketMapper
{
    public static TicketResponse ToResponse(Ticket ticket, string creatorEmail)
    {
        return new TicketResponse(
            ticket.Id,
            ticket.TeamId,
            ticket.EpicId,
            TicketTypes.ToCanonicalString(ticket.Type),
            TicketStates.ToCanonicalString(ticket.State),
            ticket.Title,
            ticket.Body,
            ticket.CreatedAtUtc,
            ticket.ModifiedAtUtc,
            new TicketCreatorResponse(ticket.CreatedByUserId, creatorEmail));
    }
}
