using FluentValidation;
using TicketTracker.Api.Infrastructure;
using TicketTracker.Domain.Enums;

namespace TicketTracker.Api.Features.Tickets.CreateTicket;

public sealed class CreateTicketValidator : AbstractValidator<CreateTicketRequest>
{
    public CreateTicketValidator()
    {
        RuleFor(request => request.Type)
            .Must(type => TicketTypes.TryParse(type, out _))
            .WithMessage("Type must be one of: bug, feature, fix.");
        RuleFor(request => request.Title).NotBlank("Ticket title must not be empty.");
        RuleFor(request => request.Body).NotBlank("Ticket body must not be empty.");
    }
}
