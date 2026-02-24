using IFS.File.WebApi.Common.Settings;
using IFS.File.WebApi.Infrastructure.Attributes;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Options;

namespace IFS.File.WebApi.Infrastructure.Filters;

public class ApiKeyAuthFilter : IAsyncActionFilter
{
    private const string ApiKeyHeader = "x-api-key";
    private readonly Settings _appSettings;

    public ApiKeyAuthFilter(IOptions<Settings> appSettings)
    {
        _appSettings = appSettings.Value;
    }
    public async Task OnActionExecutionAsync(ActionExecutingContext context,
        ActionExecutionDelegate next)
    {
        if (_appSettings.IsImpersonated)
        {
            await next();
            return;
        }

        if (!context.HttpContext.Request.Headers.TryGetValue(ApiKeyHeader, out var apiKeyHeaderValue))
        {
            context.Result = new UnauthorizedResult();
            return;
        }

        var DomainApiKeyAuthAttribute = context.ActionDescriptor.FilterDescriptors
            .Select(p => p.Filter)
            .OfType<DomainApiKeyAuthAttribute>()
            .FirstOrDefault();
        
        if (DomainApiKeyAuthAttribute != null)
        {
            var DomainApiKey = _appSettings.DomainApiKey;
            if (!DomainApiKey.Equals(apiKeyHeaderValue))
            {
                context.Result = new UnauthorizedResult();
                return;
            }

            await next();
            return;
        }

        context.Result = new UnauthorizedResult();
    }
}
