using System.Text.Json.Serialization;

namespace TechApp.Domain.Models;

public class EmpEmployedTimeRowModel
{
    [JsonPropertyName("@odata.etag")]
    public string? OdataEtag { get; set; }
    [JsonPropertyName("luname")]
    public string? LuName { get; set; }
    [JsonPropertyName("keyref")]
    public string? KeyRef { get; set; }
    public string? Objgrants { get; set; }
    public int? SeqNo { get; set; }
    public string? CompanyId { get; set; }
    public string? EmpNo { get; set; }
    public DateTime? DateOfEmployment { get; set; }
    public DateTime? DateOfLeaving { get; set; }
    public string? EmploymentType { get; set; }
    public string? LeavingCauseType { get; set; }
    public string? PreviousEmploymentInfo { get; set; }
    public float? DegreeOfOccupation { get; set; }
    public bool? OvertimeEntitled { get; set; }
    public string? AgreementId { get; set; }
    public string? EmployeeStatus { get; set; }
    public DateTime? LeavingNotificationDate { get; set; }
    public int? LeavingCauseId { get; set; }
    public int? RowNo { get; set; }
    public string? InitiatedBy { get; set; }
    public float? CurrentDegreeOfOcupation { get; set; }
    public DateTime? CalendarStartDate { get; set; }
    public int? LeavingCauseOldId { get; set; }
    public DateTime? FirstEmploymentStart { get; set; }
    public DateTime? LastEmploymentEnd { get; set; }
    public int? OrderByValue { get; set; }
    public string? EmploymentStartReason { get; set; }
    public string? EmploymentEndReason { get; set; }
}
