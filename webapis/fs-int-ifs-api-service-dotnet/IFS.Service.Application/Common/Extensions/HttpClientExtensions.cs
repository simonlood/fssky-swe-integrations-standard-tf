using System.Text;

namespace IFS.Service.Application.Common.Extensions;

public static class HttpClientExtensions
{
    /// <summary>
    /// Sends an HTTP request  with custom headers using the specified HttpClient instance.
    /// </summary>
    /// <param name="httpClient">The HttpClient instance used to send the request.</param>
    /// <param name="method">The HTTP method (GET, POST, PUT, DELETE, etc.)</param>
    /// <param name="requestUri">The URI of the resource to which the request will be sent.</param>
    /// <param name="content">The content of the request body, if applicable.</param>
    /// <param name="headers">A dictionary containing custom headers to be included in the request.</param>
    /// <returns>A task that returns an HttpResponseMessage.</returns>
    public static async Task<HttpResponseMessage> SendAsyncWithHeaders(
        this HttpClient httpClient,
        HttpMethod method,
        string requestUri,
        string content,
        Dictionary<string, string> headers)
    {
        using var request = new HttpRequestMessage(method, new Uri(requestUri, UriKind.Relative));
        foreach (var header in headers)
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
