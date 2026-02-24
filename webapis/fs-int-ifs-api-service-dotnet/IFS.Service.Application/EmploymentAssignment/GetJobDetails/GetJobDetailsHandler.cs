using IFS.Service.Application.Common.Helpers;
using IFS.Service.Application.Common.Interfaces.Repositories;
using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Identifiers;
using IFS.Service.Domain.Models.IFSModels.PersonnelPrivateFile;
using MediatR;

namespace IFS.Service.Application.EmploymentAssignment.GetJobDetails;

public sealed class GetJobDetailsHandler(IEmploymentAssignmentRepository employmentAssignmentRepository)
    : IRequestHandler<GetJobDetailsRequest, Result<List<JobDetailsModel>>>
{
    private readonly IEmploymentAssignmentRepository _employmentAssignmentRepository = employmentAssignmentRepository;
    public async Task<Result<List<JobDetailsModel>>> Handle(
        GetJobDetailsRequest request,
        CancellationToken cancellationToken)
    {
        var jobDetails = await _employmentAssignmentRepository.GetJobDetails(
            EmployeeNumber.Create(request.EmpNo),
            CompanyId.Create(request.CompanyId),
            QueryHelper.Build(
                ("filter", request.Filter),
                ("select", request.Select),
                ("top", request.Top),
                ("skip", request.Skip),
                ("orderby", request.Orderby),
                ("expand", request.Expand)));

        // return error
        if (jobDetails.IsFailure)
        {
            return Result<List<JobDetailsModel>>.Failure(jobDetails.Error);
        }

        return Result<List<JobDetailsModel>>.Success(jobDetails.Value);

    }
}
