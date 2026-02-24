using IFS.Service.Domain.Abstractions;
using MediatR;

namespace IFS.Service.Application.NewEmployee.PostInsertPosition;

public record PostInsertPositionRequest(
    string ParentObjkey,
    bool PrimaryAssignment,
    string EmpNo,
    string CompanyId,
    string? OrgCode,
    string? PositionId,
    string AssignmentStartDate,
    string AssignmentEndDate,
    string? JobId,
    string JobGradeEnable,
    string AccessRoleId) : IRequest<Result<string>>;
