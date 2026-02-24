namespace TechApp.Application.Common.Behaviours;

public record LogInfo(
    string RequestId,
    string Timestamp,
    string DurationMs,
    string CorrelationId,
    string CorrelationName,
    string Username,
    string HttpPath,
    string HttpMethod
    );
