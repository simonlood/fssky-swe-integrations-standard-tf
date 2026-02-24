using System.Text.Json.Serialization;

namespace IFS.Service.Domain.Models.IFSModels.PersonnelFileHandling;

public class CompanyEmployeePropertiesModel
{
    [JsonPropertyName("@odata.etag")]
    public string Odataetag { get; set; } = string.Empty;
    public string luname { get; set; } = string.Empty;
    public string keyref { get; set; } = string.Empty;
    public string Objgrants { get; set; } = string.Empty;
    public int? PropertyNo { get; set; }
    public string CompanyId { get; set; } = string.Empty;
    public string EmpNo { get; set; } = string.Empty;
    public string PropertyCode { get; set; } = string.Empty;
    public string PropertyValue { get; set; } = string.Empty;
    public DateTime ValidFrom { get; set; }
    public DateTime ValidTo { get; set; }
    public string ObjectTypeDb { get; set; } = string.Empty;
    public string CmdObjid { get; set; } = string.Empty;
    public string CmdObjversion { get; set; } = string.Empty;
    public string PersonId { get; set; } = string.Empty;
    public bool? DefaultValue { get; set; }
    public bool? DefaultOtherValue { get; set; }
    public bool? ValidData { get; set; }
}
