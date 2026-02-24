using IFS.Service.Application.Common.Helpers;
using IFS.Service.Application.Common.Interfaces.Repositories;
using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Identifiers;
using IFS.Service.Domain.Models.IFSModels.PersonnelFileHandling;
using MediatR;

namespace IFS.Service.Application.PrivateAddress.PostPrivateAddress;

public class PostPrivateAddressHandler(IPrivateAddressHandlingRepository privateAddressHandlingRepository)
    : IRequestHandler<PostPrivateAddressRequest, Result<PersonnelFileModel>>
{
    private readonly IPrivateAddressHandlingRepository _privateAddressHandlingRepository = privateAddressHandlingRepository;
    public async Task<Result<PersonnelFileModel>> Handle(
        PostPrivateAddressRequest request,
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
            PersonId = request.EmpNo,
            request.AddressId,
            request.Address1,
            request.ZipCode,
            request.Country,
            City = request.CityCode,
            ValidFrom = request.DateFrom,
            ValidTo = request.DateTo,
        });

        var updatedPrivateAddress = await _privateAddressHandlingRepository.PostPrivateAddress(
            payload,
            privateFile.Value.Odataetag);

        // error
        if (updatedPrivateAddress.IsFailure)
        {
            return Result<PersonnelFileModel>.Failure(updatedPrivateAddress.Error);
        }

        /* Need to return something different here this does not reflect changes posted. */

        // get update personal file
        var updateFile = await _privateAddressHandlingRepository.GetPrivateAddress(
            EmployeeNumber.Create(request.EmpNo),
            CompanyId.Create(request.CompanyId));

        // error
        if (updateFile.IsFailure)
        {
            return Result<PersonnelFileModel>.Failure(updateFile.Error);
        }

        return Result<PersonnelFileModel>.Success(updateFile.Value);
    }
}
