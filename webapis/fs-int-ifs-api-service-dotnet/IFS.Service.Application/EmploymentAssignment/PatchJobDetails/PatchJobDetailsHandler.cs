using IFS.Service.Application.Common.CustomErrors;
using IFS.Service.Application.Common.Helpers;
using IFS.Service.Application.Common.Interfaces.Repositories;
using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Identifiers;
using IFS.Service.Domain.Models.IFSModels.PersonnelPrivateFile;
using MediatR;

namespace IFS.Service.Application.EmploymentAssignment.PatchJobDetails;

public sealed class PatchJobDetailsHandler(IEmploymentAssignmentRepository employmentAssignmentRepository)
    : IRequestHandler<PatchJobDetailsRequest, Result<List<JobDetailsModel>>>
{
    private readonly IEmploymentAssignmentRepository _employmentAssignmentRepository = employmentAssignmentRepository;
    public async Task<Result<List<JobDetailsModel>>> Handle(
        PatchJobDetailsRequest request,
        CancellationToken cancellationToken)
    {
        // Check if job detail exists and take most recent one
        var jobDetails = await _employmentAssignmentRepository.GetJobDetails(
            EmployeeNumber.Create(request.EmpNo),
            CompanyId.Create(request.CompanyId),
            "?$orderby=ValidTo desc&top=1");

        // error
        if (jobDetails.IsFailure)
        {
            return Result<List<JobDetailsModel>>.Failure(jobDetails.Error);
        }

        /* Check not empty array */
        if (jobDetails.Value.Count == 0)
        {
            return Result<List<JobDetailsModel>>.Failure(PersonnelFileErrors.JobDetailsEmpty);
        }

        // Update employee job details, and assume values exist on current jobdetails

        string payload = await JsonHelper.SerializeFromClassAsync(new
        {
            request.JobId,
            ValidTo = request.DateTo,
            ValidFrom = request.DateFrom
        });

        var updateJobDetails = await _employmentAssignmentRepository.PatchJobDetails(
            payload,
            EmployeeNumber.Create(request.EmpNo),
            CompanyId.Create(request.CompanyId),
            jobDetails.Value.FirstOrDefault()!.Odataetag,
            jobDetails.Value.FirstOrDefault()!.JobId,
            jobDetails.Value.FirstOrDefault()!.ValidFrom!.ToString());

        // error
        if (updateJobDetails.IsFailure)
        {
            return Result<List<JobDetailsModel>>.Failure(updateJobDetails.Error);
        }

        // get update job details
        var jobDetailsUpdated = await _employmentAssignmentRepository.GetJobDetails(
            EmployeeNumber.Create(request.EmpNo),
            CompanyId.Create(request.CompanyId));

        // error
        if (jobDetailsUpdated.IsFailure)
        {
            return Result<List<JobDetailsModel>>.Failure(jobDetailsUpdated.Error);
        }

        return Result<List<JobDetailsModel>>.Success(jobDetailsUpdated.Value);
    }
}
