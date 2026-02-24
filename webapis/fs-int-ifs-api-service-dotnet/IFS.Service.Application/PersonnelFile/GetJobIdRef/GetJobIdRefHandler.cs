using IFS.Service.Application.Common.Interfaces.Repositories;
using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Identifiers;
using IFS.Service.Domain.Models.IFSModels.PersonnelFileHandling;
using MediatR;

namespace IFS.Service.Application.CompanyPerson.GetJobIdRef;

public sealed class GetJobIdRefHandler(IPersonnelFileRepository personnelFileRepository)
    : IRequestHandler<GetJobIdRefRequest, Result<JobIdRefModel>>
{
    private readonly IPersonnelFileRepository _personnelFileRepository = personnelFileRepository;
    public async Task<Result<JobIdRefModel>> Handle(
        GetJobIdRefRequest request, 
        CancellationToken cancellationToken)
    {
        var JobIdRef =  await _personnelFileRepository.GetJobIdRef(
            EmployeeNumber.Create(request.EmpNo));

        // return error
        if (JobIdRef.IsFailure)
        {
            return Result<JobIdRefModel>.Failure(JobIdRef.Error);
        }

        return Result<JobIdRefModel>.Success(JobIdRef.Value);
    }
}
