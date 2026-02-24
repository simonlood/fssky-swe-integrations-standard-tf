using System.Text.Json.Serialization;

namespace IFS.Service.Domain.Models.IFSModels.PersonnelPrivateFile;

public class EmpScheduleModel
{
    [JsonPropertyName("@odata.etag")]
    public string Odataetag { get; set; } = string.Empty;
    public string luname { get; set; } = string.Empty;
    public string keyref { get; set; } = string.Empty;
    public string Objgrants { get; set; } = string.Empty;
    public string CompanyId { get; set; } = string.Empty;
    public string EmpNo { get; set; } = string.Empty;
    public DateTime ValidFrom { get; set; }
    public DateTime ValidTo { get; set; }
    public string WageClass { get; set; } = string.Empty;
    public string DaySchedCode { get; set; } = string.Empty;
    public string ScheduleTypeDb { get; set; } = string.Empty;
    public string Shift { get; set; } = string.Empty;
    public string ShiftValidFrom { get; set; } = string.Empty;
    public int? StartSeqNo { get; set; }
    public string IncrementSchedCode { get; set; } = string.Empty;
    public string EmergencySchedCode { get; set; } = string.Empty;
    public string RuleType { get; set; } = string.Empty;
    public string NormalHoursGeneration { get; set; } = string.Empty;
    public string PubHolCompSchedCode { get; set; } = string.Empty;
    public bool OvertimeEntitled { get; set; }
    public string SelectionGroup { get; set; } = string.Empty;
    public int? IncStartSeqNo { get; set; }
    public string IncrementShift { get; set; } = string.Empty;
    public string IncShiftValidFrom { get; set; } = string.Empty;
    public bool Exist { get; set; }
    public string ModifiedDt { get; set; } = string.Empty;
    public string DlgObjid { get; set; } = string.Empty;
    public string DlgObjversion { get; set; } = string.Empty;
    public string FlexibleWorkTime { get; set; } = string.Empty;
    public string TimrepTimeBase { get; set; } = string.Empty;

}