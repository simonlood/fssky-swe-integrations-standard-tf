using IFS.Service.Application.Common.Helpers;
using IFS.Service.Application.Common.Interfaces.Repositories;
using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Models.IFSModels.NewEmployeeHandling;
using IFS.Service.Domain.Models.IntegrationModels;
using MediatR;

namespace IFS.Service.Application.NewEmployee.PostNewEmployee;

public sealed class PostNewEmployeeHandler(INewEmploymentRepository newEmploymentRepository)
    : IRequestHandler<PostNewEmployeeRequest, Result<NewEmploymentModel>>
{
    private readonly INewEmploymentRepository _newEmploymentRepository = newEmploymentRepository;
    public async Task<Result<NewEmploymentModel>> Handle(
        PostNewEmployeeRequest request, 
        CancellationToken cancellationToken)
    {
        /* Fix return? Return newly created employee?? */
        var employee = Int_NewEmployee.Create(
                request.CompanyId,
                request.DateFrom,
                request.DateTo,
                request.StartDate,
                request.EndDate,
                request.SchedValidFrom,
                request.SchedValidTo,
                request.SalaryInfoValidFrom,
                request.SalaryInfoValidTo,
                request.EmpNo,
                request.FirstName,
                request.LastName,
                request.InternalDisplayName,
                request.ExternalDisplayName,
                request.InternalRemark,
                request.Ssn,
                request.GenderId,
                request.AgreementId,
                request.EmploymentType,
                request.DegreeOfOccupation,
                request.EmpCatName,
                request.DateOfBirth,
                request.EmployeeStatus,
                request.TimeAttendTimeBase,
                request.TimeBase,
                request.RuleType,
                request.FlexibleWorkTime,
                request.OverTimeEntitled,
                request.Shift,
                request.DaySchedCode,
                request.WageClass);

        string payload = await JsonHelper.SerializeFromClassAsync(employee);


        var postEmployee = await _newEmploymentRepository.PostNewEmployee(payload);

        // return error
        if (postEmployee.IsFailure)
        {
            return Result<NewEmploymentModel>.Failure(postEmployee.Error);
        }

        return Result<NewEmploymentModel>.Success(postEmployee.Value);
    }
}
