using System.Text.Json.Serialization;

namespace IFS.Service.Domain.Models.IFSModels.Resource;

public class ResourcePersonModel
{
    [JsonPropertyName("@odata.etag")]
    public string Odataetag { get; set; } = string.Empty;
    public string luname { get; set; } = string.Empty;
    public string keyref { get; set; } = string.Empty;
    public string Objgrants { get; set; } = string.Empty;
    public int? ResourceSeq { get; set; }
    public int ResourceParentSeq { get; set; }
    public int? SchedulingProficiency { get; set; }
    public string PersonId { get; set; } = string.Empty;
    public string Note { get; set; } = string.Empty;
    public string CalendarId { get; set; } = string.Empty;
    public int? Utilization { get; set; }
    public bool UseHrSchedule { get; set; }
}