using System.Text.Json.Serialization;

namespace IFS.Service.Domain.Models.IFSModels.EmploymentPeriodsHandling;

public class EmpEmployedTimeModel
{
    [JsonPropertyName("@odata.etag")]
    public string Odataetag { get; set; } = string.Empty;
    public string luname { get; set; } = string.Empty;
    public string keyref { get; set; } = string.Empty;
    public string Objgrants { get; set; } = string.Empty;
    public int? SeqNo { get; set; }
    public string CompanyId { get; set; } = string.Empty;
    public string EmpNo { get; set; } = string.Empty;
    public DateTime? DateOfEmployment { get; set; }
    public DateTime? DateOfLeaving { get; set; }
    public string EmploymentType { get; set; } = string.Empty;
    public string LeavingCauseType { get; set; } = string.Empty;
    public int? LeavingCauseId { get; set; }
    public string PreviousEmploymentInfo { get; set; } = string.Empty;
    public double? DegreeOfOccupation { get; set; }
    public bool OvertimeEntitled { get; set; }
    public string AgreementId { get; set; } = string.Empty;
    public string EmployeeStatus { get; set; } = string.Empty;
    public int? EmployeeStatusSeqNo { get; set; }
    public DateTime? LeavingNotificationDate { get; set; }
    public DateTime? ModifiedDt { get; set; }
    public int? EmploymentTypeDb { get; set; }
    public string PersonId { get; set; } = string.Empty;
    public bool? ValidData { get; set; }
    public bool? DefaultSearchValue { get; set; }
    public bool? DefaultOtherSearchValue { get; set; }
    public string EmploymentStartReason { get; set; } = string.Empty;
    public string EmploymentEndReason { get; set; } = string.Empty;
}