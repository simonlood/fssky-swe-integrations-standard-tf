using IFS.Service.Application.Common.Helpers;
using IFS.Service.Application.Common.Interfaces.Repositories;
using IFS.Service.Application.PersonnelFileHandling.GetPersonnelFileHandling;
using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Identifiers;
using IFS.Service.Domain.Models.IFSModels.PersonnelFileHandling;
using MediatR;

namespace IFS.Service.Application.PersonnelFile.GetPersonnelFile;

public sealed class GetCompanyPersonHandler(IPersonnelFileRepository personnelFileRepository)
    : IRequestHandler<GetCompanyPersonRequest, Result<PersonnelFileModel>>
{
    private readonly IPersonnelFileRepository _personnelFileRepository = personnelFileRepository;
    public async Task<Result<PersonnelFileModel>> Handle(
        GetCompanyPersonRequest request, 
        CancellationToken cancellationToken)
    {

        var personnelFiles = await _personnelFileRepository.GetCompanyPerson(
            EmployeeNumber.Create(request.EmpNo),
            QueryHelper.Build(("select", request.Select)));

        // return error
        if (personnelFiles.IsFailure)
        {
            return Result<PersonnelFileModel>.Failure(personnelFiles.Error);
        }

        return Result<PersonnelFileModel>.Success(personnelFiles.Value);
    }
}
