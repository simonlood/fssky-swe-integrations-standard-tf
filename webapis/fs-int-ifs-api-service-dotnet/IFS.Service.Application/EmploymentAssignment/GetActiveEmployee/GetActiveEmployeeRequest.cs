using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Models.IFSModels.PersonnelFileHandling;
using MediatR;

namespace IFS.Service.Application.EmploymentAssignment.GetActiveEmployee;

public record GetActiveEmployeeRequest(
    string CompanyId,
    string EmpNo,
    string? Select) : IRequest<Result<ActiveEmployeeModel>>;
