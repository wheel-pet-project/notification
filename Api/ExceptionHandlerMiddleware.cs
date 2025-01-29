using Npgsql;

namespace Api;

public class ExceptionHandlerMiddleware(ILogger<ExceptionHandlerMiddleware> logger) : IMiddleware
{
    public async Task InvokeAsync(HttpContext context, RequestDelegate next)
    {
        try
        {
            await next(context);
        }
        catch (NpgsqlException ex)
        {
            logger.LogError("NpgsqlException, name: {name}, exception: {exception}", nameof(ex), ex);
        }
        catch (ArgumentException ex)
        {
            logger.LogWarning("ArgumentException, exception: {exception}", ex);
        }
        catch (Exception ex)
        {
            logger.LogCritical("Unhandled exception, name: {name}, exception: {exception}", nameof(ex), ex);
        }
        // TODO: будет ли вообще работать middleware без http запросов, если пайплайна нет???
    }
}