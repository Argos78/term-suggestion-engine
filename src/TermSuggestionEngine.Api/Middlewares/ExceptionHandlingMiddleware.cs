namespace TechnicalTest.TermSuggestionEngine.Api.Middlewares;

public class ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
{
    private const string UnexpectedErrorMessage = "An unexpected error occurred.";

    public async Task Invoke(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (DistanceCalculationException ex)
        {
            logger.LogError(ex, LogMessages.DistanceCalculationFailed);
            await WriteError(context, 422, ApiErrors.DistanceCalculationError, ex.Message);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, LogMessages.UnhandledException);
            await WriteError(context, 500, ApiErrors.InternalError, UnexpectedErrorMessage);
        }
    }

    private static async Task WriteError(HttpContext context, int statusCode, string error, string message)
    {
        context.Response.StatusCode = statusCode;
        context.Response.ContentType = "application/json";

        var response = new ErrorResponse
        {
            Error = error,
            Message = message
        };

        await context.Response.WriteAsJsonAsync(response);
    }
}
