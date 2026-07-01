namespace TicketTracker.Domain.Enums;

public enum TicketState
{
    New,
    ReadyForImplementation,
    InProgress,
    ReadyForAcceptance,
    Done
}

public static class TicketStates
{
    public const string New = "new";
    public const string ReadyForImplementation = "ready_for_implementation";
    public const string InProgress = "in_progress";
    public const string ReadyForAcceptance = "ready_for_acceptance";
    public const string Done = "done";

    public static string ToCanonicalString(TicketState state)
    {
        return state switch
        {
            TicketState.New => New,
            TicketState.ReadyForImplementation => ReadyForImplementation,
            TicketState.InProgress => InProgress,
            TicketState.ReadyForAcceptance => ReadyForAcceptance,
            TicketState.Done => Done,
            _ => throw new ArgumentOutOfRangeException(nameof(state), state, null)
        };
    }

    public static bool TryParse(string? value, out TicketState state)
    {
        switch (value)
        {
            case New:
                state = TicketState.New;
                return true;
            case ReadyForImplementation:
                state = TicketState.ReadyForImplementation;
                return true;
            case InProgress:
                state = TicketState.InProgress;
                return true;
            case ReadyForAcceptance:
                state = TicketState.ReadyForAcceptance;
                return true;
            case Done:
                state = TicketState.Done;
                return true;
            default:
                state = default;
                return false;
        }
    }
}
