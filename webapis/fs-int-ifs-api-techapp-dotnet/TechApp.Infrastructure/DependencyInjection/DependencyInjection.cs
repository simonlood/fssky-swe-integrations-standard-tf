using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Polly;
using TechApp.Application.Common.Interfaces;
using TechApp.Infrastructure.Repositories;
using TechApp.Infrastructure.Settings;

namespace TechApp.Infrastructure.DependencyInjection;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfigurationManager configuration)
    {
        // IfsClient AppSettings
        var AppSettings = new AppSettings();
        configuration.Bind(AppSettings.SectionName, AppSettings);
        services.AddSingleton(Options.Create(AppSettings));

        // Ifs named client
        services.AddIfsClient(configuration, AppSettings);

        // Repositories
        services.AddScoped<IPersonnelFileEmployementsHandlingRepository, PersonnelFileEmployementsHandlingRepository>();
        services.AddScoped<IPersonHandlingRepository, PersonHandlingRepository>();
        services.AddScoped<IPersonnelFilePersonalPrivateAddressHandlingRepository, PersonnelFilePersonalPrivateAddressHandlingRepository>();
        services.AddScoped<IResourceDetailsHandlingRespository, ResourceDetailsHandlingRepository>();
        services.AddScoped<IServiceContractHandlingRepository, ServiceContractHandlingRepository>();
        services.AddScoped<ICAffkodParametersHandlingRepository, CAffkodParametersHandlingRepository>();
        services.AddScoped<IResourceGroupsHandlingRepository, ResourceGroupsHandlingRepository>();
        services.AddScoped<IWorkOrderTimeTypeHandlingRepository, WorkOrderTimeTypeHandlingRepository>();
        services.AddScoped<IWorkTaskHandlingRepository, WorkTaskHandlingRepository>();
        services.AddScoped<IMaintenanceCausesHandlingRepository, MaintenanceCausesHandlingRepository>();

        return services;
    }

    public static IServiceCollection AddIfsClient(
        this IServiceCollection services,
        IConfigurationManager configuration,
        AppSettings appSettings)
    {
        services.AddHttpClient("IfsClient")
            .ConfigureHttpClient(c =>
            {
                c.DefaultRequestHeaders.Clear();
                c.DefaultRequestHeaders.Add("Authorization", appSettings.IFSBasicAuth);
                c.BaseAddress = new Uri(appSettings.IFSUri);
                c.Timeout = TimeSpan.FromMinutes(5);
            })
            .AddTransientHttpErrorPolicy(policy => policy.WaitAndRetryAsync(
                2, 
                retryAttpempt => TimeSpan.FromSeconds(Math.Pow(2, retryAttpempt))));

        return services;
    }
}
