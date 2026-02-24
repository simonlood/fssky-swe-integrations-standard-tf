using IFS.Service.Application.Common.Helpers;
using IFS.Service.Application.Common.Interfaces.Repositories;
using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Identifiers;
using IFS.Service.Domain.Models.IFSModels.PersonnelPrivateFile;
using MediatR;

namespace IFS.Service.Application.EmploymentScheduling.GetEmpSchedule;

public sealed class GetEmpScheduleHandler(IEmploymentSchedulingRepository employmentSchedulingRepository)
    : IRequestHandler<GetEmpScheduleRequest, Result<List<EmpScheduleModel>>>
{
    private readonly IEmploymentSchedulingRepository _employmentSchedulingRepository = employmentSchedulingRepository;
    public async Task<Result<List<EmpScheduleModel>>> Handle(
        GetEmpScheduleRequest request,
        CancellationToken cancellationToken)
    {
        var empSchedule = await _employmentSchedulingRepository.GetEmpSchedule(
            EmployeeNumber.Create(request.EmpNo),
            CompanyId.Create(request.CompanyId),
            QueryHelper.Build(
                ("filter", request.Filter),
                ("select", request.Select),
                ("top", request.Top),
                ("skip", request.Skip),
                ("orderby", request.Orderby),
                ("expand", request.Expand)));

        // return error
        if (empSchedule.IsFailure)
        {
            return Result<List<EmpScheduleModel>>.Failure(empSchedule.Error);
        }

        return Result<List<EmpScheduleModel>>.Success(empSchedule.Value);
    }
}
