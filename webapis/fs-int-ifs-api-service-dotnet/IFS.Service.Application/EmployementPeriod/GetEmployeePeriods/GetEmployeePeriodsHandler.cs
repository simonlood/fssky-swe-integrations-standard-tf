using IFS.Service.Application.Common.Helpers;
using IFS.Service.Application.Common.Interfaces.Repositories;
using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Identifiers;
using IFS.Service.Domain.Models.IFSModels.PersonnelFileHandling;
using MediatR;

namespace IFS.Service.Application.EmployementPeriod.GetEmployeePeriods;

public sealed class GetEmployeePeriodsHandler(IEmploymentPeriodRepository employmentPeriodsRepository)
    : IRequestHandler<GetEmployeePeriodsRequest, Result<List<PeriodsSetModel>>>
{
    private readonly IEmploymentPeriodRepository _employmentPeriodsRepository = employmentPeriodsRepository;
    public async Task<Result<List<PeriodsSetModel>>> Handle(
        GetEmployeePeriodsRequest request,
        CancellationToken cancellationToken)
    {
        var employeePeriods = await _employmentPeriodsRepository.GetEmployeePeriods(
           EmployeeNumber.Create(request.EmpNo),
           CompanyId.Create(request.CompanyId),
           QueryHelper.Build(
               ("select", request.Select),
               ("filter", request.Filter),
               ("orderBy", request.OrderBy),
               ("expand", request.Expand),
               ("skip", request.Skip)));

        // return error
        if (employeePeriods.IsFailure)
        {
            return Result<List<PeriodsSetModel>>.Failure(employeePeriods.Error);
        }

        return Result<List<PeriodsSetModel>>.Success(employeePeriods.Value);
    }
}