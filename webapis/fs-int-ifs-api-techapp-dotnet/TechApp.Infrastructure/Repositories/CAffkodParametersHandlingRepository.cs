using TechApp.Application.Common.Extensions;
using TechApp.Application.Common.Interfaces;
using TechApp.Domain.Abstractions;
using TechApp.Domain.Models;

namespace TechApp.Infrastructure.Repositories;

public class CAffkodParametersHandlingRepository : ICAffkodParametersHandlingRepository
{
    private readonly HttpClient _httpClient;
    private const string CAffkodParametersHandling = "CAffkodParametersHandling.svc";

    public CAffkodParametersHandlingRepository(IHttpClientFactory httpClientFactory)
    {
        _httpClient = httpClientFactory.CreateClient("IfsClient");
    }
    public async Task<Result<List<CAffkodParameterModel>>> GetCAffkodParameter(string? filter)
    {
        var requestUri = $"{CAffkodParametersHandling}/CAffkodParameterSet{filter}";
        var response = await _httpClient.GetAsync(requestUri);

        return await response.HandleResponseDefaultOrFailure<List<CAffkodParameterModel>>("GetCAffkodParameter");
    }
}
