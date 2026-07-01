using Shouldly;
using TicketTracker.Api.Features.Tickets.CreateTicket;
using TicketTracker.Domain.Enums;

namespace TicketTracker.UnitTests.Validators;

public sealed class CreateTicketValidatorTests
{
    private readonly CreateTicketValidator _validator = new();

    [Fact]
    public void Accepts_valid_request()
    {
        CreateTicketRequest request = new(TicketTypes.Bug, null, "Title", "Body");

        _validator.Validate(request).IsValid.ShouldBeTrue();
    }

    [Fact]
    public void Rejects_unknown_type()
    {
        CreateTicketRequest request = new("task", null, "Title", "Body");

        _validator.Validate(request).IsValid.ShouldBeFalse();
    }

    [Fact]
    public void Rejects_blank_title()
    {
        CreateTicketRequest request = new(TicketTypes.Feature, null, "  ", "Body");

        _validator.Validate(request).IsValid.ShouldBeFalse();
    }

    [Fact]
    public void Rejects_blank_body()
    {
        CreateTicketRequest request = new(TicketTypes.Feature, null, "Title", "");

        _validator.Validate(request).IsValid.ShouldBeFalse();
    }
}
