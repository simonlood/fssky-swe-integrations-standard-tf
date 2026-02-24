using System.Text.Json.Serialization;

namespace IFS.Service.Domain.Models.IFSModels.PersonnelFileHandling;

public class EmployeeWorkLocationRefModel
{
    [JsonPropertyName("@odata.etag")]
    public string Odataetag { get; set; } = string.Empty;
    public string luname { get; set; } = string.Empty;
    public string keyref { get; set; } = string.Empty;
    public string Objgrants { get; set; } = string.Empty;
    public int? SeqNo { get; set; }
    public string CompanyId { get; set; } = string.Empty;
    public string EmpNo { get; set; } = string.Empty;
    public string CategoryId { get; set; } = string.Empty;
    public string CompanyOffice { get; set; } = string.Empty;
    public DateTime ValidFrom { get; set; }
    public DateTime ValidTo { get; set; }
    public string Notes { get; set; } = string.Empty;
    public string WorkLocationDescription { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
}