using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Models.IFSModels.EmploymentPeriodsHandling;
using MediatR;

namespace IFS.Service.Application.EmployementPeriod.GetEmpEmployedTimes;

public record GetEmpEmployedTimesRequest(
    string? Filter,
    string? Select,
    string? Expand,
    string? Skip) 
    : IRequest<Result<List<EmpEmployedTimeModel>>>; 
