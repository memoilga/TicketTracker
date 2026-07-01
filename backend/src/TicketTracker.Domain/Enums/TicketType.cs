namespace TicketTracker.Domain.Enums;

public enum TicketType
{
    Bug,
    Feature,
    Fix
}

public static class TicketTypes
{
    public const string Bug = "bug";
    public const string Feature = "feature";
    public const string Fix = "fix";

    public static string ToCanonicalString(TicketType type)
    {
        return type switch
        {
            TicketType.Bug => Bug,
            TicketType.Feature => Feature,
            TicketType.Fix => Fix,
            _ => throw new ArgumentOutOfRangeException(nameof(type), type, null)
        };
    }

    public static bool TryParse(string? value, out TicketType type)
    {
        switch (value)
        {
            case Bug:
                type = TicketType.Bug;
                return true;
            case Feature:
                type = TicketType.Feature;
                return true;
            case Fix:
                type = TicketType.Fix;
                return true;
            default:
                type = default;
                return false;
        }
    }
}
