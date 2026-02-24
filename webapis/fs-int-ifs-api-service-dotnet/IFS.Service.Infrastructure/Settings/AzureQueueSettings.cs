namespace IFS.Service.Infrastructure.Settings;

public class AzureQueueSettings
{
    public const string SectionName = "AzureQueue";
    public string ConnectionString { get; init; } = null!;
    public string QueueName { get; init; } = null!;
}
