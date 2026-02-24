using System.Text.Json.Serialization;

namespace TechApp.Domain.Models;

public class TimeTypeModel
{
    [JsonPropertyName("@odata.etag")]
    public string? OdataEtag { get; set; }
    [JsonPropertyName("luname")]
    public string? LuName { get; set; }
    [JsonPropertyName("keyref")]
    public string? KeyRef { get; set; }
    public string? Objgrants { get; set; }
    public string? Contract { get; set; }
    public string? TimeTypeId { get; set; }
    public string? TimeTypeDesc { get; set; }
    public string? CatalogNo { get; set; }
    public string? CalendarId { get; set; }
}
