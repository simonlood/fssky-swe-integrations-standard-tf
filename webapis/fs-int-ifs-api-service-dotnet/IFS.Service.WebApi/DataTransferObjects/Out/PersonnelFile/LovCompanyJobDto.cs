namespace IFS.Service.WebApi.DataTransferObjects.Out.PersonnelFile;

public record LovCompanyJobDto
{
    public string? luname { get; init; }  
    public string? keyref { get; init; } 
    public string? CompanyId { get; init; } 
    public string? CompanyName { get; init; }
    public string? JobId { get; init; }
    public string? JobTitle { get; init; } 
    public string? JobSummary { get; init; } 
    public string? LinkedToEmpPos { get; init; } 
    public DateTime? ValidFrom { get; init; }
    public DateTime? ValidTo { get; init; }
    public string? JobGrade { get; init; }
    public string? PosCode { get; init; } 
    public string? JobGroup { get; init; }
    public string? JobFamily { get; init; } 
    public string? JobGroupCat { get; init; }
    public string? FunctionalArea { get; init; }
}
