namespace IFS.Service.WebApi.DataTransferObjects.Out.PersonnelFile;

public record ActiveEmployeeDto
{
    public string CompanyId { get; init; } 
    public string CompanyName { get; init; } 
    public string PersonId { get; init; } 
    public string EmpNo { get; init; } 
    public string EmployeeName { get; init; } 
    public string StructureName { get; init; } 
    public string WorkLocation { get; init; } 
    public string LocationDescription { get; init; }
    public string Employment { get; init; }
    public bool? MasterEmployment { get; init; }
    public string OrganizationCode { get; init; } 
    public string OrganizationName { get; init; } 
    public string PositionId { get; init; } 
    public string PositionTitle { get; init; }
    public string JobId { get; init; } 
    public string JobName { get; init; } 
    public string AssignmentType { get; init; } 
    public string AccessRoleId { get; init; } 
    public string Status { get; init; } 
    public string EmpCatName { get; init; } 
}
