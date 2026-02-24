using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Models.IFSModels.PersonnelFileHandling;
using MediatR;

namespace IFS.Service.Application.PrivateAddress.GetPrivateAddress;

public record GetPrivateAddressRequest(
    string EmpNo,
    string CompanyId) : IRequest<Result<PersonnelFileModel>>;
