using IFS.Service.Application.Common.Helpers;
using IFS.Service.Application.Common.Interfaces.Repositories;
using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Identifiers;
using IFS.Service.Domain.Models.IFSModels.PersonnelFileHandling;
using MediatR;

namespace IFS.Service.Application.CompanyPerson.GetPersonIdRef;

public sealed class GetPersonIdRefHandler(IPersonnelFileRepository personnelFileRepository)
    : IRequestHandler<GetPersonIdRefRequest, Result<PersonIdRefModel>>
{
    private readonly IPersonnelFileRepository _personnelFileRepository = personnelFileRepository;
    public async Task<Result<PersonIdRefModel>> Handle(
        GetPersonIdRefRequest request, 
        CancellationToken cancellationToken)
    {
        var personIdRef = await _personnelFileRepository.GetPersonIdRef(
            EmployeeNumber.Create(request.EmpNo),
            QueryHelper.Build(
                ("filter", request.Filter),
                ("select", request.Select)));

        // return error
        if (personIdRef.IsFailure)
        {
            return Result<PersonIdRefModel>.Failure(personIdRef.Error);
        }

        return Result<PersonIdRefModel>.Success(personIdRef.Value);
    }
}
