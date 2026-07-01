using FluentValidation;
using TicketTracker.Api.Infrastructure;

namespace TicketTracker.Api.Features.Comments.AddComment;

public sealed class AddCommentValidator : AbstractValidator<AddCommentRequest>
{
    public AddCommentValidator()
    {
        RuleFor(request => request.Body).NotBlank("Comment body must not be empty.");
    }
}
