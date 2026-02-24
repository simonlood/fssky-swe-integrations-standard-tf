using IFS.Service.Domain.Abstractions;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace IFS.Service.Application.Common.Middleware;

public record LogInfo(
      string RequestId,                // guid string formatted
      string Timestamp,                // (Rfc3339)
      string DurationMs,               // duration milliseconds

      // -- Correlations 
      string LogicAppWorkflowRunId,    // Logic App Workflow RunId
      string CorrelationName,          // caller service-name
      string Username,                 // caller username (integration-user)

      // -- http request attributes.
      string HttpPath,
      string HttpMethod);


public class LoggingBehaviour<TRequest, TResponse>
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    private readonly ILogger<LoggingBehaviour<TRequest, TResponse>> _logger;
    private readonly IHttpContextAccessor _httpCtxAccessor;

    public LoggingBehaviour(
        ILogger<LoggingBehaviour<TRequest, TResponse>> logger,
         IHttpContextAccessor httpCtxAccessor)
    {
        _logger = logger;
        _httpCtxAccessor = httpCtxAccessor;
    }

    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {

        // -- Time
        DateTime startTime = DateTime.UtcNow;
        long duration = 0L;
        string? timeStamp = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, TimeZoneInfo.FindSystemTimeZoneById("W. Europe Standard Time"))
            .ToString("yyyy-MM-ddTHH:mm:ss");

        // -- HttpContext
        HttpContext? httpCtx = _httpCtxAccessor.HttpContext;
        string? requestId = Guid.NewGuid().ToString();
        string? cid = httpCtx?.Request.Headers["CorrelationId"].ToString() ?? "Not found.";
        string? cname = httpCtx?.Request.Headers["CorrelationName"].ToString() ?? "Not found.";
        string? user = httpCtx?.Request.Headers["Username"].ToString() ?? "Not found.";
        string? method = httpCtx?.Request.Method ?? "Not found.";
        string? path = httpCtx?.Request.Path ?? "Not found.";

        var response = await next();

        duration = (DateTime.UtcNow - startTime).Milliseconds;

        LogInfo reqLog = new(
            requestId,
            timeStamp,
            duration.ToString(),
            cid,
            cname,
            user,
            method,
            path);


        if (typeof(TResponse).IsGenericType &&
           typeof(TResponse).GetGenericTypeDefinition() == typeof(Result<>))
        {
            dynamic dynamicResponse = response;
        
            if (dynamicResponse.IsFailure)
            {
                Error error = dynamicResponse.Error;
                _logger.LogError("Request log line: {}. Error: {}", reqLog, error);
            }
        }

        _logger.LogInformation("Request log line: {}", reqLog);

        return response;
    }
}
