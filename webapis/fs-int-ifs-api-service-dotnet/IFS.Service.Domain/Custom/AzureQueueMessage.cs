namespace IFS.Service.Domain.Custom;

public record AzureQueueMessage(
    string? ConsumerId,
    string? ConsumerName,
    string? RequestMethod,
    string? Route,
    DateTime? LastUpdatedTime);