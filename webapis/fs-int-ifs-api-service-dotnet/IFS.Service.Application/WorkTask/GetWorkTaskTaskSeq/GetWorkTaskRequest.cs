using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Models.IFSModels.WorkTask;
using MediatR;

namespace IFS.Service.Application.WorkTask.GetWorkTask;

public record GetWorkTaskTaskSeqRequest(
    int TaskSeq, string? Select) : IRequest<Result<WorkTaskModel>>;
