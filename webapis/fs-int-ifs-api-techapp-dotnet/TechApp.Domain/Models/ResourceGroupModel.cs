using System.Text.Json.Serialization;

namespace TechApp.Domain.Models;

public class ResourceGroupModel
{
    [JsonPropertyName("@odata.etag")]
    public string? ODataEtag { get; set; }
    [JsonPropertyName("luname")]
    public string? LuName { get; set; }
    [JsonPropertyName("keyref")]
    public string? KeyRef { get; set; }
    public string? ObjGrants { get; set; }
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
    public int? Utilization { get; set; }
    public bool? UseHrSchedule { get; set; }
    public string? Companies { get; set; }
    public string? Sites { get; set; }
    public string? Parents { get; set; }
    public string? ResourceParentSeqsText { get; set; }
    public string? Objstate { get; set; }
    public string? ResourceType { get; set; }
    public string? ResourceOrigin { get; set; }
    public string? SchedCapacity { get; set; }
    public string? CapacityCalcBase { get; set; }
}
