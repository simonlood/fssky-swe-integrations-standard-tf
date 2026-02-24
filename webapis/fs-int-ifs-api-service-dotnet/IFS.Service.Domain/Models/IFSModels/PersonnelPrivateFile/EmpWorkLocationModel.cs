using System.Text.Json.Serialization;

namespace IFS.Service.Domain.Models.IFSModels.PersonnelPrivateFile;

public class EmpWorkLocationModel
{
    [JsonPropertyName("@odata.etag")]
    public string Odataetag { get; set; } = string.Empty;
    public string luname { get; set; } = string.Empty;
    public string keyref { get; set; } = string.Empty;
    public string Objgrants { get; set; } = string.Empty;
    public int SeqNo { get; set; } 
    public string CompanyId { get; set; } = string.Empty;
    public string EmpNo { get; set; } = string.Empty;
    public string CategoryId { get; set; } = string.Empty;
    public string CompanyOffice { get; set; } = string.Empty;
    public DateTime? ValidFrom { get; set; }
    public DateTime? ValidTo { get; set; } 
    public string Notes { get; set; } = string.Empty;
    public string AddressId { get; set; } = string.Empty;
    public string ZipCode { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string State { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public string FullAddress { get; set; } = string.Empty;
    public string CardAddressLine1 { get; set; } = string.Empty;
    public string CardAddressLine2 { get; set; } = string.Empty;
    public string CardAddressLine3 { get; set; } = string.Empty;
    public bool ValidData { get; set; }
    public bool DefaultSearchValue { get; set; }
    public bool DefaultOtherSearchValue { get; set; }
}