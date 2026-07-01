namespace TicketTracker.Application.Common;

public enum AppErrorType
{
    Validation,
    NotFound,
    Conflict,
    Unauthorized,
    Forbidden,
    Gone
}

public sealed record AppError(AppErrorType Type, string Detail, string? Code = null)
{
    public static AppError Validation(string detail)
    {
        return new AppError(AppErrorType.Validation, detail);
    }

    public static AppError NotFound(string detail)
    {
        return new AppError(AppErrorType.NotFound, detail);
    }

    public static AppError Conflict(string detail)
    {
        return new AppError(AppErrorType.Conflict, detail);
    }

    public static AppError Unauthorized(string detail)
    {
        return new AppError(AppErrorType.Unauthorized, detail);
    }

    public static AppError Forbidden(string detail, string? code = null)
    {
        return new AppError(AppErrorType.Forbidden, detail, code);
    }

    public static AppError Gone(string detail)
    {
        return new AppError(AppErrorType.Gone, detail);
    }
}
