namespace IFS.Service.Domain.Models.IFSModels.PersonnelPrivateFile;

public class OrganizationsModel
{
    public string luname { get; set; } = string.Empty;
    public string keyref { get; set; } = string.Empty;
    public string Structure { get; set; } = string.Empty;
    public string CompanyId { get; set; } = string.Empty;
    public string OrgCode { get; set; } = string.Empty;
    public string OrgName { get; set; } = string.Empty;
    public string ValidFrom { get; set; } = string.Empty;
    public string ValidTo { get; set; } = string.Empty;
    public string StructureId { get; set; } = string.Empty;
    public string StructureTypeDb { get; set; } = string.Empty;
    public bool? StructureType { get; set; }
    public string StructureName { get; set; } = string.Empty;
    public string SupOrgCode { get; set; } = string.Empty;
    public string SupOrgName { get; set; } = string.Empty;
    public int? StructBuId { get; set; } 
}