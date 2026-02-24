using IFS.Service.Application.Common.Interfaces.Repositories;
using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Identifiers;
using IFS.Service.Domain.Models.IFSModels.PersonnelFileHandling;
using MediatR;

namespace IFS.Service.Application.PersonnelFile.GetCompWorkLoc;

public sealed class GetCompWorkLocationHandler(IPersonnelFileRepository personnelFileRepository)
    : IRequestHandler<GetCompWorkLocationRequest, Result<CompanyWorkLocationModel>>
{
    private readonly IPersonnelFileRepository _personnelFileRepository = personnelFileRepository;
    public async Task<Result<CompanyWorkLocationModel>> Handle(
        GetCompWorkLocationRequest request,
        CancellationToken cancellationToken)
    {
        var companyWorkLocation = await _personnelFileRepository.GetCompanyWorkLocation(
            CompanyId.Create(request.CompanyId),
            CompanyOffice.Create(request.CompanyOffice));

        // return error
        if (companyWorkLocation.IsFailure)
        {
            return Result<CompanyWorkLocationModel>.Failure(companyWorkLocation.Error);
        }

        return Result<CompanyWorkLocationModel>.Success(companyWorkLocation.Value);
    }
}
