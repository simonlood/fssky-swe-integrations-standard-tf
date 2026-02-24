using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using TechApp.Domain.Abstractions;

namespace TechApp.Application.Common.Behaviours;

public class LoggingBehaviour<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse> where TRequest : IRequest
{
    private readonly ILogger<LoggingBehaviour<TRequest, TResponse>> _logger;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public LoggingBehaviour(ILogger<LoggingBehaviour<TRequest, TResponse>> logger, HttpContextAccessor httpContextAccessor)
    {
        _logger = logger;
        _httpContextAccessor = httpContextAccessor;
    }

    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        var startTime = DateTime.UtcNow;
        var durationMs = 0L;
        string? timestamp = TimeZoneInfo.ConvertTimeToUtc(
            startTime, 
            TimeZoneInfo.FindSystemTimeZoneById("W. Europe Standard Time"))
                .ToString("yyyy-MM-ddTHH:mm:ss");

        var httpContext = _httpContextAccessor.HttpContext;
        var requestId = Guid.NewGuid().ToString();
        var correlationId = httpContext?.Request.Headers["CorrelationId"].ToString() ?? "Not found.";
        var correlationName = httpContext?.Request.Headers["CorrelationName"].ToString() ?? "Not found.";
        var username = httpContext?.Request.Headers["Username"].ToString() ?? "Not found.";
        var httpPath = httpContext?.Request.Headers["HttpPath"].ToString() ?? "Not found.";
        var httpMethod = httpContext?.Request.Headers["HttpMethod"].ToString() ?? "Not found.";

        var response = await next();

        durationMs = (DateTime.UtcNow - startTime).Milliseconds;

        var requestLog = new LogInfo(
            requestId,
            timestamp,
            durationMs.ToString(),
            correlationId,
            correlationName,
            username,
            httpPath,
            httpMethod
            );

        if (typeof(TResponse).IsGenericType && typeof(TResponse).GetGenericTypeDefinition() == typeof(Result<>))
        {
            dynamic dynamicResponse = response;

            if (dynamicResponse.IsFailure)
            {
                var error = dynamicResponse.Error;
                _logger.LogError($"Request log line: {requestLog}. Error: {error}");
            }

            _logger.LogInformation($"Request log line: {requestLog}");
        }

        return response;
    }
}
