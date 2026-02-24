using System.Text.Json.Serialization;

namespace IFS.Service.Domain.Models.IFSModels.WorkTask;

public class JtTaskSalesLinesModel
{
    [JsonPropertyName("@odata.etag")]
    public string odataetag { get; set; }
    public string luname { get; set; }
    public string keyref { get; set; }
    public string Objgrants { get; set; }
    public int? SalesLineSeq { get; set; }
    public int? TaskSeq { get; set; }
    public int? ParentSalesLineSeq { get; set; }
    public bool? ManuallyAdded { get; set; }
    public string CreatedBy { get; set; }
    public DateTime? CreatedDate { get; set; }
    public string ModifiedBy { get; set; }
    public DateTime? ModifiedDate { get; set; }
    public double? Qty { get; set; }
    public int? InvoicedCost { get; set; }
    public int? InvoicedSalesPrice { get; set; }
    public int? WoNo { get; set; }
    public int? PlanLineNo { get; set; }
    public string SalesPartSite { get; set; }
    public string SalesPartNo { get; set; }
    public string LineDescription { get; set; }
    public string PriceSourceDb { get; set; }
    public string PriceSourceId { get; set; }
    public int? BasePrice { get; set; }
    public int? SalesPrice { get; set; }
    public double? QtyToInvoice { get; set; }
    public string PriceListNo { get; set; }
    public int? CurrencyRate { get; set; }
    public int? Discount { get; set; }
    public int? Markup { get; set; }
    public int? RevenuePercent { get; set; }
    public string CurrencyCode { get; set; }
    public string PriceEffectiveDate { get; set; }
    public string ConditionCode { get; set; }
    public string Owner { get; set; }
    public string CustomerNo { get; set; }
    public int? InvoiceId { get; set; }
    public int? InvoiceItemId { get; set; }
    public int? NoteId { get; set; }
    public int? ServiceInvoiceId { get; set; }
    public int? InvoiceLineSeq { get; set; }
    public string Company { get; set; }
    public string BaseCurrency { get; set; }
    public double? SalesPriceAmountBase { get; set; }
    public double? SalesPriceAmountCurr { get; set; }
    public string PriceSource { get; set; }
    public bool? DocumentText { get; set; }
    public int? PrelInvoiceNo { get; set; }
    public string InvoiceNo { get; set; }
    public string ExtractedInvoiceNo { get; set; }
    public double? Cost { get; set; }
    public double? CostAmount { get; set; }
    public int? InvSalesPriceAmountCurr { get; set; }
    public string PartOwnershipDb { get; set; }
    public string SalesPriceGroupId { get; set; }
    public int? AllowedToCredit { get; set; }
    public string TransStatus { get; set; }
    public string ReportComment { get; set; }
    public string CustOrderNo { get; set; }
    public string CustOrderLineNo { get; set; }
    public string CCodeB { get; set; }
    public string CCodeC { get; set; }
    public string CCodeD { get; set; }
    public string CCodeG { get; set; }
    public string CScenario { get; set; }
    public string CPCode { get; set; }
    public string CInvoiceType { get; set; }
    public string CInternalCustomer { get; set; }
    public string CFixedPrice { get; set; }
    public string CIntegrationId { get; set; }
    public string Objstate { get; set; }
    public string CostType { get; set; }
    public string OriginatingSource { get; set; }
    public string PartOwnership { get; set; }
}
