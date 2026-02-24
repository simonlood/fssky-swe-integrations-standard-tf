using System.Text.Json.Serialization;

namespace TechApp.Domain.Models;
public class PrivateContactInfoModel
{
    [JsonPropertyName("luname")]
    public string? LuName { get; set; }
    [JsonPropertyName("keyref")]
    public string? KeyRef { get; set; }
    public string? PersonId { get; set; }
    public string? Ordinal { get; set; }
    public string? Dummy { get; set; }
    public string? AddressId { get; set; }
    public string? MethodId { get; set; }
    public string? MethodName { get; set; }
    public string? CommDataRaw { get; set; }
    public string? CommName { get; set; }
    public string? CommDesc { get; set; }
    public int? CommLineId { get; set; }
    public string? CommData { get; set; }
    public DateTime? ValidFrom { get; set; }
    public DateTime? ValidTo { get; set; }
    public DateTime? AddressValidFrom { get; set; }
    public DateTime? AddressValidTo { get; set; }
    public bool? DefaultValue { get; set; }
    public bool? DefaultOtherValue { get; set; }
    public bool? ValidData { get; set; }
    public bool? DefaultFlag { get; set; }
    public string? DefaultFlagBadge { get; set; }
    public string? DefaultAddressTypes { get; set; }
    public string? OtherAddressTypes { get; set; }
}
