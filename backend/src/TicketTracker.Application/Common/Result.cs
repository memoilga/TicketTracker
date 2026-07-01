namespace TicketTracker.Application.Common;

public sealed class Result
{
    private Result(bool isSuccess, AppError? error)
    {
        IsSuccess = isSuccess;
        Error = error;
    }

    public bool IsSuccess { get; }
    public AppError? Error { get; }
    public bool IsFailure => !IsSuccess;

    public static Result Success()
    {
        return new Result(true, null);
    }

    public static Result Failure(AppError error)
    {
        return new Result(false, error);
    }
}

public sealed class Result<T>
{
    private Result(bool isSuccess, T? value, AppError? error)
    {
        IsSuccess = isSuccess;
        Value = value;
        Error = error;
    }

    public bool IsSuccess { get; }
    public T? Value { get; }
    public AppError? Error { get; }
    public bool IsFailure => !IsSuccess;

    public static Result<T> Success(T value)
    {
        return new Result<T>(true, value, null);
    }

    public static Result<T> Failure(AppError error)
    {
        return new Result<T>(false, default, error);
    }
}
