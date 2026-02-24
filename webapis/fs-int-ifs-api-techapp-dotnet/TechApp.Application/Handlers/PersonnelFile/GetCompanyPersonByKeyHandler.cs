using MediatR;
using TechApp.Application.Common.Interfaces;
using TechApp.Application.Requests.PersonnelFile;
using TechApp.Domain.Abstractions;
using TechApp.Domain.Models;

namespace TechApp.Application.Handlers.PersonnelFile;

public sealed class GetCompanyPersonByKeyHandler : IRequestHandler<GetCompanyPersonByKeyRequest, Result<CompanyPersonModel>>
{
    private readonly IPersonnelFileEmployementsHandlingRepository _personnelFileRepository;

    public GetCompanyPersonByKeyHandler(IPersonnelFileEmployementsHandlingRepository personnelFileRepository)
    {
        _personnelFileRepository = personnelFileRepository;
    }

    public async Task<Result<CompanyPersonModel>> Handle(GetCompanyPersonByKeyRequest request, CancellationToken cancellationToken)
    {
        var companyPersonResult = await _personnelFileRepository.GetCompanyPersonByKey(request.CompanyId, request.EmpNo);

        if (companyPersonResult.IsFailure)
        {
            return Result<CompanyPersonModel>.Failure(companyPersonResult.Error);
        }

        return Result<CompanyPersonModel>.Success(companyPersonResult.Value);
    }
}