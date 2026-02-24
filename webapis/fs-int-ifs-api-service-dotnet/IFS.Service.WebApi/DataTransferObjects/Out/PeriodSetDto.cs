namespace IFS.Service.WebApi.DataTransferObjects.Out;

public record PeriodSetDto
{
    public int SeqNo { get; init; }
    public string CompanyId { get; set; } = string.Empty;
    public string EmpNo { get; set; } = string.Empty;
    public DateTime DateOfEmployment { get; set; }
    public DateTime DateOfLeaving { get; set; }
    public string EmploymentType { get; set; } = string.Empty;
    public string LeavingCauseType { get; set; } = string.Empty;
    public double? DegreeOfOccupation { get; set; }
    public bool OvertimeEntitled { get; set; }
    public string AgreementId { get; set; } = string.Empty;
    public string EmployeeStatus { get; set; } = string.Empty;
    public int? LeavingCauseId { get; set; }
    public int? RowNo { get; set; }
    public double? CurrentDegreeOfOcupation { get; set; }
    public string CalendarStartDate { get; set; } = string.Empty;
    public DateTime FirstEmploymentStart { get; set; }
    public DateTime LastEmploymentEnd { get; set; }
}

