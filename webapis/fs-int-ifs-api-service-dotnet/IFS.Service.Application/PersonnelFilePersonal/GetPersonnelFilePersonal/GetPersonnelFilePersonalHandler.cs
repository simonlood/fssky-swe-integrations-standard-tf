using IFS.Service.Application.Common.Helpers;
using IFS.Service.Application.Common.Interfaces.Repositories;
using IFS.Service.Application.PersonnelPersonalFile.GetPersonnelPrivateFile;
using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Models.IFSModels.PersonnelFileHandling;
using MediatR;

namespace IFS.Service.Application.PersonnelFilePersonal.GetPersonnelFilePersonal;

public sealed class GetPersonnelFilePersonalHandler(IPersonnelFilePersonalRepository personnelFilePersonalRepository)
    : IRequestHandler<GetPersonnelFilePersonalRequest, Result<List<PersonnelFileModel>>>
{
    private readonly IPersonnelFilePersonalRepository _personnelFilePersonalRepository = personnelFilePersonalRepository;
    public async Task<Result<List<PersonnelFileModel>>> Handle(
        GetPersonnelFilePersonalRequest request, 
        CancellationToken cancellationToken)
    {
        var employees = await _personnelFilePersonalRepository.GetPersonalFile(
            QueryHelper.Build(
                ("filter", request.Filter),
                ("select", request.Select),
                ("expand", request.Expand),
                ("skip", request.Skip)));

        // return error
        if (employees.IsFailure)
        {
            return Result<List<PersonnelFileModel>>.Failure(employees.Error);
        }

        return Result<List<PersonnelFileModel>>.Success(employees.Value);
    }
}
