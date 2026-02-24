using TechApp.Application.Common.Interfaces;
using TechApp.Domain.Abstractions;
using TechApp.Domain.Models;
using TechApp.Application.Common.Extensions;

namespace TechApp.Infrastructure.Repositories;

public class MaintenanceCausesHandlingRepository : IMaintenanceCausesHandlingRepository
{
    private readonly HttpClient _httpClient;
    private readonly string MaintenanceCausesHandling = "MaintenanceCausesHandling.svc";

    public MaintenanceCausesHandlingRepository(IHttpClientFactory httpClientFactory)
    {
        _httpClient = httpClientFactory.CreateClient("IfsClient");
    }

    public async Task<Result<List<MaintenanceCauseCodeModel>>> GetMaintenanceCauseCode(string? filter)
    {
        var requestUri = $"{MaintenanceCausesHandling}/MaintenanceCauseCodeSet{filter}";
        var response = await _httpClient.GetAsync(requestUri);

        return await response.HandleResponseDefaultOrFailure<List<MaintenanceCauseCodeModel>>("GetMaintenanceCauseCode");
    }
}
