using System.Text.Json.Serialization;

namespace IFS.Service.Domain.Models.IFSModels.PersonnelFileHandling;

public class PeriodsSetModel
{
    [JsonPropertyName("@odata.etag")]
    public string odataetag { get; set; } = string.Empty;
    public string luname { get; set; } = string.Empty;
    public string keyref { get; set; } = string.Empty;
    public string Objgrants { get; set; } = string.Empty;
    public int SeqNo { get; set; } 
    public string CompanyId { get; set; } = string.Empty;
    public string EmpNo { get; set; } = string.Empty;
    public DateTime DateOfEmployment { get; set; }
    public DateTime DateOfLeaving { get; set; }
    public string EmploymentType { get; set; } = string.Empty;
    public string LeavingCauseType { get; set; } = string.Empty;
    public string PreviousEmploymentInfo { get; set; } = string.Empty;
    public double? DegreeOfOccupation { get; set; }
    public bool OvertimeEntitled { get; set; }
    public string AgreementId { get; set; } = string.Empty;
    public string EmployeeStatus { get; set; } = string.Empty;
    public string LeavingNotificationDate { get; set; } = string.Empty;
    public int? LeavingCauseId { get; set; }
    public int? RowNo { get; set; }
    public string InitiatedBy { get; set; } = string.Empty;
    public double? CurrentDegreeOfOcupation { get; set; }
    public string CalendarStartDate { get; set; } = string.Empty;
    public int? LeavingCauseOldId { get; set; }
    public DateTime FirstEmploymentStart { get; set; }
    public DateTime LastEmploymentEnd { get; set; }
    public string EmploymentStartReason { get; set; } = string.Empty;
    public string EmploymentEndReason { get; set; } = string.Empty; 
}