using IFS.Service.Domain.Abstractions;
using MediatR;

namespace IFS.Service.Application.WorkTask.DeleteWorkTask;

public record DeleteWorkTaskRequest(
    int TaskSeq) : IRequest<Result<string>>;

