using IFS.Service.Application.Common.Helpers;
using IFS.Service.Application.Common.Interfaces.Repositories;
using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Identifiers;
using IFS.Service.Domain.Models.IFSModels.PersonnelFileHandling;
using MediatR;

namespace IFS.Service.Application.EmployementPeriod.PatchEmployeePeriod;

public sealed class PatchEmployeePeriodHandler(IEmploymentPeriodRepository employmentPeriodsRepository)
    : IRequestHandler<PatchEmployeePeriodRequest, Result<PeriodsSetModel>>
{
    private readonly IEmploymentPeriodRepository _employmentPeriodsRepository = employmentPeriodsRepository;
    public async Task<Result<PeriodsSetModel>> Handle(
        PatchEmployeePeriodRequest request, 
        CancellationToken cancellationToken)
    {
        string payload = await JsonHelper.SerializeFromClassAsync(request);

        var updatedPeriod = await _employmentPeriodsRepository.PatchEmployeePeriod(
            EmployeeNumber.Create(request.EmpNo),
            CompanyId.Create(request.CompanyId),
            request.SeqNo,
            payload);

        // return error
        if (updatedPeriod.IsFailure)
        {
            return Result<PeriodsSetModel>.Failure(updatedPeriod.Error);
        }

        return Result<PeriodsSetModel>.Success(updatedPeriod.Value);
    }
}
