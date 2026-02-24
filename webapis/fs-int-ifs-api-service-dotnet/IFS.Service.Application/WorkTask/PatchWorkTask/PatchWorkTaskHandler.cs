using IFS.Service.Application.Common.Errors;
using IFS.Service.Application.Common.Interfaces.Repositories;
using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Models.IFSModels.WorkTask;
using MediatR;

namespace IFS.Service.Application.WorkTask.PatchWorkTask;

public sealed class PatchWorkTaskHandler(IWorkTaskRepository workTaskRepository)
    : IRequestHandler<PatchWorkTaskRequest, Result<WorkTaskModel>>
{
    private readonly IWorkTaskRepository _workTaskRepository = workTaskRepository;

    public async Task<Result<WorkTaskModel>> Handle(
        PatchWorkTaskRequest request,
        CancellationToken cancellationToken)
    {
        var existingWorktask = await _workTaskRepository.GetWorkTask(request.TaskSeq);

        // return error
        if (existingWorktask.IsFailure)
        {
            return Result<WorkTaskModel>.Failure(existingWorktask.Error);
        }

        if (existingWorktask is null)
        {
            return Result<WorkTaskModel>.Failure(WorkTaskErrors.WorkTaskDoesNotExist);
        }

        var workTask = await _workTaskRepository.PatchWorkTask(request);

        // return error
        if (workTask.IsFailure)
        {
            return Result<WorkTaskModel>.Failure(workTask.Error);
        }

        return Result<WorkTaskModel>.Success(workTask.Value);

    }
}
