namespace IFS.Supplier.WebApi.Infrastructure.Managers.Interfaces;

public interface IHttpClientManager
{
    HttpClient GetHttpClient(string httpClientName);
}