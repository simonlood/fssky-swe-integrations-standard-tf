namespace IFS.Service.Domain.Models.IFSModels.NewEmployeeHandling;

public class VirtualAddressModel
{
    public string ParentObjkey { get; set; } = string.Empty;
    public string ObjCreatedBy { get; set; } = string.Empty;
    public string AssistantType { get; set; } = string.Empty;
    public string Objkey {  get; set; } = string.Empty;
    public string OldObjkey { get; set; } = string.Empty;
    public string OldParentObjkey { get; set; } = string.Empty;
    public string CompanyId { get; set; } = string.Empty;
    public string EmpNo { get; set; } = string.Empty;
    public string NewEmploymentObjkey { get; set; } = string.Empty;
    public string AddressId { get; set; } = string.Empty;
    public DateTime? AddressValidFrom { get; set; }
    public DateTime? AddressValidTo { get; set; }
    public string Country { get; set; } = string.Empty;
    public string CountryName { get; set; } = string.Empty;
    public string VisibleAddress1 { get; set; } = string.Empty;
    public string VisibleAddress2 { get; set; } = string.Empty;
    public string VisibleZipCode { get; set; } = string.Empty;
    public string VisibleCity { get; set; } = string.Empty;
    public string VisibleState { get; set; } = string.Empty;
    public string VisibleCounty { get; set; } = string.Empty;
    public string VisibleCountryCode { get; set; } = string.Empty;
    public string VisibleAddress3 { get; set; } = string.Empty;
    public string VisibleAddress4 { get; set; } = string.Empty;
    public string VisibleAddress5 { get; set; } = string.Empty;
    public string VisibleAddress6 { get; set; } = string.Empty;
    public string DetailedAddressAvailable { get; set; } = string.Empty;
    public string AddressOne { get; set; } = string.Empty;
    public string AddressTwo { get; set; } = string.Empty;
    public string AddressThree { get; set; } = string.Empty;
    public string AddressFour { get; set; } = string.Empty;
    public string AddressFive { get; set; } = string.Empty;
    public string AddressSix { get; set; } = string.Empty;
    public string ZipCode { get; set; } = string.Empty;
    public string CityCode { get; set; } = string.Empty;
    public string StateCode { get; set; } = string.Empty;
    public string CountyCode { get; set; } = string.Empty;
    public string WorkPhone { get; set; } = string.Empty;
    public string WorkMobile { get; set; } = string.Empty;
    public string WorkEmail { get; set; } = string.Empty;
    public string HomePhone { get; set; } = string.Empty;
    public string HomeEmail { get; set; } = string.Empty;
    public string Street { get; set; } = string.Empty;
    public string HouseNo { get; set; } = string.Empty;
    public string Community { get; set; } = string.Empty;
    public string District { get; set; } = string.Empty;
    public string DefaultTypeRec { get; set; } = string.Empty;
    public string TypeRec { get; set; } = string.Empty;
}