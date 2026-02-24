namespace IFS.Service.WebApi.DataTransferObjects.Out;

public record EmpEmployedTimeDto
{
    public int? SeqNo { get; init; }
    public string? CompanyId { get; init; }
    public string? EmpNo { get; init; }
    public DateTime? DateOfEmployment { get; init; }
    public DateTime? DateOfLeaving { get; init; }
    public string? EmploymentType { get; init; }
    public int? LeavingCauseId { get; init; }
    public double? DegreeOfOccupation { get; init; }
    public bool? OvertimeEntitled { get; init; }
    public string? AgreementId { get; init; }
    public string? EmployeeStatus { get; init; }
    public DateTime? LeavingNotificationDate { get; init; }
    public DateTime? ModifiedDt { get; init; }
    public string? PersonId { get; init; }
    public string? EmploymentStartReason { get; init; }
    public string? EmploymentEndReason { get; init; }
}
