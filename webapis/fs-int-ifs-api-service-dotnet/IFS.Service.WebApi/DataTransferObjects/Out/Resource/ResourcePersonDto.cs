namespace IFS.Service.WebApi.DataTransferObjects.Out.Resource;

public record ResourcePersonDto
{
    public string? Odataetag { get; init; } 
    public string? luname { get; init; } 
    public string? keyref { get; init; }
    public string? Objgrants { get; init; }
    public int? ResourceSeq { get; init; }
    public int? ResourceParentSeq { get; init; }
    public int? SchedulingProficiency { get; init; }
    public string? PersonId { get; init; } 
    public string? Note { get; init; }
    public string? CalendarId { get; init; }
    public int? Utilization { get; init; }
    public bool? UseHrSchedule { get; init; }
}
