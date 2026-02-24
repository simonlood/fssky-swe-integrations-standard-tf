using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Models.IFSModels.NewEmployeeHandling;
using MediatR;

namespace IFS.Service.Application.NewEmployee.PostNewEmployee;

public record PostNewEmployeeRequest(
    string CompanyId,
    string DateFrom,
    string DateTo,
    string StartDate,
    string EndDate,
    string SchedValidFrom,
    string SchedValidTo,
    string SalaryInfoValidFrom,
    string SalaryInfoValidTo,
    string EmpNo,
    string FirstName,
    string LastName,
    string InternalDisplayName,
    string ExternalDisplayName,
    string? InternalRemark,
    string? InsuranceId,
    string Ssn,
    int GenderId,
    string AgreementId,
    string EmploymentType,
    double DegreeOfOccupation,
    string EmpCatName,
    string DateOfBirth,
    string EmployeeStatus,
    string TimeAttendTimeBase,
    string TimeBase,
    string RuleType,
    string FlexibleWorkTime,
    bool OverTimeEntitled,
    string Shift,
    string DaySchedCode,
    string WageClass) : IRequest<Result<NewEmploymentModel>>;
