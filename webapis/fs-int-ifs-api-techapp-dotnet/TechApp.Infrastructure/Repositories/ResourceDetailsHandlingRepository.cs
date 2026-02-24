using TechApp.Application.Common.Extensions;
using TechApp.Application.Common.Interfaces;
using TechApp.Domain.Abstractions;
using TechApp.Domain.Models;

namespace TechApp.Infrastructure.Repositories;

public class ResourceDetailsHandlingRepository : IResourceDetailsHandlingRespository
{
    private readonly HttpClient _httpClient;
    private const string ResourceDetailsHandling = "ResourceDetailsHandling.svc";

    public ResourceDetailsHandlingRepository(IHttpClientFactory httpClientFactory)
    {
        _httpClient = httpClientFactory.CreateClient("IfsClient");
    }

    public async Task<Result<ResourcePersonModel>> GetResourcePersonByKey(string personId)
    {
        var requestUri = $"{ResourceDetailsHandling}/Reference_ResourcePersonLov(PersonId='{personId}')";
        var response = await _httpClient.GetAsync(requestUri);

        return await response.HandleResponseDefaultOrFailure<ResourcePersonModel>("GetResourcePersonByKey");
    }

    public async Task<Result<ResourceModel>> GetResourceByKey(int resourceSeq)
    {
        var requestUri = $"{ResourceDetailsHandling}/ResourceSet(ResourceSeq={resourceSeq})/ResourceIdRef";
        var response = await _httpClient.GetAsync(requestUri);

        return await response.HandleResponseDefaultOrFailure<ResourceModel>("GetResourceByKey");
    }
}
