using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Models.IFSModels.PersonnelFileHandling;
using MediatR;

namespace IFS.Service.Application.EmployementPeriod.PostEmployeePeriod;

public record PostEmployeePeriodRequest(
    string CompanyId,
    string EmpNo,
    string OldDateOfEmployment,
    string NewDateOfEmployment,
    string OldDateOfLeaving,
    string NewDateOfLeaving,
    string EmploymentType,
    double? DegreeOfOccupation,
    bool? OvertimeEntitled,
    string AgreementId) : IRequest<Result<PeriodsSetModel>>;