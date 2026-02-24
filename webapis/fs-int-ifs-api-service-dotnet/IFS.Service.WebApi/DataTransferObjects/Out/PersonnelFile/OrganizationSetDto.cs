namespace IFS.Service.WebApi.DataTransferObjects.Out.PersonnelFile;

public record OrganizationSetDto
{
    public string? Odataetag { get; init; } 
    public string? luname { get; init; } 
    public string? keyref { get; init; } 
    public string? Objgrants { get; init; } 
    public int? AssignmentSeqNo { get; init; }
    public string? CompanyId { get; init; }
    public string? EmpNo { get; init; } 
    public string? PosCode { get; init; } 
    public string? OrgCode { get; init; } 
    public int? StructBuId { get; init; }
    public DateTime? ValidFrom { get; init; }
    public DateTime? ValidTo { get; init; }
    public bool? Primary { get; init; }
    public string? AssignmentType { get; init; }
    public int? AssignmentId { get; init; }
    public string? AccessRoleId { get; init; } 
    public string? BusinessUnitType { get; init; } 
    public DateTime? ModifiedDt { get; init; }
    public int? VacancyRequestId { get; init; }
    public bool? ExcludeFromOrgChart { get; init; }
    public string? StructId { get; init; }
    public string? OrgType { get; init; }
    public string? OrgStructId { get; init; }
    public bool? ValidData { get; init; }
    public bool? DefaultSearchValue { get; init; }
}
