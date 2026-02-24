namespace IFS.Service.Domain.Models.IFSModels.PersonnelPrivateFile;

public class LovCompanyJobModel
{
    public string luname { get; set; } = string.Empty;
    public string keyref { get; set; } = string.Empty;
    public string CompanyId { get; set; } = string.Empty;
    public string CompanyName { get; set; } = string.Empty;
    public string JobId { get; set; } = string.Empty;
    public string JobTitle { get; set; } = string.Empty;
    public string JobSummary { get; set; } = string.Empty;
    public string LinkedToEmpPos { get; set; } = string.Empty;
    public DateTime? ValidFrom { get; set; }
    public DateTime? ValidTo { get; set; }
    public string JobGrade { get; set; } = string.Empty;
    public string PosCode { get; set; } = string.Empty;
    public string JobGroup { get; set; } = string.Empty;
    public string JobFamily { get; set; } = string.Empty;
    public string JobGroupCat { get; set; } = string.Empty;
    public string FunctionalArea { get; set; } = string.Empty;

}