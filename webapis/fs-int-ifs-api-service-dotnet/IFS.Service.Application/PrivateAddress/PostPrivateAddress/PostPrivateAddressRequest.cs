using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Models.IFSModels.PersonnelFileHandling;
using MediatR;

namespace IFS.Service.Application.PrivateAddress.PostPrivateAddress;

public record PostPrivateAddressRequest(
    string EmpNo,
    string CompanyId,
    string Address1,
    string AddressId,
    string ZipCode,
    string Country,
    string CityCode,
    string DateFrom,
    string DateTo
    ) : IRequest<Result<PersonnelFileModel>>;
