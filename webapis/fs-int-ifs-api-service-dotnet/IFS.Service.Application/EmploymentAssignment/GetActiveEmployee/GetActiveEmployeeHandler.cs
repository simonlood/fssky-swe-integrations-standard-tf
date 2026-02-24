using IFS.Service.Application.Common.Helpers;
using IFS.Service.Application.Common.Interfaces.Repositories;
using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Identifiers;
using IFS.Service.Domain.Models.IFSModels.PersonnelFileHandling;
using MediatR;

namespace IFS.Service.Application.EmploymentAssignment.GetActiveEmployee;

public sealed class GetActiveEmployeeHandler(IEmploymentAssignmentRepository employeeAssignmentRepository) 
    : IRequestHandler<GetActiveEmployeeRequest, Result<ActiveEmployeeModel>>
{
    private readonly IEmploymentAssignmentRepository _employeeAssignmentRepository = employeeAssignmentRepository;
    public async Task<Result<ActiveEmployeeModel>> Handle(
        GetActiveEmployeeRequest request, 
        CancellationToken cancellationToken)
    {
        var activeEmployee = await _employeeAssignmentRepository.GetActiveEmployee(
            EmployeeNumber.Create(request.EmpNo),
            CompanyId.Create(request.CompanyId),
            QueryHelper.Build(("select", request.Select)));

        // return error
        if (activeEmployee.IsFailure)
        {
            return Result<ActiveEmployeeModel>.Failure(activeEmployee.Error);
        }

        return Result<ActiveEmployeeModel>.Success(activeEmployee.Value);
    }
}
