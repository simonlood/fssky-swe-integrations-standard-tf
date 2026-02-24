namespace TechApp.Application.Common.Helpers;

public static class QueryHelper
{
    public static string Build(params(string Key, string? Value)[] queryParams)
    {
        var combinedQueryParams = string
            .Join("&", queryParams
            .Where(kvp => kvp.Value is not null)
            .Select(kvp => $"${kvp.Key}={Uri.EscapeDataString(kvp.Value!)}"));

        return combinedQueryParams != ""
            ? "?" + combinedQueryParams
            : combinedQueryParams;
    }
}
