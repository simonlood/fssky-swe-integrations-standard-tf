namespace IFS.Service.Domain.Models.IFSModels.EmployeeAddressInformation;

public class QryPersAddressModel
{
    public string luname { get; set; } = string.Empty;
    public string keyref { get; set; } = string.Empty;
    public string CompanyId { get; set; } = string.Empty;
    public string PersonId { get; set; } = string.Empty;
    public string EmpNo { get; set; } = string.Empty;
    public string EmployeeStatus { get; set; } = string.Empty;
    public string CompEmpActiveStatus { get; set; } = string.Empty;
    public string CompEmpPreliminaryStatus { get; set; } = string.Empty;
    public string WorkLocation { get; set; } = string.Empty;
    public string EmpCatName { get; set; } = string.Empty;
    public string PosCode { get; set; } = string.Empty;
    public string AssignmentType { get; set; } = string.Empty;
    public string OrgCode { get; set; } = string.Empty;
    public string JobId { get; set; } = string.Empty;
    public string JobTitle { get; set; } = string.Empty;
    public bool Protected { get; set; }
    public string Address { get; set; } = string.Empty;
    public DateTime? ValidFrom { get; set; }
    public DateTime? ValidTo { get; set; }
    public bool DetailAddress { get; set; }
    public string AddressId { get; set; } = string.Empty;
    public string Address1 { get; set; } = string.Empty;
    public string Address2 { get; set; } = string.Empty;
    public string Address3 { get; set; } = string.Empty;
    public string Address4 { get; set; } = string.Empty;
    public string Address5 { get; set; } = string.Empty;
    public string Address6 { get; set; } = string.Empty;
    public string ZipCode { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public string CountryDb { get; set; } = string.Empty;
    public string State { get; set; } = string.Empty;
    public string Street { get; set; } = string.Empty;
    public string HouseNo { get; set; } = string.Empty;
    public string FlatNo { get; set; } = string.Empty;
    public string Community { get; set; } = string.Empty;
    public string District { get; set; } = string.Empty;
    public bool? Visit { get; set; }
    public bool? Home { get; set; }
    public bool? Correspondence { get; set; }
    public bool? Residence { get; set; }
    public bool? Tax { get; set; }
    public bool? WorkType { get; set; }
}