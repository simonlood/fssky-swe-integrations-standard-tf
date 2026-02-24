using IFS.Service.Domain.Abstractions;
using MediatR;

namespace IFS.Service.Application.WorkAssignment.PostWorkAssignment;

public record PostWorkAssignmentRequest(
    int WoNo,
    int ResourceSeq) : IRequest<Result<string>>;
