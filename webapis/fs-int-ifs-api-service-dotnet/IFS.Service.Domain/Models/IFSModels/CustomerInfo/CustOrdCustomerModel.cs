using System.Text.Json.Serialization;

namespace IFS.Service.Domain.Models.IFSModels.CustomerInfo;

public class CustOrdCustomerModel
{
    [JsonPropertyName("@odata.etag")]
    public string odataetag { get; set; }
    public string luname { get; set; } = string.Empty;
    public string keyref { get; set; } = string.Empty;
    public string Objgrants { get; set; } = string.Empty;
    public string CustomerNo { get; set; } = string.Empty;
    public string CustRef { get; set; } = string.Empty;
    public string EdiAuthorizeCode { get; set; } = string.Empty;
    public string EdiSite { get; set; } = string.Empty;
    public string CreditControlGroupId { get; set; } = string.Empty;
    public int? Priority { get; set; }
    public string CustGrp { get; set; } = string.Empty;
    public string CustomerGroupDescription { get; set; } = string.Empty;
    public string CustomerNoPay { get; set; } = string.Empty;
    public string CustomerNoPayName { get; set; } = string.Empty;
    public string CustPriceGroupId { get; set; } = string.Empty;
    public string CustPriceGroupDescription { get; set; } = string.Empty;
    public string MarketCode { get; set; } = string.Empty;
    public string MarketCodeDesc { get; set; } = string.Empty;
    public string DiscountType { get; set; } = string.Empty;
    public string DiscountTypeDescription { get; set; } = string.Empty;
    public int? Discount { get; set; }
    public string CreditCtrlGroupDesc { get; set; } = string.Empty;
    public string CurrencyCode { get; set; } = string.Empty;
    public int? MinSalesAmount { get; set; }
    public bool? QuickRegisteredCustomerDb { get; set; }
    public string QuickRegisteredCustomer { get; set; } = string.Empty;
    public string TemplateCustomerDesc { get; set; } = string.Empty;
    public string Hierarchy { get; set; } = string.Empty;
    public int? HierarchyLevel { get; set; }
    public bool? AdvInvFullPay { get; set; }
    public bool? ReceivePackSizeChgDb { get; set; }
    public bool? CrStopDb { get; set; }
    public string CrStop { get; set; } = string.Empty;
    public string SalesmanCode { get; set; } = string.Empty;
    public bool? CommissionReceiverDb { get; set; }
    public string CommissionReceiver { get; set; } = string.Empty;
    public bool? CustPartOwnerTransferDb { get; set; }
    public string CustPartOwnerTransfer { get; set; } = string.Empty;
    public int? CyclePeriod { get; set; }
    public string LastIvcDate { get; set; } = string.Empty;
    public string AcquisitionSite { get; set; } = string.Empty;
    public string OrderId { get; set; } = string.Empty;
    public string ForwardAgentId { get; set; } = string.Empty;
    public string DateDel { get; set; } = string.Empty;
    public bool? ConfirmDeliveries { get; set; }
    public bool? CheckSalesGrpDelivConfDb { get; set; }
    public string CheckSalesGrpDelivConf { get; set; } = string.Empty;
    public string TemplateId { get; set; } = string.Empty;
    public bool? DocumentText { get; set; }
    public bool? SummarizedSourceLinesDb { get; set; }
    public string SummarizedSourceLines { get; set; } = string.Empty;
    public bool? SummarizedFreightChargesDb { get; set; }
    public string SummarizedFreightCharges { get; set; } = string.Empty;
    public bool? PrintAmountsInclTax { get; set; }
    public string PrintControlCode { get; set; } = string.Empty;
    public int? NoDelnoteCopies { get; set; }
    public string CustomerId { get; set; } = string.Empty;
    public bool? EmailOrderConf { get; set; }
    public bool? EmailInvoice { get; set; }
    public string EdiAutoApprovalUser { get; set; } = string.Empty;
    public bool? SendChangeMessageDb { get; set; }
    public string SendChangeMessage { get; set; } = string.Empty;
    public bool? AutoDespatchAdvSend { get; set; }
    public bool? MulTierDelNotificationDb { get; set; }
    public string MulTierDelNotification { get; set; } = string.Empty;
    public bool? RecAdvAutoMatching { get; set; }
    public string RecAdvAutoApprovalUser { get; set; } = string.Empty;
    public bool? RecAdvAutoMatchDiff { get; set; }
    public string SbiAutoApprovalUser { get; set; } = string.Empty;
    public bool? UpdatePriceFromSbiDb { get; set; }
    public string UpdatePriceFromSbi { get; set; } = string.Empty;
    public string NoteText { get; set; } = string.Empty;
    public int? NoteId { get; set; }
    public bool? AllowAutoSubOfPartsDb { get; set; }
    public bool? B2bAutoCreateCoFromSq { get; set; }
    public bool? PayledInstaled { get; set; }
    public bool? PayledInstalled { get; set; }
    public bool? B2bCustomer { get; set; }
    public bool? PrintWithholdingTaxDb { get; set; }
    public string InvoiceSort { get; set; } = string.Empty;
    public string EdiAutoOrderApproval { get; set; } = string.Empty;
    public string EdiAutoChangeApproval { get; set; } = string.Empty;
    public string CustPartAcqValLevel { get; set; } = string.Empty;
    public string ReplicateDocText { get; set; } = string.Empty;
    public string MatchType { get; set; } = string.Empty;
    public string HandlUnitAtCoDelivery { get; set; } = string.Empty;
    public string RecAdvMatchingOption { get; set; } = string.Empty;
    public string ReceivingAdviceType { get; set; } = string.Empty;
    public string SelfBillingMatchOption { get; set; } = string.Empty;
    public string ReleaseInternalOrder { get; set; } = string.Empty;
    public string BackorderOption { get; set; } = string.Empty;
    public string PrintDeliveredLines { get; set; } = string.Empty;
    public string TemplateCustomer { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string OrderConfFlag { get; set; } = string.Empty;
    public string PackListFlag { get; set; } = string.Empty;    
}
