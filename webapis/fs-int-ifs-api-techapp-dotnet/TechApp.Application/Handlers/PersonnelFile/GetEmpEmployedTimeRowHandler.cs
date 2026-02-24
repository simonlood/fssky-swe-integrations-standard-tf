using MediatR;
using TechApp.Application.Common.Helpers;
using TechApp.Application.Common.Interfaces;
using TechApp.Application.Requests.PersonnelFile;
using TechApp.Domain.Abstractions;
using TechApp.Domain.Models;

namespace TechApp.Application.Handlers.PersonnelFile;

public sealed class GetEmpEmployedTimeRowHandler : IRequestHandler<GetEmpEmployedTimeRowRequest, Result<List<EmpEmployedTimeRowModel>>>
{
    private readonly IPersonnelFileEmployementsHandlingRepository _personnelFileRepository;

    public GetEmpEmployedTimeRowHandler(IPersonnelFileEmployementsHandlingRepository personnelFileRepository)
    {
        _personnelFileRepository = personnelFileRepository;
    }

    public async Task<Result<List<EmpEmployedTimeRowModel>>> Handle(GetEmpEmployedTimeRowRequest request, CancellationToken cancellationToken)
    {
        var empEmployedTimeRowsResult = await _personnelFileRepository.GetEmpEmployedTimeRows(QueryHelper.Build(("filter", request.Filter)));

        if (empEmployedTimeRowsResult.IsFailure)
        {
            return Result<List<EmpEmployedTimeRowModel>>.Failure(empEmployedTimeRowsResult.Error);
        }

        return Result<List<EmpEmployedTimeRowModel>>.Success(empEmployedTimeRowsResult.Value);
    }
}
