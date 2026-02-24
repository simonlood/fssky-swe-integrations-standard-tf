using IFS.Service.Application.Common.Helpers;
using IFS.Service.Application.Common.Interfaces.Repositories;
using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Models.IFSModels.EmploymentPeriodsHandling;
using MediatR;

namespace IFS.Service.Application.EmployementPeriod.GetEmpEmployedTimes;

public sealed class GetEmpEmployedTimesHandler(IPeriodsHandlingRepository employmentPeriodsRepository)
    : IRequestHandler<GetEmpEmployedTimesRequest, Result<List<EmpEmployedTimeModel>>>
{
    private readonly IPeriodsHandlingRepository _employmentPeriodsRepository = employmentPeriodsRepository;
    public async Task<Result<List<EmpEmployedTimeModel>>> Handle(
        GetEmpEmployedTimesRequest request, 
        CancellationToken cancellationToken)
    {
        var employeePeriodEntities = await _employmentPeriodsRepository.GetEntitiesFromEmpEmployedTimes(
            QueryHelper.Build(
                ("filter", request.Filter),
                ("select", request.Select),
                ("expand", request.Expand),
                ("skip", request.Skip)));

        // return error
        if (employeePeriodEntities.IsFailure)
        {
            return Result<List<EmpEmployedTimeModel>>.Failure(employeePeriodEntities.Error);
        }

        return Result<List<EmpEmployedTimeModel>>.Success(employeePeriodEntities.Value);
    }
}
