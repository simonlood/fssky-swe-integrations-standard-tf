using System.Text.Json.Serialization;

namespace IFS.Service.Domain.Models.IFSModels.PersonnelPrivateFile;

public class OrganizationSetModel
{
    [JsonPropertyName("@odata.etag")]
    public string Odataetag { get; set; } = string.Empty;
    public string luname { get; set; } = string.Empty;
    public string keyref { get; set; } = string.Empty;
    public string Objgrants { get; set; } = string.Empty;
    public int AssignmentSeqNo { get; set; } 
    public string CompanyId { get; set; } = string.Empty;
    public string EmpNo { get; set; } = string.Empty;
    public string PosCode { get; set; } = string.Empty;
    public string OrgCode { get; set; } = string.Empty;
    public int? StructBuId { get; set; }
    public DateTime? ValidFrom { get; set; }
    public DateTime? ValidTo { get; set; }
    public bool Primary { get; set; }
    public string AssignmentType { get; set; } = string.Empty;
    public int? AssignmentId { get; set; }
    public string Altkey { get; set; } = string.Empty;
    public bool BusUnitAssignment { get; set; }
    public string AccessRoleId { get; set; } = string.Empty;
    public string BusinessUnitType { get; set; } = string.Empty;
    public DateTime? ModifiedDt { get; set; }
    public int? VacancyRequestId { get; set; }
    public bool ExcludeFromOrgChart { get; set; }
    public string StructId { get; set; } = string.Empty;
    public string OrgType { get; set; } = string.Empty;
    public string OrgStructId { get; set; } = string.Empty;
    public bool ValidData { get; set; }
    public bool DefaultSearchValue { get; set; }
    public bool DefaultOtherSearchValue { get; set; }

}
