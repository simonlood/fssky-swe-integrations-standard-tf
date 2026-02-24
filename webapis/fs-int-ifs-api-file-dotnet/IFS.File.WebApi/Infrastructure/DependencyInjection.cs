using IFS.File.WebApi.Common.Interfaces;
using IFS.File.WebApi.Common.Settings;
using IFS.File.WebApi.Infrastructure.Managers;
using IFS.File.WebApi.Repository;
using Microsoft.Extensions.Options;

namespace IFS.File.WebApi.Infrastructure;

public static class DependencyInjection 
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services,
        ConfigurationManager configuration)
    {
        services.AddHttpClient(configuration);
        services.AddScoped<IDocumentRepository, DocumentRepository>();
        return services;
    }

    public static IServiceCollection AddHttpClient(this IServiceCollection services, 
        ConfigurationManager configuration)
    {
        var AppSettings = new Settings();
        configuration.Bind(Settings.SectionName, AppSettings);
        services.AddSingleton(Options.Create(AppSettings));
        services.AddHttpClient("IFSHttpClient");
        services.AddScoped<IHttpClientManager, HttpClientManager>();
        return services;
    }
}
