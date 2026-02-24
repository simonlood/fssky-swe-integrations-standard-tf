using System.Text.Json.Serialization;

namespace TechApp.Domain.Models;

public class ResourcePersonModel
{
    [JsonPropertyName("luname")]
    public string? LuName { get; set; }
    [JsonPropertyName("keyref")]
    public string? KeyRef { get; set; }
    public string? PersonId { get; set; }
    public string? Name { get; set; }
    public string? CalendarId { get; set; }
    public int? Utilization { get; set; }
    public int? ResourceSeq { get; set; }
    public string? UseHrSchedule { get; set; }
    public string? Objstate { get; set; }
}
