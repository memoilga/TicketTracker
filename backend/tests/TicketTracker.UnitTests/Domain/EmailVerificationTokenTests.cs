using NSubstitute;
using Shouldly;
using TicketTracker.Application.Abstractions;
using TicketTracker.Domain.Entities;

namespace TicketTracker.UnitTests.Domain;

public sealed class EmailVerificationTokenTests
{
    [Fact]
    public void Issue_sets_expiry_24_hours_after_creation()
    {
        IClock clock = Substitute.For<IClock>();
        DateTimeOffset now = new(2026, 6, 30, 9, 0, 0, TimeSpan.Zero);
        clock.UtcNow.Returns(now);

        EmailVerificationToken token = EmailVerificationToken.Issue(Guid.NewGuid(), "hash", clock.UtcNow);

        token.ExpiresAtUtc.ShouldBe(now.AddHours(24));
        token.IsConsumed.ShouldBeFalse();
    }

    [Fact]
    public void IsExpired_is_false_before_expiry()
    {
        DateTimeOffset now = new(2026, 6, 30, 9, 0, 0, TimeSpan.Zero);
        EmailVerificationToken token = EmailVerificationToken.Issue(Guid.NewGuid(), "hash", now);

        token.IsExpired(now.AddHours(23)).ShouldBeFalse();
    }

    [Fact]
    public void IsExpired_is_true_at_or_after_expiry()
    {
        DateTimeOffset now = new(2026, 6, 30, 9, 0, 0, TimeSpan.Zero);
        EmailVerificationToken token = EmailVerificationToken.Issue(Guid.NewGuid(), "hash", now);

        token.IsExpired(now.AddHours(24)).ShouldBeTrue();
    }

    [Fact]
    public void Consume_marks_token_consumed()
    {
        DateTimeOffset now = new(2026, 6, 30, 9, 0, 0, TimeSpan.Zero);
        EmailVerificationToken token = EmailVerificationToken.Issue(Guid.NewGuid(), "hash", now);

        token.Consume(now.AddMinutes(5));

        token.IsConsumed.ShouldBeTrue();
        token.ConsumedAtUtc.ShouldBe(now.AddMinutes(5));
    }

    [Fact]
    public void Consume_twice_throws()
    {
        DateTimeOffset now = new(2026, 6, 30, 9, 0, 0, TimeSpan.Zero);
        EmailVerificationToken token = EmailVerificationToken.Issue(Guid.NewGuid(), "hash", now);
        token.Consume(now.AddMinutes(5));

        Should.Throw<InvalidOperationException>(() => token.Consume(now.AddMinutes(10)));
    }
}
