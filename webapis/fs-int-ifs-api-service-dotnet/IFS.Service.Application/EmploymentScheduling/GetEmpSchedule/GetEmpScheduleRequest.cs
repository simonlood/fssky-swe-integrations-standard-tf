using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Models.IFSModels.PersonnelPrivateFile;
using MediatR;

namespace IFS.Service.Application.EmploymentScheduling.GetEmpSchedule;

public record GetEmpScheduleRequest(
    string EmpNo,
    string CompanyId,
    string? Filter,
    string? Select,
    string? Top,
    string? Skip,
    string? Orderby,
    string? Expand) : IRequest<Result<List<EmpScheduleModel>>>;
