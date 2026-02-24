using System.Text.Json.Serialization;

namespace IFS.Service.Domain.Models.IFSModels.Resource;

public class ResourceEmployeeModel
{
    [JsonPropertyName("@odata.etag")]
    public string Odataetag { get; set; } = string.Empty;
    public string luname { get; set; } = string.Empty;
    public string keyref { get; set; } = string.Empty;
    public string Objgrants { get; set; } = string.Empty;
    public int? ResourceConnectionSeq { get; set; }
    public int ResourceSeq { get; set; }
    public int? PrimaryParentResourceSeq { get; set; }
    public string Company { get; set; } = string.Empty;
    public string Site { get; set; } = string.Empty;
    public string EmployeeId { get; set; } = string.Empty;
    public string CalendarId { get; set; } = string.Empty;
    public string OrgCode { get; set; } = string.Empty;
    public int? Quantity { get; set; }
    public bool PrimaryScheduling { get; set; }
    public string ConnectionType { get; set; } = string.Empty;
    public string SchedCapacity { get; set; } = string.Empty;
    public string CapacityCalcBase { get; set; } = string.Empty;
}