using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace TechApp.WebApi.Controllers.v1.Common
{
    public class HealthController(HealthCheckService healthCheckService) : BaseController
    {
        private readonly HealthCheckService _healthCheckService = healthCheckService;

        [HttpGet()]
        [EnableRateLimiting("fixed")]
        public async Task<IResult> GetLivenessHealth()
        {
            var healthReport = await _healthCheckService.CheckHealthAsync(
                (check) => check.Tags.Contains("live"));

            if (healthReport.Status == HealthStatus.Healthy)
            {
                return Results.Ok($"" +
                    $"Status: {healthReport.Status}, " +
                    $"Check: {healthReport.Entries.FirstOrDefault().Value.Description}, " +
                    $"Duration: {healthReport.TotalDuration}");
            }

            return Results.StatusCode(503);
        }
    }
}
