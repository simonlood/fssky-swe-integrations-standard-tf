using IFS.Service.Application.Common.Helpers;
using IFS.Service.Application.Common.Interfaces.Repositories;
using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Models.IFSModels.WorkAssignment;
using MediatR;

namespace IFS.Service.Application.WorkAssignment.GetWorkAssignment;

public sealed class GetWorkAssignmentHandler(IWorkAssignmentRepository workAssignmentRepository)
    : IRequestHandler<GetWorkAssignmentRequest, Result<List<WorkAssignmentModel>>>
{
    private readonly IWorkAssignmentRepository _workAssignmentRepository = workAssignmentRepository;
    public async Task<Result<List<WorkAssignmentModel>>> Handle(
        GetWorkAssignmentRequest request, 
        CancellationToken cancellationToken)
    {
        var workAssignments = await _workAssignmentRepository.GetWorkAssignments(
            QueryHelper.Build(
                ("filter", request.Filter),
                ("select", request.Select)));

        // return error
        if (workAssignments.IsFailure)
        {
            return Result<List<WorkAssignmentModel>>.Failure(workAssignments.Error);
        }

        return Result<List<WorkAssignmentModel>>.Success(workAssignments.Value);
    }
}
