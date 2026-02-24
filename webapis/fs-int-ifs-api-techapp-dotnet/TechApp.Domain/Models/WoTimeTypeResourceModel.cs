using System.Text.Json.Serialization;

namespace TechApp.Domain.Models;

public class WoTimeTypeResourceModel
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
    public int? ResourceSeq { get; set; }
    public string? ResourceGroup { get; set; }
    public string? ResourceDescription { get; set; }
    public string? CatalogNo { get; set; }
    public string? SalesPartDescription { get; set; }
    public string? Cf_Wage_Code { get; set; }
}
