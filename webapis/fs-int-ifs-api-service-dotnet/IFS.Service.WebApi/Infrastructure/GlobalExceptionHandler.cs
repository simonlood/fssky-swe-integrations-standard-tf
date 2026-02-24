using IFS.Service.Domain.IFSCustom;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace IFS.Service.WebApi.Infrastructure;

public class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
{
    private readonly ILogger<GlobalExceptionHandler> _logger = logger;
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext, 
        Exception exception,
        CancellationToken cancellationToken)
    {

        _logger.LogError(exception, "Unhandled exception occurred while processing request {Message} {Method} {Path} {DateTime}",
          exception.Message, httpContext.Request.Method, httpContext.Request.Path, DateTime.UtcNow.ToString());

        IFSDBErrorMessage? ifsError = new();

        if (httpContext.Response is not null
            && httpContext.Response.Body is not null)
        {
            var errorMsg = await new StreamReader(httpContext.Response.Body)
                .ReadToEndAsync(cancellationToken);

            ifsError = JsonSerializer.Deserialize<IFSDBErrorMessage>(errorMsg);
        }

        var problemDetails = new ProblemDetails
        {
            Status = StatusCodes.Status500InternalServerError,
            Title = "Unhandled Server Error",
            Type = "https://datatracker.ietf.org/doc/html/rfc7231#section-6.6.1",
            Detail = $"An error occurred while processing your request: {exception.Message}",
            Instance = httpContext.Request.Path,
            Extensions = new Dictionary<string, object?>
            {
                { "TraceId", httpContext.TraceIdentifier },
                { "ExceptionType", exception.GetType().Name },
                { "HttpMethod", httpContext.Request.Method },
                { "RequestPath", httpContext.Request.Path },
                { "QueryString", httpContext.Request.QueryString.ToString() },
                { "IFS-DB-Custom-Error", ifsError }
            }
        };

        if (httpContext.Response is not null)
        {
            httpContext.Response.StatusCode = StatusCodes.Status500InternalServerError;
            await httpContext.Response.WriteAsJsonAsync(problemDetails, cancellationToken);
        }

        return true;
    }
}
