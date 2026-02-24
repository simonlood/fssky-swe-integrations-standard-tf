namespace IFS.Service.WebApi.DataTransferObjects.Out;

public record VirtualAddressDto
{
    public string? ObjCreatedBy { get; init; }
    public string? Objkey { get; init; } 
    public string? CompanyId { get; init; } 
    public string? EmpNo { get; init; } 
    public string? NewEmploymentObjkey { get; init; } 
    public string? AddressId { get; init; }
    public DateTime? AddressValidFrom { get; init; }
    public DateTime? AddressValidTo { get; init; }
    public string? Country { get; init; } 
    public string? CountryName { get; init; }
    public string? AddressOne { get; init; }
    public string? AddressTwo { get; init; }
    public string? AddressThree { get; init; }
    public string? AddressFour { get; init; }
    public string? AddressFive { get; init; }
    public string? AddressSix { get; init; }
    public string? ZipCode { get; init; } 
    public string? CityCode { get; init; } 
    public string? StateCode { get; init; } 
    public string? CountyCode { get; init; }
    public string? WorkPhone { get; init; } 
    public string? WorkMobile { get; init; }
    public string? WorkEmail { get; init; } 
    public string? HomePhone { get; init; } 
    public string? HomeEmail { get; init; } 
    public string? Street { get; init; } 
    public string? HouseNo { get; init; } 
    public string? Community { get; init; } 
    public string? District { get; init; }
    public string? DefaultTypeRec { get; init; }
    public string? TypeRec { get; init; } 
}

