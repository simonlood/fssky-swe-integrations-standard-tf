using System.Text.Json.Serialization;

namespace IFS.Service.Domain.Models.IFSModels.EquipmentObjectPartyModel;

public class EquipmentObjectPartyModel
{
    [JsonPropertyName("@odata.etag")]
    public string Odataetag { get; set; } = string.Empty;
    public string luname { get; set; } = string.Empty;
    public string keyref { get; set; } = string.Empty;
    public string Contract { get; set; } = string.Empty;
    public string MchCode { get; set; } = string.Empty;
    public string Identity { get; set; } = string.Empty;
    public string PartyType { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public int? Cf_Sort_Order { get; set; } 
}