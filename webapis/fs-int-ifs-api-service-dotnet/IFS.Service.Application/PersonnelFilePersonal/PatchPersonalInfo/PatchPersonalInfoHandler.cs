using IFS.Service.Application.Common.Helpers;
using IFS.Service.Application.Common.Interfaces.Repositories;
using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Identifiers;
using IFS.Service.Domain.Models.IFSModels.PersonnelFileHandling;
using MediatR;

namespace IFS.Service.Application.PersonnelFilePersonal.PatchPersonalInfo;

public sealed class PatchPersonalInfoHandler(
    IPrivateAddressHandlingRepository privateAddressHandlingRepository,
    IPersonnelFilePersonalRepository personnelFilePersonalRepository)
    : IRequestHandler<PatchPersonalInfoRequest, Result<PersonnelFileModel>>
{
    private readonly IPersonnelFilePersonalRepository _personnelFilePersonalRepository = personnelFilePersonalRepository;
    private readonly IPrivateAddressHandlingRepository _privateAddressHandlingRepository = privateAddressHandlingRepository;
    public async Task<Result<PersonnelFileModel>> Handle(
        PatchPersonalInfoRequest request,
        CancellationToken cancellationToken)
    {
        // Check if employee exists
        var privateFile = await _privateAddressHandlingRepository.GetPrivateAddress(
             EmployeeNumber.Create(request.EmpNo),
             CompanyId.Create(request.CompanyId));

        // error
        if (privateFile.IsFailure)
        {
            return Result<PersonnelFileModel>.Failure(privateFile.Error);
        }

        // Update employee personal file
        string payload = await JsonHelper.SerializeFromClassAsync(new
        {
            request.FirstName, // updates
            request.LastName, // updates
            request.IntDisplayName, // nothing 
            request.ExtDisplayName,  // nothing
            request.GenderId,  // nothing 
            request.InsuranceId, // updates
            request.DateOfBirth // updates
        });

        var updatedFile = await _personnelFilePersonalRepository.PatchPersonalFile(
            payload,
            request.EmpNo,
            request.CompanyId,
            privateFile.Value.Odataetag);

        // error
        if (updatedFile.IsFailure)
        {
            return Result<PersonnelFileModel>.Failure(updatedFile.Error);
        }

        // get update personal file
        var updatedPrivateFile = await _privateAddressHandlingRepository.GetPrivateAddress(
            EmployeeNumber.Create(request.EmpNo),
            CompanyId.Create(request.CompanyId));

        // error
        if (updatedPrivateFile.IsFailure)
        {
            return Result<PersonnelFileModel>.Failure(updatedFile.Error);
        }

        return Result<PersonnelFileModel>.Success(updatedPrivateFile.Value);
    }
}
