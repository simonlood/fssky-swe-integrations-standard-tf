using System.Text;

namespace TechApp.Application.Common.Extensions;

public static class HttpClientExtensions
{
    public static async Task<HttpResponseMessage> SendAsyncWithHeaders(
        this HttpClient httpClient,
        HttpMethod method,
        string requestUri,
        string content,
        Dictionary<string, string> headers
        )
    {
        using var request = new HttpRequestMessage(method, new Uri(requestUri, UriKind.Relative));

        foreach (var header in headers )
        {
            request.Headers.Add(header.Key, header.Value);
        }

        if (!string.IsNullOrEmpty(content))
        {
            request.Content = new StringContent(content, Encoding.UTF8, "application/json");
        }

        return await httpClient.SendAsync(request);
    }
}
