
using Restaurants.Domain.Exceptions;

namespace Restaurants.API.Middlewares;

public class ErrorHandlingMiddleware(ILogger<ErrorHandlingMiddleware> logger) : IMiddleware
{
    public async Task InvokeAsync(HttpContext context, RequestDelegate next)
    {

        try
        {
            await next.Invoke(context);
        }
        catch (NotFoundException notfound)
        {
            context.Response.StatusCode = 404;
            context.Response.ContentType = "application/json";
            var response = new
            {
                Message = notfound.Message
            };
            await context.Response.WriteAsJsonAsync(response);
            logger.LogWarning("Resource not found: {Message}", notfound.Message);

        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An unhandled exception has occurred while processing the request.");
            context.Response.StatusCode = 500;
            context.Response.ContentType = "application/json";
            var response = new
            {
                Message = "An unexpected error occurred. Please try again later."
            };
            await context.Response.WriteAsJsonAsync(response);
        }

    }
}
