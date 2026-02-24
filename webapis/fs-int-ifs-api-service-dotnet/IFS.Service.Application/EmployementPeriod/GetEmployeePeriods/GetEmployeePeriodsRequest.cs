using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Models.IFSModels.PersonnelFileHandling;
using MediatR;

namespace IFS.Service.Application.EmployementPeriod.GetEmployeePeriods;

public record GetEmployeePeriodsRequest(
    string EmpNo,
    string CompanyId,
    string? Filter,
    string? Select,
    string? OrderBy,
    string? Expand,
    string? Skip) : IRequest<Result<List<PeriodsSetModel>>>;