using System.Text.Json.Serialization;

namespace IFS.Service.Domain.Models.IFSModels.PersonnelPrivateFile;

public class JobDetailsModel
{
    [JsonPropertyName("@odata.etag")]
    public string Odataetag { get; set; } = string.Empty;
    public string luname { get; set; } = string.Empty;
    public string keyref { get; set; } = string.Empty;
    public string CompanyId { get; set; } = string.Empty;
    public string? ValidFrom { get; set; }  // Custom type string, DateTime in IFS
    public string JobTitle { get; set; } = string.Empty;
    public string? ValidTo { get; set; } // Custom type string, DateTime in IFS
    public string JobId { get; set; } = string.Empty;
    public string JobGrade { get; set; } = string.Empty;
    public string JobGradeNo { get; set; } = string.Empty;
    public bool PrimaryJob { get; set; }
    public bool ValidData { get; set; }
    public bool DefaultSearchValue { get; set; }
    public bool DefaultOtherSearchValue { get; set; }
}