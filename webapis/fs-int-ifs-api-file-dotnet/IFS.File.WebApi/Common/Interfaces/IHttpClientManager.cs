namespace IFS.File.WebApi.Common.Interfaces;

public interface IHttpClientManager
{
    HttpClient GetHttpClient(string httpClientName);
}
