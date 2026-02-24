using IFS.Service.Domain.Abstractions;
using MediatR;

namespace IFS.Service.Application.WorkAssignment.ChangeStatus
{
    public record ChangeWorkAssignmentStatusByKeyRequest(
        int TaskSeq,
        int ExecutionInstanceSeq,
        string WorkAssignmentObjstate) : IRequest<Result<string>>;
}
