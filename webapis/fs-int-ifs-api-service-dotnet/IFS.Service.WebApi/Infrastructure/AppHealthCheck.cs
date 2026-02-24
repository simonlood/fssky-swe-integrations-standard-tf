using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace IFS.Service.WebApi.Infrastructure;

public class AppHealthCheck(IHttpClientFactory factory) : IHealthCheck
{
    private readonly HttpClient _client = factory.CreateClient("IFSClient");
    private readonly string _testUrl = "PersonnelFileEmployementPeriodsHandling.svc" +
        "/CompanyPersonSet(CompanyId='10',EmpNo='10')/PeriodsSet";
    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        // Liveness check 
        var isAppRunning = true;

        try
        {
            var response = await _client.GetAsync(_testUrl, cancellationToken);
            if (response.IsSuccessStatusCode && isAppRunning)
            {
                return HealthCheckResult.Healthy("Application healthy");
            }

            return HealthCheckResult.Unhealthy("Application is unhealthy");
        }
        catch (HttpRequestException)
        {
            return HealthCheckResult.Unhealthy("Application is unhealthy");
        }
    }
}
