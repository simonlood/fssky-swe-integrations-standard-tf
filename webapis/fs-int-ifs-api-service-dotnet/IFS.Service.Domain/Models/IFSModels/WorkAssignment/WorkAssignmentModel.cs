using System.Text.Json.Serialization;

namespace IFS.Service.Domain.Models.IFSModels.WorkAssignment;

public class WorkAssignmentModel
{
    [JsonPropertyName("@odata.etag")]
    public string Odataetag { get; set; } = string.Empty;
    public string luname { get; set; } = string.Empty;
    public string keyref { get; set; } = string.Empty;
    public string Objstate { get; set; } = string.Empty;
    public string Objgrants { get; set; } = string.Empty;
    public int TaskSeq { get; set; }
    public int ExecutionInstanceSeq { get; set; }
    public DateTime? CreatedDate { get; set; }
    public int? TaskResourceSeq { get; set; }
    public float? AllocatedHours { get; set; }
    public string CreatedBy { get; set; } = string.Empty;
    public int ResourceSeq { get; set; }
    public DateTime? AssignmentStart { get; set; }
    public DateTime? AssignmentFinish { get; set; }
    public DateTime? AllocatedStart { get; set; }
    public DateTime? AllocatedFinish { get; set; }
    public DateTime? FixedStart { get; set; }
    public bool? FixedResource { get; set; }
    public int? ResourceActivitySeq { get; set; }
    public int? ResourceActAllocSeq { get; set; }
    public string CancelCause { get; set; } = string.Empty;
    public string IncompletionCause { get; set; } = string.Empty;
    public bool? TaskLeader { get; set; }
    public DateTime? SentDate { get; set; }
    public DateTime? DownloadedDate { get; set; }
    public DateTime? WorkStart { get; set; }
    public DateTime? WorkFinish { get; set; }
    public int? VisitId { get; set; }
    public float? ModifiedTimeToComplete { get; set; }
    public float? TimeToCompletion { get; set; }
    public DateTime? ChangedDate { get; set; }
    public string Origin { get; set; } = string.Empty;
    public bool? FollowOnVisits { get; set; }
    public DateTime? TimeToCompleteUpdated { get; set; }
    public float? ActualWorkedHours { get; set; }
    public string ActionTaken { get; set; } = string.Empty;
    public int WoNo { get; set; }
    public string TaskDescription { get; set; } = string.Empty;
    public string OrganizationSite { get; set; } = string.Empty;
    public string OrganizationId { get; set; } = string.Empty;
    public string ActualObjectSite { get; set; } = string.Empty;
    public string ActualObjectId { get; set; } = string.Empty;
    public string ActualObjectDescription { get; set; } = string.Empty;
    public string ResourceType { get; set; } = string.Empty;
    public string ResourceId { get; set; } = string.Empty;
    public bool? FixedResourceDb { get; set; }
    public bool? FollowOnVisitsDb { get; set; }
    public bool? TaskLeaderDb { get; set; }
    public string DemandTypeDb { get; set; } = string.Empty;
    public string ResourceTypeDb { get; set; } = string.Empty;
    public string Company { get; set; } = string.Empty;
    public int? DemandSeq { get; set; }
    public int? DemandResourceGroupSeq { get; set; }
    public bool? WATransactionExists { get; set; }
    public bool? AllowAutoClockIn { get; set; }
    public bool? AllowMultipleVisits { get; set; }
    public string IsVisitTransAllow { get; set; } = string.Empty;
    public string CustomerNo { get; set; } = string.Empty;
    public string ActualConnectionType { get; set; } = string.Empty;
    public string TaskObjState { get; set; } = string.Empty;
    public string IsOnHold { get; set; } = string.Empty;
    public string ClockingSeq { get; set; } = string.Empty;
    public bool? TravelStarted { get; set; }
    public bool? ClockedIn { get; set; }
    public DateTime? StartTime { get; set; }
    public DateTime? StopTime { get; set; }
    public string TimeType { get; set; } = string.Empty;
    public string ClockOutComment { get; set; } = string.Empty;
    public float? RemaningHours { get; set; }
    public string MobileUser { get; set; } = string.Empty;
    public string Cf_Clt_Work_Type { get; set; } = string.Empty;
    public string Cf_C_Cancel_Comment { get; set; } = string.Empty;
    public string Cf_C_Reference_No { get; set; } = string.Empty;
    public string Cf_Pm_Group_Id { get; set; } = string.Empty;
    public string Cf_Work_Task_State { get; set; } = string.Empty;
    public string AdjustToSchedule { get; set; } = string.Empty;

}
