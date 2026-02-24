using System.Net.Http;
using TechApp.Application.Common.Extensions;
using TechApp.Application.Common.Interfaces;
using TechApp.Domain.Abstractions;
using TechApp.Domain.Models;

namespace TechApp.Infrastructure.Repositories;

public class ServiceContractHandlingRepository : IServiceContractHandlingRepository
{
    private readonly HttpClient _httpClient;
    private const string ServiceContractHandling = "ServiceContractHandling.svc";

    public ServiceContractHandlingRepository(IHttpClientFactory httpClientFactory)
    {
        _httpClient = httpClientFactory.CreateClient("IfsClient");
    }

    public async Task<Result<List<CSCAffkodModel>>> GetCSCAffkod(string? filter)
    {
        var requestUri = $"{ServiceContractHandling}/Reference_CScAffkod{filter}";
        var response = await _httpClient.GetAsync(requestUri);

        return await response.HandleResponseDefaultOrFailure<List<CSCAffkodModel>>("GetCSCAffkod");
    }
}
