using IFS.Service.Application.Common.Errors;
using IFS.Service.Application.Common.Interfaces.Repositories;
using IFS.Service.Domain.Abstractions;
using MediatR;

namespace IFS.Service.Application.WorkAssignment.ChangeStatus;

public sealed class ChangeWorkAssignmentStatusHandler(IWorkAssignmentRepository workAssignmentRepository)
    : IRequestHandler<ChangeWorkAssignmentStatusRequest, Result<string>>
{
    private readonly IWorkAssignmentRepository _workAssignmentRepository = workAssignmentRepository;
    public async Task<Result<string>> Handle(
        ChangeWorkAssignmentStatusRequest request,
        CancellationToken cancellationToken)
    {
        var assignments = await _workAssignmentRepository.GetWorkAssignments(
            $"?$filter=TaskSeq eq {request.TaskSeq}");

        // return error
        if (assignments.IsFailure)
        {
            return Result<string>.Failure(assignments.Error);
        }

        // assignment does not exist
        if (assignments.Value.Count == 0)
        {
            /* return error */
            return Result<string>.Failure(WorkAssignmentErrors.AssignmentDoesNotExist);
        }

        assignments.Value.ForEach(async assignment =>
        {
            await _workAssignmentRepository.ChangeWorkAssignmentStatus(
                request.TaskSeq,
                assignment.ExecutionInstanceSeq,
                request.WorkTaskObjstate,
                assignment.Odataetag);
        });

        return Result<string>.Success("Status successfully changed on assignments.");
    }
}
