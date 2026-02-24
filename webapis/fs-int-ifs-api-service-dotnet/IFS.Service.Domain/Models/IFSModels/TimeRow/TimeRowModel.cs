using System.Text.Json.Serialization;

namespace IFS.Service.Domain.Models.IFSModels.TimeRow;

public class TimeRowModel
{
    [JsonPropertyName("@odata.etag")]
    public string OdataEtag { get; set; } = string.Empty;
    public string luname { get; set; } = string.Empty;
    public string keyref { get; set; } = string.Empty;
    public string Objgrants { get; set; } = string.Empty;
    public int? TaskSeq { get; set; }
    public string Company { get; set; } = string.Empty;
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? CreatedDate { get; set; }
    public DateTime? TransactionDate { get; set; }
    public string AuthorizedBy { get; set; } = string.Empty;
    public DateTime? AuthorizedDate { get; set; }
    public double? Quantity { get; set; }
    public string UnitCode { get; set; } = string.Empty;
    public double? CostAmount { get; set; }
    public int? OverHeadCost { get; set; }
    public int? ResourceSeq { get; set; }
    public string Objstate { get; set; } = string.Empty;
    public string OrganizationId { get; set; } = string.Empty;
    public string TaskMaintOrg { get; set; } = string.Empty;
    public string OrganizationSite { get; set; } = string.Empty;
    public string CostCategoryId { get; set;} = string.Empty;
    public string Site { get; set; } = string.Empty;
    public string TaskMaintOrgSite { get; set; } = string.Empty;
    public string TimeTypeId { get; set; } = string.Empty;
    public int? TaskResourceSeq { get; set; }   
    public int? ExecutionInstanceSeq { get; set; }
    public string ManuallyReleaseWip { get; set; } = string.Empty;
    public string TaskDescription { get; set; } = string.Empty;
    public string ResourceId { get; set; } = string.Empty;
    public string EmployeeId { get; set; } = string.Empty;
    public string ResourceGroup { get; set; } = string.Empty;
    public int? ResourceGroupSeq { get; set; }
    public string ReportComment { get; set; } = string.Empty;
    public int? TaskCostLineSeq { get; set; }
    public int? TransactionId { get; set; }
    public string State { get; set; } = string.Empty;
    public string EmployeeName { get; set; } = string.Empty;
    public string DemandType { get; set; } = string.Empty;
    public string TransactionType { get; set; } = string.Empty;
    public string CIntegrationId { get; set; } = string.Empty;
}