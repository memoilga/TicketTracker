using Shouldly;
using TicketTracker.Api.Features.Teams.CreateTeam;

namespace TicketTracker.UnitTests.Validators;

public sealed class CreateTeamValidatorTests
{
    private readonly CreateTeamValidator _validator = new();

    [Fact]
    public void Accepts_non_empty_name()
    {
        bool isValid = _validator.Validate(new CreateTeamRequest("Platform")).IsValid;

        isValid.ShouldBeTrue();
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Rejects_blank_name(string name)
    {
        bool isValid = _validator.Validate(new CreateTeamRequest(name)).IsValid;

        isValid.ShouldBeFalse();
    }
}
