using IFS.Service.Application.Common.CustomErrors;
using IFS.Service.Application.Common.Helpers;
using IFS.Service.Application.Common.Interfaces.Repositories;
using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Identifiers;
using IFS.Service.Domain.Models.IFSModels.PersonnelPrivateFile;
using MediatR;

namespace IFS.Service.Application.EmploymentScheduling.PatchEmpSchedule;

public sealed class PatchEmpScheduleHandler(IEmploymentSchedulingRepository employmentSchedulingRepository)
    : IRequestHandler<PatchEmpScheduleRequest, Result<List<EmpScheduleModel>>>
{
    private readonly IEmploymentSchedulingRepository _employmentSchedulingRepository = employmentSchedulingRepository;
    public async Task<Result<List<EmpScheduleModel>>> Handle(
    PatchEmpScheduleRequest request,
        CancellationToken cancellationToken)
    {

        var employeeId = EmployeeNumber.Create(request.EmpNo);
        var companyId = CompanyId.Create(request.CompanyId);

        // get empSchedule
        var empSchedule = await _employmentSchedulingRepository.GetEmpSchedule(employeeId, companyId);

        // error
        if (empSchedule.IsFailure)
        {
            return Result<List<EmpScheduleModel>>.Failure(empSchedule.Error);
        }

        /* Check not empty array */
        if (empSchedule.Value.Count == 0)
        {
            return Result<List<EmpScheduleModel>>.Failure(PersonnelFileErrors.EmpScheduleNotExist);
        }

        // get latest schedule 
        var latestWorkLocation = empSchedule.Value.OrderBy(x => x.ValidFrom).Last();

        // Update payload 
        string payload = await JsonHelper.SerializeFromClassAsync(new
        {
            request.ValidTo
        });

        // update empSchedule
        var updateSchedule = await _employmentSchedulingRepository.PatchEmpSchedule(
            payload,
            employeeId,
            companyId,
            latestWorkLocation.Odataetag,
            latestWorkLocation.ValidFrom.ToString("yyyy-MM-dd"));

        // error
        if (updateSchedule.IsFailure)
        {
            return Result<List<EmpScheduleModel>>.Failure(updateSchedule.Error);
        }

        // Get and return updated empSchedule 
        var updatedEmpSchedule = await _employmentSchedulingRepository.GetEmpSchedule(
            employeeId,
            companyId);

        // error
        if (updatedEmpSchedule.IsFailure)
        {
            return Result<List<EmpScheduleModel>>.Failure(updatedEmpSchedule.Error);
        }

        return Result<List<EmpScheduleModel>>.Success(updatedEmpSchedule.Value);
    }
}
