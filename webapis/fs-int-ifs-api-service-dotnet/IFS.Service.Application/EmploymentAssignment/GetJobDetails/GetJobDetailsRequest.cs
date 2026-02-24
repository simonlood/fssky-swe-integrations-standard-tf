using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Models.IFSModels.PersonnelPrivateFile;
using MediatR;

namespace IFS.Service.Application.EmploymentAssignment.GetJobDetails;

public record GetJobDetailsRequest(
    string EmpNo,
    string CompanyId,
    string? Filter,
    string? Select,
    string? Top,
    string? Skip,
    string? Orderby,
    string? Expand) : IRequest<Result<List<JobDetailsModel>>>;
