namespace IFS.Service.WebApi.DataTransferObjects.Out;

public record CompanyPersonDto
{
    public string? Odataetag { get; init; }
    public string? luname { get; init; }
    public string? keyref { get; init; }
    public string? Objgrants { get; init; }
    public string? CompanyId { get; init; }
    public string? EmpNo { get; init; }
    public string? PersonId { get; init; }
    public string? Operator { get; init; }
    public string? Fname { get; init; }
    public string? Lname { get; init; }
    public string? EmpRemark { get; init; }
    public string? EmpPublicRemark { get; init; }
    public string? AreaCode { get; init; }
    public string? EmpNoDummy { get; init; }
    public string? EmpCatName { get; init; }
    public string? CompanyOffice { get; init; }
    public string? WorkLocationCategory { get; init; }
    public bool? MasterEmployment { get; init; }
    public string? EmployeeName { get; init; }
    public string? InternalDisplayName { get; init; }
    public string? ExternalDisplayName { get; init; }
    public string? DateOfBirth { get; init; }
    public string? PlaceOfBirth { get; init; }
    public string? InsuranceId { get; init; }
    public string? Gender { get; init; }
    public bool? HaveChild { get; init; }
    public string? EmployeeStatus { get; init; }
    public string? OrgCode { get; init; }
    public string? PosCode { get; init; }
    public bool? CreatedByMcpr { get; init; }
    public int? DefaultCompany { get; init; }
    public string? ActiveStatus { get; init; }
    public bool? ValidDataProcessingPurpose { get; init; }
    public string? IsEmployeed { get; init; }
    public string? WorkLocation { get; init; }
    public string? JobId { get; init; }
    public string? Supervisor { get; init; }
    public string? EmploymentType { get; init; }
    public string? EmploymentDate { get; init; }
    public string? PeriodStartDate { get; init; }
    public string? PeriodEndDate { get; init; }
    public string? AccountDate { get; init; }
    public string? DataSubjectEnable { get; init; }
    public string? EnableMcpr { get; init; }
    public bool? ProtectedAccEmp { get; init; }
    public bool? DirectSub { get; init; }
    public string? Cf_Faktmott_Anststatus { get; init; }
}
