namespace IFS.Service.WebApi.DataTransferObjects.Out;

public record ResourceDetailsDto
{
    public string? Odataetag { get; init; }
    public string? PersonId { get; init; } 
    public int? Utilization { get; init; }
    public bool? UseHrSchedule { get; init; }
    public int? ResourceSeq { get; init; }
    public int? ResourceParentSeq { get; init; }
}
