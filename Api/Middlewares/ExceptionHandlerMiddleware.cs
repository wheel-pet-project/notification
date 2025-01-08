using Core.Exceptions;
using Npgsql;

namespace Api.Middlewares;

public class ExceptionHandlerMiddleware(ILogger<ExceptionHandlerMiddleware> logger) : IMiddleware
{
    public async Task InvokeAsync(HttpContext context, RequestDelegate next)
    {
        try
        {
            await next(context);
        }
        catch (DomainException ex)
        {
            logger.LogCritical(
                "DomainException, name: {name}, description: {description}, inner exception: {@innerException}",
                nameof(ex), ex.Description, ex.InnerException);
        }
        catch (NpgsqlException ex)
        {
            logger.LogError("NpgsqlException, name: {name}, exception: {exception}", nameof(ex), ex);
        }
        catch (Exception ex)
        {
            logger.LogCritical("Unhandled exception, name: {name}, exception: {exception}", nameof(ex), ex);
        }
    }
}