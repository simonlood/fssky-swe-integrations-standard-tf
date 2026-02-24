namespace IFS.Service.Application.Common.Helpers;

public static class QueryHelper
{
    /// <summary>
    /// Constructs an encoded query string from the provided tuple key-value pairs.
    /// </summary>
    /// <param name="queryParams">The tuple key-value pairs to be included in the query string.</param>
    /// <returns>A query string constructed from the provided key-value pairs. That can be used to query the httpclient</returns>
    public static string Build(params(string Key, string? Value)[] queryParams)
    {
        var combinedQueryParams = string
            .Join("&",queryParams
            .Where(kvp => kvp.Value is not null)
            .Select(kvp => $"${kvp.Key}={EscapeString(kvp.Value!)}"));

        return combinedQueryParams != "" 
            ? "?" + combinedQueryParams 
            : combinedQueryParams;
    }

    private static string EscapeString(string input)
    {
        return Uri.EscapeDataString(input);
    }
}

