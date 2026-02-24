using System.Text.Json.Serialization;

namespace IFS.Service.Domain.Models.IFSModels.NewEmployeeHandling;

public class WorkLocationModel
{
    [JsonPropertyName("@odata.etag")]
    public string Odataetag { get; set; } = string.Empty;
    public string luname { get; set; } = string.Empty;
    public string keyref { get; set; } = string.Empty;
    public string Objkey { get; set; } = string.Empty;
    public string ParentObjkey { get; set; } = string.Empty;
    public DateTime? Objmodified { get; set; }
    public string ObjCreatedBy { get; set; } = string.Empty;
    public string CompanyId { get; set; } = string.Empty;
    public string EmpNo { get; set; } = string.Empty;
    public string CompanyOffice { get; set; } = string.Empty;
    public string CategoryId { get; set; } = string.Empty;
    public string AddressId { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public string Address1 { get; set; } = string.Empty;
    public string Address2 { get; set; } = string.Empty;
    public string Address3 { get; set; } = string.Empty;
    public string Address4 { get; set; } = string.Empty;
    public string Address5 { get; set; } = string.Empty;
    public string Address6 { get; set; } = string.Empty;
    public string ZipCode { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string State { get; set; } = string.Empty;
    public string County { get; set; } = string.Empty;
    public DateTime? WorkLocationValidFrom { get; set; }
    public DateTime? WorkLocationValidTo { get; set; }
    public string Notes { get; set; } = string.Empty;
}