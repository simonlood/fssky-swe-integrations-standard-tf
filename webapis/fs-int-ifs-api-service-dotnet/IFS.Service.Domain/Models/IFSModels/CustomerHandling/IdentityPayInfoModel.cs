using System.Text.Json.Serialization;

namespace IFS.Service.Domain.Models.IFSModels.CustomerHandling;

public class IdentityPayInfoModel
{

    [JsonPropertyName("@odata.etag")]
    public string odataetag { get; set; }
    public string luname { get; set; } = string.Empty;
    public string keyref { get; set; } = string.Empty;
    public string Objgrants { get; set; } = string.Empty;
    public string Company { get; set; } = string.Empty;
    public string Identity { get; set; } = string.Empty;
    public int? Priority { get; set; }
    public string BlockedForPayment { get; set; } = string.Empty;
    public string OtherPayeeIdentity { get; set; } = string.Empty;
    public string InterestTemplate { get; set; } = string.Empty;
    public string ReminderTemplate { get; set; } = string.Empty;
    public int? PaymentDelay { get; set; }
    public int? AmountTolerance { get; set; }
    public int? PercentTolerance { get; set; }
    public int? DiscDaysTolerance { get; set; }
    public bool? NettingAllowed { get; set; }
    public int? FormatNo { get; set; }
    public string DeductionGroup { get; set; } = string.Empty;
    public string CorporationId { get; set; } = string.Empty;
    public string MemberId { get; set; } = string.Empty;
    public bool SendReminderToPayer { get; set; }
    public bool SendInterestInvToPayer { get; set; }
    public string RuleId { get; set; } = string.Empty;
    public string TemplateId { get; set; } = string.Empty;
    public bool? SendStmtOfAccToPayer { get; set; }
    public string ArContact { get; set; } = string.Empty;
    public int? CommId { get; set; }
    public bool? DefaultPaymentMethod { get; set; }
    public string CustomerId { get; set; } = string.Empty;
    public string SupplierId { get; set; } = string.Empty;
    public int? NextPaymentMatchingId { get; set; }
    public bool? IsOneInvPerPay { get; set; }
    public string Value { get; set; } = string.Empty;
    public bool? IsOneInvPerPayDb { get; set; }
    public string OtherPayerDeductionGroup { get; set; } = string.Empty;
    public string OtherPayerDeductionGroupDesc { get; set; } = string.Empty;
    public string OtherPayerCorporationId { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public bool? OneTimeCustomer { get; set; }
    public string ToleranceCurrency { get; set; } = string.Empty;
    public string OldReminderTemplate { get; set; } = string.Empty;
    public string ChangedReminderTemplate { get; set; } = string.Empty;
    public string Cf_C_Iban { get; set; } = string.Empty;
    public string Cf_C_Konto_Bg { get; set; } = string.Empty;
    public string Cf_C_Konto_Pg { get; set; } = string.Empty;
    public bool? Cf_Invoice_Factoring { get; set; }
    public string PartyType { get; set; } = string.Empty;
    public string PaymentAdvice { get; set; } = string.Empty;
    public string PaymentReceiptType { get; set; } = string.Empty;
    public string CheckRecipient { get; set; } = string.Empty;
    public string OutputMedia { get; set; } = string.Empty;
    public string CustomerCategory { get; set; } = string.Empty;
}
