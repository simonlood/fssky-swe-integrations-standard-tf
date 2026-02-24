using System.Text.Json.Serialization;

namespace IFS.Service.Domain.Models.IFSModels.WorkTask;

public class JtTaskCostLineModel
{
    [JsonPropertyName("@odata.etag")]
    public string odataetag { get; set; }
    public string luname { get; set; }
    public string keyref { get; set; }
    public string Objgrants { get; set; }
    public int? TaskCostLineSeq { get; set; }
    public int? TaskSeq { get; set; }
    public int? TaskTransactionId { get; set; }
    public int? InvTransactionId { get; set; }
    public string Company { get; set; }
    public int? PlanLineNo { get; set; }
    public string TransactionSource { get; set; }
    public double? Qty { get; set; }
    public string CostType { get; set; }
    public double? CostAmount { get; set; }
    public string ReportComment { get; set; }
    public DateTime CreatedDate { get; set; }
    public int? SalesLineSeq { get; set; }
    public int? InvoiceId { get; set; }
    public int? InvoiceRowNo { get; set; }
    public int? InvoiceItemId { get; set; }
    public string UnitOfMeasure { get; set; }
    public int? ReceiptSeq { get; set; }
    public int? RentalTransactionId { get; set; }
    public int? NoteId { get; set; }
    public int? ExpenseId { get; set; }
    public int? ExpenseSeqNo { get; set; }
    public string ManualCostCode { get; set; }
    public bool? Reposting { get; set; }
    public bool? FinallyPosted { get; set; }
    public DateTime ChangedDate { get; set; }
    public double? Cost { get; set; }
    public string CostCode { get; set; }
    public bool? DocumentText { get; set; }
    public bool? ManuallyReleaseWip { get; set; }
    public bool? FinallyPostedDb { get; set; }
    public int? TransactionTransferred { get; set; }
    public string Objstate { get; set; }
    public string HasWipAccountings { get; set; }
    public string HasReportedLines { get; set; }
    public string WoNo { get; set; }
    public string CCodeB { get; set; }
    public string CCodeC { get; set; }
    public string CCodeD { get; set; }
    public string CCodeG { get; set; }
    public string CScenario { get; set; }
    public string CPCode { get; set; }
    public string CInvoiceType { get; set; }
    public string CInternalCustomer { get; set; }
    public string CFixedPrice { get; set; }
    public string CInvoiceable { get; set; }
    public string Cf_C_Voucher_No { get; set; }
}
