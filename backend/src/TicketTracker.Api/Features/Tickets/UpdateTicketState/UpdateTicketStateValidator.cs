using FluentValidation;
using TicketTracker.Domain.Enums;

namespace TicketTracker.Api.Features.Tickets.UpdateTicketState;

public sealed class UpdateTicketStateValidator : AbstractValidator<UpdateTicketStateRequest>
{
    public UpdateTicketStateValidator()
    {
        RuleFor(request => request.State)
            .Must(state => TicketStates.TryParse(state, out _))
            .WithMessage("State must be one of: new, ready_for_implementation, in_progress, ready_for_acceptance, done.");
    }
}
