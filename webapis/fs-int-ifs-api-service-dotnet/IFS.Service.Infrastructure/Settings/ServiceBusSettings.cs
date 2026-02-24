namespace IFS.Service.Infrastructure.Settings;

public class ServiceBusSettings
{
    public const string SectionName = "AzureServiceBus";
    public string ConnectionString { get; init; } = null!;
    public string QueueName { get; init; } = null!;
}
