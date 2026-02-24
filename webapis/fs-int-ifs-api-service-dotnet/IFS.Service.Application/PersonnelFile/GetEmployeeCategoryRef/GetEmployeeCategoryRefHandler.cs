using IFS.Service.Application.Common.Interfaces.Repositories;
using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Identifiers;
using IFS.Service.Domain.Models.IFSModels.PersonnelFileHandling;
using MediatR;

namespace IFS.Service.Application.CompanyPerson.GetEmployeeCategoryRef;

public sealed class GetEmployeeCategoryRefHandler(IPersonnelFileRepository personnelFileRepository)
    : IRequestHandler<GetEmployeeCategoryRefRequest, Result<EmployeeCategoryRefModel>>
{
    private readonly IPersonnelFileRepository _personnelFileRepository = personnelFileRepository;
    public async Task<Result<EmployeeCategoryRefModel>> Handle(
        GetEmployeeCategoryRefRequest request, 
        CancellationToken cancellationToken)
    {
        var employeeCategory = await _personnelFileRepository.GetEmployeeCategoryRef(
            EmployeeNumber.Create(request.EmpNo));

        // return error
        if (employeeCategory.IsFailure)
        {
            return Result<EmployeeCategoryRefModel>.Failure(employeeCategory.Error);
        }

        return Result<EmployeeCategoryRefModel>.Success(employeeCategory.Value);
    }
}
