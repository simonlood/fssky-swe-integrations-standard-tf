using IFS.Service.Domain.Abstractions;
using MediatR;

namespace IFS.Service.Application.WorkAssignment.ChangeStatus;

public record ChangeWorkAssignmentStatusRequest(
    int TaskSeq,
    string WorkTaskObjstate) : IRequest<Result<string>>;