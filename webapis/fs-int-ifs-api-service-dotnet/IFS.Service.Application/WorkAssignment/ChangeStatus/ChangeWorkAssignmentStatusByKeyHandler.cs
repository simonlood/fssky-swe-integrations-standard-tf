using IFS.Service.Application.Common.Errors;
using IFS.Service.Application.Common.Interfaces.Repositories;
using IFS.Service.Domain.Abstractions;
using MediatR;

namespace IFS.Service.Application.WorkAssignment.ChangeStatus;

public sealed class ChangeWorkAssignmentStatusByKeyHandler(IWorkAssignmentRepository workAssignmentRepository)
    : IRequestHandler<ChangeWorkAssignmentStatusByKeyRequest, Result<string>>
{
    private readonly IWorkAssignmentRepository _workAssignmentRepository = workAssignmentRepository;
    public async Task<Result<string>> Handle(
        ChangeWorkAssignmentStatusByKeyRequest request,
        CancellationToken cancellationToken)
    {
        var assignment = await _workAssignmentRepository.GetWorkAssignments(
            $"?$filter=TaskSeq eq {request.TaskSeq} and ExecutionInstanceSeq eq {request.ExecutionInstanceSeq}");

        // return error
        if (assignment.IsFailure)
        {
            return Result<string>.Failure(assignment.Error);
        }

        // assignment does not exist
        if (assignment.Value.Count == 0)
        {
            /* return error */
            return Result<string>.Failure(WorkAssignmentErrors.AssignmentDoesNotExist);
        }

        var workTaskAssignment = await _workAssignmentRepository.ChangeWorkAssignmentStatusByKey(
            request.TaskSeq,
            request.ExecutionInstanceSeq,
            request.WorkAssignmentObjstate,
            assignment.Value.FirstOrDefault().Odataetag);


        return Result<string>.Success("Status successfully changed on assignment.");
    }
}