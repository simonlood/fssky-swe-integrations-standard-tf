using TechApp.Application.Common.Extensions;
using TechApp.Application.Common.Interfaces;
using TechApp.Domain.Abstractions;
using TechApp.Domain.Models;

namespace TechApp.Infrastructure.Repositories;

public class ResourceGroupsHandlingRepository : IResourceGroupsHandlingRepository
{
    private readonly HttpClient _httpClient;
    private const string ResourceGroupsHandling = "ResourceGroupsHandling.svc";

    public ResourceGroupsHandlingRepository(IHttpClientFactory httpClientFactory)
    {
        _httpClient = httpClientFactory.CreateClient("IfsClient");
    }

    public async Task<Result<List<ResourceGroupModel>>> GetResourceGroup(string? filter)
    {
        var requestUri = $"{ResourceGroupsHandling}/ResourceSet{filter}";
        var response = await _httpClient.GetAsync(requestUri);

        return await response.HandleResponseDefaultOrFailure<List<ResourceGroupModel>>("GetResourceGroup");
    }
}
