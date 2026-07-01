using FluentValidation;
using TicketTracker.Api.Infrastructure;
using TicketTracker.Domain.Enums;

namespace TicketTracker.Api.Features.Tickets.UpdateTicket;

public sealed class UpdateTicketValidator : AbstractValidator<UpdateTicketRequest>
{
    public UpdateTicketValidator()
    {
        RuleFor(request => request.Type)
            .Must(type => TicketTypes.TryParse(type, out _))
            .WithMessage("Type must be one of: bug, feature, fix.");
        RuleFor(request => request.State)
            .Must(state => TicketStates.TryParse(state, out _))
            .WithMessage("State must be one of: new, ready_for_implementation, in_progress, ready_for_acceptance, done.");
        RuleFor(request => request.Title).NotBlank("Ticket title must not be empty.");
        RuleFor(request => request.Body).NotBlank("Ticket body must not be empty.");
    }
}
