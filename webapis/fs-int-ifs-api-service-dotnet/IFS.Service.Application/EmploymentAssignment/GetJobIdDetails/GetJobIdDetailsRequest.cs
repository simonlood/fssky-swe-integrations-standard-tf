using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Models.IFSModels.PersonnelFileHandling;
using MediatR;

namespace IFS.Service.Application.EmploymentAssignment.GetJobIdDetails;

public record GetJobIdDetailsRequest(
    string CompanyId,
    string JobId) : IRequest<Result<JobDetailsJobId>>;
