using System.Text.Json.Serialization;

namespace TechApp.Domain.Models;

public class CAffkodParameterModel
{
    [JsonPropertyName("@odata.etag")]
    public string? OdataEtag { get; set; }
    [JsonPropertyName("luname")]
    public string? LuName { get; set; }
    [JsonPropertyName("keyref")]
    public string? KeyRef { get; set; }
    public string? Objgrants { get; set; }
    public string? CSite { get; set; }
    public string? CAffkod { get; set; }
    public string? CDescription { get; set; }
    public string? CVersion { get; set; }
    public bool? CDefault { get; set; }
}
