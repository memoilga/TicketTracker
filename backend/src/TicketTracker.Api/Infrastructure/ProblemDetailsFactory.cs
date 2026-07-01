using TicketTracker.Application.Common;

namespace TicketTracker.Api.Infrastructure;

public static class ProblemDetailsFactory
{
    public static IResult FromError(AppError error)
    {
        int statusCode = MapStatusCode(error.Type);
        IDictionary<string, object?>? extensions = null;
        if (error.Code is not null)
        {
            extensions = new Dictionary<string, object?>
            {
                ["code"] = error.Code
            };
        }

        return Results.Problem(detail: error.Detail, statusCode: statusCode, extensions: extensions);
    }

    private static int MapStatusCode(AppErrorType type)
    {
        return type switch
        {
            AppErrorType.Validation => StatusCodes.Status400BadRequest,
            AppErrorType.NotFound => StatusCodes.Status404NotFound,
            AppErrorType.Conflict => StatusCodes.Status409Conflict,
            AppErrorType.Unauthorized => StatusCodes.Status401Unauthorized,
            AppErrorType.Forbidden => StatusCodes.Status403Forbidden,
            AppErrorType.Gone => StatusCodes.Status410Gone,
            _ => StatusCodes.Status500InternalServerError
        };
    }
}
