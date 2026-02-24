namespace IFS.Service.WebApi.DataTransferObjects.Out;

public record WorkAssignmentDto
{
   public string? Odataetag { get; init; } 
   public string? Objstate { get; init; } 
   public int? TaskSeq { get; init; }
   public int? ExecutionInstanceSeq { get; init; }
   public int? ResourceSeq { get; init; }
   public DateTime? AssignmentStart { get; init; }
   public DateTime? AssignmentFinish { get; init; }
   public DateTime? AllocatedStart { get; init; }
   public DateTime? AllocatedFinish { get; init; }
   public DateTime? FixedStart { get; init; }
   public int? WoNo { get; init; }
   public string? TaskDescription { get; init; }
   public string? ResourceId { get; init; }
   public string? CustomerNo { get; init; } 
   public string? ActualConnectionType { get; init; } 
   public string? TaskObjState { get; init; }
   public int? DemandSeq { get; init; }
   public int? DemandResourceGroupSeq { get; init; }
}
