using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Models.IFSModels.PersonnelPrivateFile;
using MediatR;

namespace IFS.Service.Application.EmploymentAssignment.PatchJobDetails;

public record PatchJobDetailsRequest(
    string EmpNo,
    string CompanyId,
    string? JobId,
    string? DateTo,
    string? DateFrom) : IRequest<Result<List<JobDetailsModel>>>;
