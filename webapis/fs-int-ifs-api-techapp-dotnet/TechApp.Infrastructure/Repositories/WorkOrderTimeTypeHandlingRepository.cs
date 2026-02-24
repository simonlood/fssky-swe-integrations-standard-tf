using TechApp.Application.Common.Interfaces;
using TechApp.Application.Common.Extensions;
using TechApp.Domain.Abstractions;
using TechApp.Domain.Models;

namespace TechApp.Infrastructure.Repositories;

public class WorkOrderTimeTypeHandlingRepository : IWorkOrderTimeTypeHandlingRepository
{
    private readonly HttpClient _httpClient;
    private const string WorkOrderTimeTypeHandling = "WorkOrderTimeTypeHandling.svc";

    public WorkOrderTimeTypeHandlingRepository(IHttpClientFactory httpClientFactory)
    {
        _httpClient = httpClientFactory.CreateClient("IfsClient");
    }

    public async Task<Result<List<TimeTypeModel>>> GetTimeTypes(string? filter)
    {
        var requestUri = $"{WorkOrderTimeTypeHandling}/TimeTypes{filter}";
        var response = await _httpClient.GetAsync(requestUri);

        return await response.HandleResponseDefaultOrFailure<List<TimeTypeModel>>("GetTimeTypes");
    }

    public async Task<Result<List<WoTimeTypeResourceModel>>> GetWoTimeTypeResources(string? filter)
    {
        var requestUri = $"{WorkOrderTimeTypeHandling}/Reference_WoTimeTypeResource{filter}";
        var response = await _httpClient.GetAsync(requestUri);

        return await response.HandleResponseDefaultOrFailure<List<WoTimeTypeResourceModel>>("GetWoTimeTypeResource");
    }
}
