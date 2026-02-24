using IFS.Service.Application.Common.Helpers;
using IFS.Service.Application.Common.Interfaces.Repositories;
using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Models.IFSModels.WorkTask;
using MediatR;

namespace IFS.Service.Application.WorkTask.GetWorkTask;

public sealed class GetWorkTaskHandler(IWorkTaskRepository workTaskRepository)
    : IRequestHandler<GetWorkTaskTaskSeqRequest, Result<WorkTaskModel>>
{
    private readonly IWorkTaskRepository _workTaskRepository = workTaskRepository;
    public async Task<Result<WorkTaskModel>> Handle(
        GetWorkTaskTaskSeqRequest request, 
        CancellationToken cancellationToken)
    {
        var workTask = await _workTaskRepository.GetWorkTask(
            request.TaskSeq, QueryHelper.Build(("select", request.Select)));

        // return error
        if (workTask.IsFailure)
        {
            return Result<WorkTaskModel>.Failure(workTask.Error);
        }

        return Result<WorkTaskModel>.Success(workTask.Value);
    }
}
