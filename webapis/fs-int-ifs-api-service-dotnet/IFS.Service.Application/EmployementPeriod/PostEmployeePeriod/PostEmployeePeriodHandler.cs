using IFS.Service.Application.Common.Helpers;
using IFS.Service.Application.Common.Interfaces.Repositories;
using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Identifiers;
using IFS.Service.Domain.Models.IFSModels.PersonnelFileHandling;
using MediatR;

namespace IFS.Service.Application.EmployementPeriod.PostEmployeePeriod;

public sealed class PostEmployeePeriodHandler(IEmploymentPeriodRepository employmentPeriodsRepository)
    : IRequestHandler<PostEmployeePeriodRequest, Result<PeriodsSetModel>>
{
    private readonly IEmploymentPeriodRepository _employmentPeriodsRepository = employmentPeriodsRepository;
    public async Task<Result<PeriodsSetModel>> Handle(
        PostEmployeePeriodRequest request,
        CancellationToken cancellationToken)
    {
        string payload = await JsonHelper.SerializeFromClassAsync(request);

        var postPeriod = await _employmentPeriodsRepository.PostEmployeePeriod(payload);

        // return error
        if(postPeriod.IsFailure)
        {
            return Result<PeriodsSetModel>.Failure(postPeriod.Error);
        }

        var addedPeriod = await _employmentPeriodsRepository.GetEmployeePeriods(
            EmployeeNumber.Create(request.EmpNo),
            CompanyId.Create(request.CompanyId));

        // return error
        if (addedPeriod.IsFailure)
        {
            return Result<PeriodsSetModel>.Failure(addedPeriod.Error);
        }

        return Result<PeriodsSetModel>.Success(addedPeriod.Value.OrderBy(x => x.DateOfEmployment).Last());
    }
}