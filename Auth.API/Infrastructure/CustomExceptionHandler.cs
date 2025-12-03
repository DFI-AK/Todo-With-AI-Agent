using Microsoft.AspNetCore.Diagnostics;

namespace Auth.API.Infrastructure
{
    internal sealed class CustomExceptionHandler(IProblemDetailsService service, ILogger<CustomExceptionHandler> logger) : IExceptionHandler
    {
        private readonly IProblemDetailsService _service = service;
        private readonly ILogger<CustomExceptionHandler> _logger = logger;

        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            var (statusCode, title) = exception switch
            {
                InvalidOperationException => (StatusCodes.Status404NotFound, "Not Found"),
                ApplicationException => (StatusCodes.Status400BadRequest, "Bad request"),
                _ => (StatusCodes.Status500InternalServerError, "Internal server error")
            };

            httpContext.Response.StatusCode = statusCode;

            return await _service.TryWriteAsync(new()
            {
                HttpContext = httpContext,
                Exception = exception,
                ProblemDetails = new()
                {
                    Title = title,
                    Status = statusCode,
                    Detail = exception.Message,
                    Type = exception.GetType().Name,
                    Extensions =
                    {
                        ["request_id"] = httpContext.TraceIdentifier
                    }
                }
            });
        }
    }
}
