using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Models.IFSModels.PersonnelPrivateFile;
using MediatR;

namespace IFS.Service.Application.EmploymentScheduling.PatchEmpSchedule;

public record PatchEmpScheduleRequest(
    string EmpNo,
    string CompanyId,
    string ValidTo) : IRequest<Result<List<EmpScheduleModel>>>;