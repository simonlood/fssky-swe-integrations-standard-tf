using System.Text.Json.Serialization;

namespace TechApp.Domain.Models;

public class PersonInfoModel
{
    [JsonPropertyName("@odata.etag")]
    public string? OdataEtag { get; set; }
    [JsonPropertyName("luname")]
    public string? LuName { get; set; }
    [JsonPropertyName("keyred")]
    public string? KeyRef { get; set; }
    public string? Objgrants { get; set; }
    public string? PersonId { get; set; }
    public string? Name { get; set; }
    public string? FirstName { get; set; }
    public string? MiddleName { get; set; }
    public string? Prefix { get; set; }
    public string? LastName { get; set; }
    public string? AlternativeName { get; set; }
    public string? BirthName { get; set; }
    public string? Alias { get; set; }
    public string? Initials { get; set; }
    public string? Title { get; set; }
    public DateTime? CreationDate { get; set; }
    public string? Party { get; set; }
    public int? PictureId { get; set; }
    public bool? Protected { get; set; }
    public bool? DefaultDomain { get; set; }
    public string? UserId { get; set; }
    public int? PictureThumbnailId { get; set; }
    public bool? Inactive { get; set; }
    public string? ContactCustomers { get; set; }
    public string? ContactSuppliers { get; set; }
    public bool? CustomerContact { get; set; }
    public bool? BlockedForUse { get; set; }
    public bool? SupplierContact { get; set; }
    public bool? BlockedForUseSupplier { get; set; }
    public bool? ValidDataProcessingPurpose { get; set; }
    public string? PersonImage { get; set; }
    public int? IsCrmInstalled { get; set; }
    public int? IsSrmInstalled { get; set; }
    public string? VisibleDataSubConstColumn { get; set; }
    public string? Objstate { get; set; }
    public string? Country { get; set; }
    public string? DefaultLanguage { get; set; }
    public string? PartyType { get; set; }
}
