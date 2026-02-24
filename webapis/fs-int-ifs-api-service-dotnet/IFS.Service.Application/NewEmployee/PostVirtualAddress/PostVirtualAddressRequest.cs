using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Models.IFSModels.NewEmployeeHandling;
using MediatR;

namespace IFS.Service.Application.NewEmployee.PostVirtualAddress;

public record PostVirtualAddressRequest(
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
    string? HomeEmail) : IRequest<Result<VirtualAddressModel>>;