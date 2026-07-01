namespace TicketTracker.Application.Abstractions;

public interface IClock
{
    DateTimeOffset UtcNow { get; }
}
