using IFS.Service.Application.Common.Interfaces.Repositories;
using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Identifiers;
using IFS.Service.Domain.Models.IFSModels.PersonnelFileHandling;
using MediatR;

namespace IFS.Service.Application.CompanyPerson.GetEmployeeWorkLocationRef;

public sealed class GetEmployeeWorkLocationRefHandler(IPersonnelFileRepository personnelFileRepository)
    : IRequestHandler<GetEmployeeWorkLocationRefRequest, Result<EmployeeWorkLocationRefModel>>
{
    private readonly IPersonnelFileRepository _personnelFileRepository = personnelFileRepository;
    public async Task<Result<EmployeeWorkLocationRefModel>> Handle(
        GetEmployeeWorkLocationRefRequest request, 
        CancellationToken cancellationToken)
    {
        var employeeLocationRef = await _personnelFileRepository.GetEmployeeWorkLocationRef(
            EmployeeNumber.Create(request.EmpNo));

        // return error
        if (employeeLocationRef.IsFailure)
        {
            return Result<EmployeeWorkLocationRefModel>.Failure(employeeLocationRef.Error);
        }

        return Result<EmployeeWorkLocationRefModel>.Success(employeeLocationRef.Value);
    }
}
