using System.Text.Json.Serialization;

namespace TechApp.Domain.Models;

public class JtTaskSalesLineModel
{
    [JsonPropertyName("@odata.etag")]
    public string? OdataEtag { get; set; }
    [JsonPropertyName("luname")]
    public string? LuName { get; set; }
    [JsonPropertyName("keyref")]
    public string? KeyRef { get; set; }
    public string? Objsgrants { get; set; }
    public int? SalesLineSeq { get; set; }
    public int? TaskSeq { get; set; }
    public int? WoNo { get; set; }
    public int? ParentSalesLineSeq { get; set; }
    public bool? ManuallyAdded { get; set; }
    public string? CostType { get; set; }
    public string? OriginatingSource { get; set; }
    public DateTime? CreatedDate { get; set; }
    public string? CreatedBy { get; set; }
    public string? ModifiedBy { get; set; }
    public DateTime? ModifiedDate { get; set; }
    public float? Qty { get; set; }
    public float? InvoicedSalesPrice { get; set; }
    public float? InvoiceCost { get; set; }
    public int? PlanLineNo { get; set; }
    public string? SalesPartSite { get; set; }
    public string? SalesPartNo { get; set; }
    public string? LineDescription { get; set; }
    public string? PriceSourceDb { get; set; }
    public string? PriceSourceId { get; set; }
    public float? SalesPrice { get; set; }
    public float? BasePrice { get; set; }
    public int? NoteId { get; set; }
    public float? QtyToInvoice { get; set; }
    public string? PriceListNo { get; set; }
    public float? CurrencyRate { get; set; }
    public float? Discount { get; set; }
    public float? Markup { get; set; }
    public float? RevenuePercent { get; set; }
    public string? CurrencyCode { get; set; }
    public DateTime? PriceEffectiveDate { get; set; }
    public string? ConditionCode { get; set; }
    public string? PartOwnership { get; set; }
    public string? Owner { get; set; }
    public string? CustomerNo { get; set; }
    public int? InvoiceId { get; set; }
    public int? InvoiceItemId { get; set; }
    public int? ServiceInvoiceId { get; set; }
    public int? InvoiceLineSeq { get; set; }
    public string? Company { get; set; }
    public string? BaseCurrency { get; set; }
    public float? SalesPriceAmountBase { get; set; }
    public float? SalesPriceAmountCurr { get; set; }
    public string? PriceSource { get; set; }
    public bool? DocumentText { get; set; }
    public int? PrelInvoiceNo { get; set; }
    public string? InvoiceNo { get; set; }
    public string? ExtractedInvoiceNo { get; set; }
    public float? Cost { get; set; }
    public float? CostAmount { get; set; }
    public float? InvSalesPriceAmountCurr { get; set; }
    public string? PartOwnershipDb { get; set; }
    public string? SalesPriceGroupId { get; set; }
    public int? AllowedToCredit { get; set; }
    public string? TransStatus { get; set; }
    public string? CustOrderNo { get; set; }
    public string? CustOrderLineNo { get; set; }
    public string? CCodeB { get; set; }
    public string? CCodeC { get; set; }
    public string? CCodeD { get; set; }
    public string? CCodeG { get; set; }
    public string? CScenario { get; set; }
    public string? CPCode { get; set; }
    public string? CInvoiceType { get; set; }
    public string? CInternalCustomer { get; set; }
    public string? CFixedPrice { get; set; }
    public string? CIntegrationId { get; set; }
    public string? Cf_C_Contract_Id { get; set; }
    public string? Cf_C_Cost_Center { get; set; }
    public string? Cf_C_Integration_Id { get; set; }
    public string? Cf_C_Performed_Action_Id { get; set; }
    public string? Cf_C_Sales_Integration_Id { get; set; }
    public string? Cf_C_Supplier_Id { get; set; }
    public string? Cf_C_Total_Cost { get; set; }
    public string? Cf_Prel_Invoice_State { get; set; }
    public string? Objstate { get; set; }
}
