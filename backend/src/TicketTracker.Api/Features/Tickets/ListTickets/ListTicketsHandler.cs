using Microsoft.EntityFrameworkCore;
using TicketTracker.Application.Abstractions;
using TicketTracker.Application.Common;
using TicketTracker.Domain.Entities;
using TicketTracker.Domain.Enums;

namespace TicketTracker.Api.Features.Tickets.ListTickets;

public sealed class ListTicketsHandler(IAppDbContext dbContext)
{
    public async Task<Result<List<TicketResponse>>> HandleAsync(Guid teamId, string? type, Guid? epicId, string? search, CancellationToken cancellationToken)
    {
        bool teamExists = await dbContext.Teams.AnyAsync(team => team.Id == teamId, cancellationToken);
        if (!teamExists)
        {
            return Result<List<TicketResponse>>.Failure(AppError.NotFound("Team not found."));
        }

        IQueryable<Ticket> query = dbContext.Tickets.Where(ticket => ticket.TeamId == teamId);

        if (!string.IsNullOrWhiteSpace(type) && TicketTypes.TryParse(type, out TicketType parsedType))
        {
            query = query.Where(ticket => ticket.Type == parsedType);
        }

        if (epicId is Guid epicFilter)
        {
            query = query.Where(ticket => ticket.EpicId == epicFilter);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            string pattern = $"%{search.Trim()}%";
            query = query.Where(ticket => EF.Functions.ILike(ticket.Title, pattern));
        }

        List<TicketRow> rows = await query
            .OrderByDescending(ticket => ticket.ModifiedAtUtc)
            .Join(dbContext.Users, ticket => ticket.CreatedByUserId, user => user.Id, (ticket, user) => new TicketRow(ticket, user.Email))
            .ToListAsync(cancellationToken);

        List<TicketResponse> tickets = rows
            .Select(row => TicketMapper.ToResponse(row.Ticket, row.CreatorEmail))
            .ToList();

        return Result<List<TicketResponse>>.Success(tickets);
    }

    private sealed record TicketRow(Ticket Ticket, string CreatorEmail);
}
