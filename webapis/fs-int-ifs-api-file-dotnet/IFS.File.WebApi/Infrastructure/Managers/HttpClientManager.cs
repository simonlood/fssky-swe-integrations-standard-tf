using IFS.File.WebApi.Common.Interfaces;
using IFS.File.WebApi.Common.Settings;
using Microsoft.Extensions.Options;

namespace IFS.File.WebApi.Infrastructure.Managers;

public class HttpClientManager : IHttpClientManager
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly Settings _appSettings;

    public HttpClientManager(IHttpClientFactory httpClientFactory, IOptions<Settings> appSettings)
    {
        _httpClientFactory = httpClientFactory;
        _appSettings = appSettings.Value;
    }
    public HttpClient GetHttpClient(string httpClientName)
    {
        var httpClient = _httpClientFactory.CreateClient(httpClientName);
        httpClient.DefaultRequestHeaders.Clear();
        httpClient.DefaultRequestHeaders.Add("Authorization", _appSettings.IfsBasicAuth);
        httpClient.BaseAddress = new Uri(_appSettings.IfsUri);
        return httpClient;
    }
}
