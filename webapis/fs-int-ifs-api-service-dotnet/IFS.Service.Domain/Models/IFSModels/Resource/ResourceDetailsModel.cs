using System.Text.Json.Serialization;

namespace IFS.Service.Domain.Models.IFSModels.Resource;

public class ResourceDetailsModel
{
    [JsonPropertyName("@odata.etag")]
    public string Odataetag { get; set; } = string.Empty;
    public string PersonId { get; set; } = string.Empty;
    public int? Utilization { get; set; }
    public bool? UseHrSchedule { get; set; }
    public int? ResourceSeq { get; set; }
    public int ResourceParentSeq { get; set; }
    public string luname { get; set; } = string.Empty;
    public string keyref { get; set; } = string.Empty;
    public string Objgrants { get; set; } = string.Empty;
    public string ResourceId { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public bool UsedInMaintenance { get; set; }
    public bool UsedInManufacturing { get; set; }
    public bool UsedInProjects { get; set; }
    public string OriginKey1 { get; set; } = string.Empty;
    public string OriginKey2 { get; set; } = string.Empty;
    public string OriginKey3 { get; set; } = string.Empty;
    public string OriginKey4 { get; set; } = string.Empty;
    public string CalendarId { get; set; } = string.Empty;
    public string ResourceCategory { get; set; } = string.Empty;
    public string Note { get; set; } = string.Empty;
    public int NoteId { get; set; }
    public bool UsedInManufacturingOld { get; set; }
    public string ManufContract { get; set; } = string.Empty;
    public string ManufCompany { get; set; } = string.Empty;
    public string LaborClassNo { get; set; } = string.Empty;
    public string LaborClassDesc { get; set; } = string.Empty;
    public string WorkCenterNo { get; set; } = string.Empty;
    public string WorkCenterDesc { get; set; } = string.Empty;
    public string Site { get; set; } = string.Empty;
    public string ResourceParentSeqsText { get; set; } = string.Empty;
    public string MaintPersonGroupExists { get; set; } = string.Empty;
    public string Objstate { get; set; } = string.Empty;
    public string ResourceType { get; set; } = string.Empty;
    public string ResourceOrigin { get; set; } = string.Empty;
    public string SchedCapacity { get; set; } = string.Empty;
    public string CapacityCalcBase { get; set; } = string.Empty;
}