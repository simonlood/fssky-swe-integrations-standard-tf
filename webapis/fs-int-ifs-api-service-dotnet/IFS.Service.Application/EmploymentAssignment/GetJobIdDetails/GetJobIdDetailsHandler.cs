using IFS.Service.Application.Common.Interfaces.Repositories;
using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Identifiers;
using IFS.Service.Domain.Models.IFSModels.PersonnelFileHandling;
using MediatR;

namespace IFS.Service.Application.EmploymentAssignment.GetJobIdDetails;

public sealed class GetJobIdDetailsHandler(IJobAssignmentRepository jobAssignmentRepository)
    : IRequestHandler<GetJobIdDetailsRequest, Result<JobDetailsJobId>>
{
    private readonly IJobAssignmentRepository _jobAssignmentRepository = jobAssignmentRepository;

    public async Task<Result<JobDetailsJobId>> Handle(
        GetJobIdDetailsRequest request, 
        CancellationToken cancellationToken)
    {
        var jobDetails = await _jobAssignmentRepository.GetJobDetailsJobId(
          CompanyId.Create(request.CompanyId),
          JobId.Create(request.JobId));

        // return error
        if (jobDetails.IsFailure)
        {
            return Result<JobDetailsJobId>.Failure(jobDetails.Error);
        }

        return Result<JobDetailsJobId>.Success(jobDetails.Value);
    }
}
