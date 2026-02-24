using System.Text.Json.Serialization;

namespace IFS.Service.WebApi.DataTransferObjects.Out;

public record NewEmploymentDto
{
    [JsonPropertyName("@odata.etag")]
    public string? odataetag { get; init; }
    public string? luname { get; init; }
    public string? keyref { get; init; }
    public string? Objkey { get; init; }
    public string? Objmodified { get; init; }
    public string? ObjCreatedBy { get; init; }
    public bool? ProtectedPerson { get; init; }
    public bool? HaveChildren { get; init; }
    public bool? MasterEmployment { get; init; }
    public bool? EntitledToOvertime { get; init; }
    public bool? OverTimeEntitled { get; init; }
    public bool? ResGrpUsedInMaintenance { get; init; }
    public bool? ResGrpUsedInManufacturing { get; init; }
    public bool? ResGrpUsedInProjects { get; init; }
    public string? NewEmploymentConfigurationId { get; init; }
    public string? CompanyId { get; init; }
    public string? EmpNo { get; init; }
    public string? PersonId { get; init; }
    public string? CompanyName { get; init; }
    public string? DateFrom { get; init; }
    public string? DateTo { get; init; }
    public string? InternalDisplayName { get; init; }
    public string? ExternalDisplayName { get; init; }
    public string? TitleName { get; init; }
    public string? FirstName { get; init; }
    public string? LastName { get; init; }
    public string? InternalRemark { get; init; }
    public string? PublicRemark { get; init; }
    public int? GenderId { get; init; }
    public string? Ssn { get; init; }
    public string? JobId { get; init; }
    public double? DegreeOfOccupation { get; init; }
    public string? StartDate { get; init; }
    public string? EndDate { get; init; }
    public string? AgreementId { get; init; }
    public string? EmploymentType { get; init; }
    public string? EmployeeStatus { get; init; }
    public string? EmpCatName { get; init; }
    public string? SalaryInfoValidFrom { get; init; }
    public string? SalaryInfoValidTo { get; init; }
    public string? SchedValidFrom { get; init; }
    public string? SchedValidTo { get; init; }
    public string? FreeFieldPropertyCode1 { get; init; }
    public string? FreeFieldDesc1 { get; init; }
    public string? FreeField2 { get; init; }
    public string? FreeFieldPropertyCode2 { get; init; }
    public string? FreeFieldDesc2 { get; init; }
    public string? FreeField3 { get; init; }
    public string? FreeFieldPropertyCode3 { get; init; }
    public string? FreeFieldDesc3 { get; init; }
    public string? FreeField4 { get; init; }
    public string? FreeFieldPropertyCode4 { get; init; }
    public string? FreeFieldDesc4 { get; init; }
    public string? FreeField5 { get; init; }
    public string? FreeFieldPropertyCode5 { get; init; }
    public string? FreeFieldDesc5 { get; init; }
    public string? FreeField6 { get; init; }
    public string? FreeFieldPropertyCode6 { get; init; }
    public string? FreeFieldDesc6 { get; init; }
    public string? FreeField7 { get; init; }
    public string? FreeFieldPropertyCode7 { get; init; }
    public string? FreeFieldDesc7 { get; init; }
    public string? FreeField8 { get; init; }
    public string? PropertyCode8 { get; init; }
    public string? FreeFieldDesc8 { get; init; }
    public string? FreeField9 { get; init; }
    public string? FreeFieldPropertyCode9 { get; init; }
    public string? FreeFieldDesc9 { get; init; }
    public string? FreeField10 { get; init; }
    public string? FreeFieldPropertyCode10 { get; init; }
    public string? FreeFieldDesc10 { get; init; }
    public string? TimeAttendTimeBase { get; init; }
    public string? TimeBase { get; init; }
    public string? FlexibleWorkTime { get; init; }
}
