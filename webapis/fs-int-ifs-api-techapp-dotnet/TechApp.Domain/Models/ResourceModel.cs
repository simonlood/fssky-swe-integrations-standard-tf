namespace TechApp.Domain.Models;

using System.Text.Json.Serialization;

public class ResourceModel
{
    [JsonPropertyName("@odata.etag")]
    public string? OdataEtag { get; set; }
    [JsonPropertyName("luname")]
    public string? LuName { get; set; }
    [JsonPropertyName("KeyRef")]
    public string? Keyref { get; set; }
    public string? Objgrants { get; set; }
    public int? ResourceSeq { get; set; }
    public string? ResourceId { get; set; }
    public string? Description { get; set; }
    public bool? UsedInMaintenance { get; set; }
    public bool? UsedInManufacturing { get; set; }
    public bool? UsedInProjects { get; set; }
    public string? OriginKey1 { get; set; }
    public string? OriginKey2 { get; set; }
    public string? OriginKey3 { get; set; }
    public string? OriginKey4 { get; set; }
    public string? CalendarId { get; set; }
    public string? ResourceCategory { get; set; }
    public string? Note { get; set; }
    public int? NoteId { get; set; }
    public string? Utilization { get; set; }
    public bool? UseHrSchedule { get; set; }
    public bool? UsedInManufacturingOld { get; set; }
    public string? ManufContract { get; set; }
    public string? ManufCompany { get; set; }
    public string? LaborClassNo { get; set; }
    public string? LaborClassDesc { get; set; }
    public string? WorkCenterNo { get; set; }
    public string? WorkCenterDesc { get; set; }
    public string? Site { get; set; }
    public int? ResourceParentSeq { get; set; }
    public string? ResourceParentSeqsText { get; set; }
    public string? MaintPersonGroupExists { get; set; }
    public string? Objstate { get; set; }
    public string? ResourceType { get; set; }
    public string? ResourceOrigin { get; set; }
    public string? SchedCapacity { get; set; }
    public string? CapacityCalcBase { get; set; }
}
