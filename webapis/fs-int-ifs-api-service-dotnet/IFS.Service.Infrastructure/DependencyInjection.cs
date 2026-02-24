using IFS.Service.Application.Common.Interfaces.Repositories;
using IFS.Service.Infrastructure.Repositories;
using IFS.Service.Infrastructure.Repositories.CreateAndImportDocument;
using IFS.Service.Infrastructure.Repositories.Customer;
using IFS.Service.Infrastructure.Repositories.Employment;
using IFS.Service.Infrastructure.Repositories.Person;
using IFS.Service.Infrastructure.Repositories.PersonFilePersonal;
using IFS.Service.Infrastructure.Repositories.PersonnelFile;
using IFS.Service.Infrastructure.Settings;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Polly;

namespace IFS.Service.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services, 
        IConfigurationManager configuration)
    {
        /* IFSClient AppSettings */
        var AppSettings = new AppSettings();
        configuration.Bind(AppSettings.SectionName, AppSettings);
        services.AddSingleton(Options.Create(AppSettings));

        /* Service bus settings*/
        var ServiceBusSettings = new ServiceBusSettings();
        configuration.Bind(ServiceBusSettings.SectionName, ServiceBusSettings);
        services.AddSingleton(Options.Create(ServiceBusSettings));

        /* Azure queue settings*/
        var QueueSettings = new AzureQueueSettings();
        configuration.Bind(AzureQueueSettings.SectionName, QueueSettings);
        services.AddSingleton(Options.Create(QueueSettings));

        /* Add IFS named client */
        services.AddIFSClient(configuration, AppSettings);

        /* Repos */
        services.AddScoped<ITimeRowRepository, TimeRowRepository>();
        services.AddScoped<IResourceRepository, ResourceRepository>();
        services.AddScoped<IWorkTaskRepository, WorkTaskRepository>();
        services.AddScoped<IWorkOrderRepository, WorkOrderRepository>();
        services.AddScoped<IFunctionalObjectRepository, FunctionalObjectRepository>();
        services.AddScoped<IServiceContractRepository, ServiceContractRepository>();
        services.AddScoped<ICustomerInfoRepository, CustomerInfoRepository>();
        services.AddScoped<IWorkAssignmentRepository, WorkAssignmentRepository>();
        services.AddScoped<IPersonnelFileRepository, PersonnelFileRepository>();
        services.AddScoped<IPeriodsHandlingRepository, PeriodsHandlingRepository>();
        services.AddScoped<IEmployeeAddressInfoRepository, EmployeeAddressInfoRepository>();
        services.AddScoped<IPersonnelFilePersonalRepository, PersonnelFilePersonalRepository>();
        services.AddScoped<INewEmploymentRepository, NewEmploymentRepository>();
        services.AddScoped<IEmploymentAssignmentRepository, EmploymentAssignmentRepository>();
        services.AddScoped<IPrivateAddressHandlingRepository, PrivateAddressHandlingRepository>();
        services.AddScoped<IEmploymentSchedulingRepository, EmploymentSchedulingRepository>();
        services.AddScoped<IEmploymentPeriodRepository, EmploymentPeriodRepository>();
        services.AddScoped<IJobAssignmentRepository, JobAssignmentRepository>();
        services.AddScoped<ICustomerHandlingRepository, CustomerHandlingRepository>();
        services.AddScoped<ICustomerInvoiceAnalysisRepository, CustomerInvoiceAnalysisRepository>();
        services.AddScoped<ICreateAndImportDocumentRepository, CreateAndImportDocumentRepository>();
        services.AddScoped<IWorkTaskTransactionRepository,  WorkTaskTransactionRepository>();
        services.AddScoped<IPersonRepository, PersonRepository>();

        return services;
    }

    public static IServiceCollection AddIFSClient(
        this IServiceCollection services,
        IConfigurationManager configuration, 
        AppSettings settings)
    {
        /* Using named clients with Httpclientfactory */
        services.AddHttpClient("IFSClient")
            .ConfigureHttpClient(c =>
            {
                c.DefaultRequestHeaders.Clear();
                c.DefaultRequestHeaders.Add("Authorization", settings.IFSBasicAuth);
                c.BaseAddress = new Uri(settings.IFSUri);
                c.Timeout = TimeSpan.FromMinutes(5);
            })
            /*  Add more resiliency policies if needed */
            .AddTransientHttpErrorPolicy(policy =>
                policy.WaitAndRetryAsync(2, retryAttempt =>
                    TimeSpan.FromSeconds(Math.Pow(2, retryAttempt))));

        return services;
    }
}