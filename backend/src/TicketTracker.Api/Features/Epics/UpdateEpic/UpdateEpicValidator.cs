using FluentValidation;
using TicketTracker.Api.Infrastructure;

namespace TicketTracker.Api.Features.Epics.UpdateEpic;

public sealed class UpdateEpicValidator : AbstractValidator<UpdateEpicRequest>
{
    public UpdateEpicValidator()
    {
        RuleFor(request => request.Title).NotBlank("Epic title must not be empty.");
    }
}
