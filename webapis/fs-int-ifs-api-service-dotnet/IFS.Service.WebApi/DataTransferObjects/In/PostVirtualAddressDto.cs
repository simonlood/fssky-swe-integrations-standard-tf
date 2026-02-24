namespace IFS.Service.WebApi.DataTransferObjects.In;

public record PostVirtualAddressDto(
    string NewEmploymentObjkey,
    string AddressValidFrom,
    string AddressValidTo,
    string AddressId,
    string Country,
    string AddressOne,
    string ZipCode,
    string CityCode,
    string? WorkMobile,
    string? WorkEmail,
    string? HomePhone,
    string? HomeEmail);

