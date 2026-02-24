using IFS.Service.Application.Common.Helpers;
using IFS.Service.Application.Common.Interfaces.Repositories;
using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Models.IFSModels.PersonnelPrivateFile;
using MediatR;

namespace IFS.Service.Application.EmploymentAssignment.GetLovCompanyJob;

public sealed class GetLovCompanyJobHandler(IEmploymentAssignmentRepository employmentAssignmentRepository) :
    IRequestHandler<GetLovCompanyJobRequest, Result<List<LovCompanyJobModel>>>
{
    private readonly IEmploymentAssignmentRepository _employmentAssignmentRepository = employmentAssignmentRepository;
    public async Task<Result<List<LovCompanyJobModel>>> Handle(
        GetLovCompanyJobRequest request,
        CancellationToken cancellationToken)
    {
        var lovCompanyJob = await _employmentAssignmentRepository.GetLovCompanyJob(
            QueryHelper.Build(
                ("filter", request.Filter),
                ("select", request.Select),
                ("top", request.Top),
                ("skip", request.Skip),
                ("orderby", request.Orderby)));

        // return error
        if (lovCompanyJob.IsFailure)
        {
            return Result<List<LovCompanyJobModel>>.Failure(lovCompanyJob.Error);
        }

        return Result<List<LovCompanyJobModel>>.Success(lovCompanyJob.Value);
    }
}
