namespace IFS.Service.Domain.Models.IFSModels.CustomerInvoiceAnalysis
{
    public class OutgoingInvoiceModel
    {
        public string luname { get; set; } = string.Empty;
        public string keyref { get; set; } = string.Empty;
        public string InvoiceType { get; set; } = string.Empty;
        public string Identity { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string SeriesId { get; set; } = string.Empty;
        public string InvoiceNo { get; set; } = string.Empty;
        public string Currency { get; set; } = string.Empty;
        public double? GrossAmount { get; set; }
        public double? NetAmount { get; set; }
        public double? VatAmount { get; set; }
        public DateTime? InvoiceDate { get; set; }
        public DateTime? DeliveryDate { get; set; }
        public DateTime? PayTermBaseDate { get; set; }
        public string PayTermId { get; set; } = string.Empty;
        public DateTime? DueDate { get; set; }
        public string DeliveryAddressId { get; set; } = string.Empty;
        public int? CurrRate { get; set; }
        public int? TaxCurrRate { get; set; }
        public string RefInvoiceNo { get; set; } = string.Empty;
        public string SeriesReference { get; set; } = string.Empty;
        public string NumberReference { get; set; } = string.Empty;
        public string CustomerReference { get; set; } = string.Empty;
        public string VoucherTypeRef { get; set; } = string.Empty;
        public int? VoucherNoRef { get; set; }
        public DateTime? VoucherDateRef { get; set; }
        public int? AccountingYearRef { get; set; }
        public int? AccountingPeriodRef { get; set; }
        public string Period { get; set; } = string.Empty;
        public string DeductionGroup { get; set; } = string.Empty;
        public double? DeductionAmount { get; set; }
        public string WayPayId { get; set; } = string.Empty;
        public string PayerIdentity { get; set; } = string.Empty;
        public string LanguageCode { get; set; } = string.Empty;
        public string MediaCode { get; set; } = string.Empty;
        public string Branch { get; set; } = string.Empty;
        public string CustomerBranch { get; set; } = string.Empty;
        public string SendStatus { get; set; } = string.Empty;
        public string TaxInvoiceSeriesId { get; set; } = string.Empty;
        public string TaxInvoiceNumber { get; set; } = string.Empty;
        public DateTime? TaxInvoiceDate { get; set; } 
        public bool? AffLinePost { get; set; }
        public string CodeA { get; set; } = string.Empty;
        public string CodeB { get; set; } = string.Empty;
        public string CodeC { get; set; } = string.Empty;
        public string CodeD { get; set; } = string.Empty;
        public string CodeE { get; set; } = string.Empty;
        public string CodeF { get; set; } = string.Empty;
        public string CodeG { get; set; } = string.Empty;
        public string CodeH { get; set; } = string.Empty;
        public string CodeI { get; set; } = string.Empty;
        public string CodeJ { get; set; } = string.Empty;
        public int? ProjectActivityId { get; set; }
        public string Posted { get; set; } = string.Empty;
        public string Cash { get; set; } = string.Empty;
        public int? DivFactor { get; set; }
        public string VouDate { get; set; } = string.Empty;
        public string Company { get; set; } = string.Empty;
        public int? InvoiceId { get; set; }
        public string FinallyPosted { get; set; } = string.Empty;
        public string NcfReference { get; set; } = string.Empty;
        public string PrelimInvoiceNo { get; set; } = string.Empty;
        public string SelfBillingRef { get; set; } = string.Empty;
        public string Creator { get; set; } = string.Empty;
        public int? CorrectionInvoiceId { get; set; }
        public string CreatorsReference { get; set; } = string.Empty;
        public string AdditionalReference { get; set; } = string.Empty;
        public string CorrectionReasonId { get; set; } = string.Empty;
        public string CorrectionReason { get; set; } = string.Empty;
        public string CorrectionReasonRef { get; set; } = string.Empty;
        public string InvoiceTextId { get; set; } = string.Empty;
        public string InvoiceText { get; set; } = string.Empty;
        public string InvoiceTextRef { get; set; } = string.Empty;
        public bool? CorrectionInvoice { get; set; }
        public bool? CorrectionExists { get; set; }
        public bool? AdvInv { get; set; }
        public bool? Notes { get; set; }
        public string InvoiceAddressId { get; set; } = string.Empty;
        public int? PrevCorrInvId { get; set; }
        public string ReportAndWithhold { get; set; } = string.Empty;
        public string TaxLiability { get; set; } = string.Empty;
        public int? InvoiceVersion { get; set; }
        public int? PayledInstalledNum { get; set; }
        public string CustGroup { get; set; } = string.Empty;
        public string LayoutId { get; set; } = string.Empty;
        public int? InvoiceOriginalResultKey { get; set; }
        public double? Cf_Clt_Remaining_Amount { get; set; }
        public string TransferStatus { get; set; } = string.Empty;
        public string Objstate { get; set; } = string.Empty;
        public string PartyType { get; set; } = string.Empty;
    }
}
  

/*
*/

