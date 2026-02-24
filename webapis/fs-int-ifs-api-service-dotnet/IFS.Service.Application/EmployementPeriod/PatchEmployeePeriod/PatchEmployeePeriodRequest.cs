using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Models.IFSModels.PersonnelFileHandling;
using MediatR;

namespace IFS.Service.Application.EmployementPeriod.PatchEmployeePeriod;

public record PatchEmployeePeriodRequest(
    string EmpNo,
    string CompanyId,
    double? DegreeOfOccupation,
    string DateOfLeaving,
    string DateOfEmployment,
    string EmploymentType,
    int? LeavingCauseId,
    bool? OvertimeEntitled,
    string AgreementId,
    int SeqNo) : IRequest<Result<PeriodsSetModel>>;
