using NSubstitute;
using Shouldly;
using TicketTracker.Application.Abstractions;
using TicketTracker.Domain.Entities;
using TicketTracker.Domain.Enums;

namespace TicketTracker.UnitTests.Domain;

public sealed class TicketTests
{
    private static readonly Guid TeamId = Guid.NewGuid();
    private static readonly Guid UserId = Guid.NewGuid();

    [Fact]
    public void Create_forces_state_to_new()
    {
        Ticket ticket = Ticket.Create(TeamId, null, TicketType.Bug, "Login fails", "Steps to reproduce", UserId, Now());

        ticket.State.ShouldBe(TicketState.New);
    }

    [Fact]
    public void Update_with_identical_values_does_not_advance_modified()
    {
        IClock clock = Substitute.For<IClock>();
        DateTimeOffset created = new(2026, 6, 30, 10, 0, 0, TimeSpan.Zero);
        clock.UtcNow.Returns(created);
        Ticket ticket = Ticket.Create(TeamId, null, TicketType.Bug, "Title", "Body", UserId, clock.UtcNow);

        DateTimeOffset later = created.AddHours(1);
        bool changed = ticket.Update(TeamId, null, TicketType.Bug, TicketState.New, "Title", "Body", later);

        changed.ShouldBeFalse();
        ticket.ModifiedAtUtc.ShouldBe(created);
    }

    [Fact]
    public void Update_with_changed_title_advances_modified()
    {
        DateTimeOffset created = new(2026, 6, 30, 10, 0, 0, TimeSpan.Zero);
        Ticket ticket = Ticket.Create(TeamId, null, TicketType.Bug, "Title", "Body", UserId, created);

        DateTimeOffset later = created.AddHours(1);
        bool changed = ticket.Update(TeamId, null, TicketType.Bug, TicketState.New, "New title", "Body", later);

        changed.ShouldBeTrue();
        ticket.ModifiedAtUtc.ShouldBe(later);
        ticket.Title.ShouldBe("New title");
    }

    [Fact]
    public void ChangeState_to_same_state_does_not_advance_modified()
    {
        DateTimeOffset created = new(2026, 6, 30, 10, 0, 0, TimeSpan.Zero);
        Ticket ticket = Ticket.Create(TeamId, null, TicketType.Bug, "Title", "Body", UserId, created);

        bool changed = ticket.ChangeState(TicketState.New, created.AddHours(1));

        changed.ShouldBeFalse();
        ticket.ModifiedAtUtc.ShouldBe(created);
    }

    [Fact]
    public void ChangeState_to_new_state_advances_modified()
    {
        DateTimeOffset created = new(2026, 6, 30, 10, 0, 0, TimeSpan.Zero);
        Ticket ticket = Ticket.Create(TeamId, null, TicketType.Bug, "Title", "Body", UserId, created);

        DateTimeOffset later = created.AddHours(1);
        bool changed = ticket.ChangeState(TicketState.InProgress, later);

        changed.ShouldBeTrue();
        ticket.State.ShouldBe(TicketState.InProgress);
        ticket.ModifiedAtUtc.ShouldBe(later);
    }

    [Fact]
    public void IsEpicTeamConsistent_is_true_when_teams_match()
    {
        Ticket.IsEpicTeamConsistent(TeamId, TeamId).ShouldBeTrue();
    }

    [Fact]
    public void IsEpicTeamConsistent_is_false_when_teams_differ()
    {
        Ticket.IsEpicTeamConsistent(TeamId, Guid.NewGuid()).ShouldBeFalse();
    }

    [Fact]
    public void Create_with_blank_title_throws()
    {
        Should.Throw<ArgumentException>(() => Ticket.Create(TeamId, null, TicketType.Bug, "   ", "Body", UserId, Now()));
    }

    private static DateTimeOffset Now()
    {
        return new DateTimeOffset(2026, 6, 30, 12, 0, 0, TimeSpan.Zero);
    }
}
