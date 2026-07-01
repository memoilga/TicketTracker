using FluentValidation;
using TicketTracker.Api.Infrastructure;

namespace TicketTracker.Api.Features.Epics.CreateEpic;

public sealed class CreateEpicValidator : AbstractValidator<CreateEpicRequest>
{
    public CreateEpicValidator()
    {
        RuleFor(request => request.Title).NotBlank("Epic title must not be empty.");
    }
}
