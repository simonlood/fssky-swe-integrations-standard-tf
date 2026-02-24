namespace IFS.Service.Domain.Models.IFSModels.ServiceContract;

public class CustomerOnServiceContractModel
{
    public string CustomerId { get; set; }
    public string Name { get; set; }
    public string CreationDate { get; set; }
    public string AssociationNo { get; set; }
    public string Party { get; set; }
    public bool? DefaultDomain { get; set; }
    public string DefaultLanguage { get; set; }
    public string DefaultLanguageDb { get; set; }
    public string Country { get; set; }
    public string CountryDb { get; set; }
    public string PartyType { get; set; }
    public string IdentifierRefValidation { get; set; }
    public string OneTime { get; set; }
    public string CustomerCategory { get; set; }
}
