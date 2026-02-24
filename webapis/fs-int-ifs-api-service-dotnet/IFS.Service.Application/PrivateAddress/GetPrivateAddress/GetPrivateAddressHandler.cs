using IFS.Service.Application.Common.Interfaces.Repositories;
using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Identifiers;
using IFS.Service.Domain.Models.IFSModels.PersonnelFileHandling;
using MediatR;

namespace IFS.Service.Application.PrivateAddress.GetPrivateAddress;

public sealed class GetPrivateAddressHandler(IPrivateAddressHandlingRepository privateAddressHandlingRepository)
    : IRequestHandler<GetPrivateAddressRequest, Result<PersonnelFileModel>>
{
    private readonly IPrivateAddressHandlingRepository _privateAddressHandlingRepository = privateAddressHandlingRepository;
    public async Task<Result<PersonnelFileModel>> Handle(
        GetPrivateAddressRequest request, 
        CancellationToken cancellationToken)
    {
        var empPrivateAddress = await _privateAddressHandlingRepository.GetPrivateAddress(
            EmployeeNumber.Create(request.EmpNo),
            CompanyId.Create(request.CompanyId));

        // error
        if (empPrivateAddress.IsFailure)
        {
            return Result<PersonnelFileModel>.Failure(empPrivateAddress.Error);
        }

        return Result<PersonnelFileModel>.Success(empPrivateAddress.Value);

    }
}
