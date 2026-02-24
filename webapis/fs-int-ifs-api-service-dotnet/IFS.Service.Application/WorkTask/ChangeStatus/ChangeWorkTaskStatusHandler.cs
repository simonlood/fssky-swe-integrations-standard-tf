using IFS.Service.Application.Common.Errors;
using IFS.Service.Application.Common.Interfaces.Repositories;
using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Models.IFSModels.WorkTask;
using MediatR;

namespace IFS.Service.Application.WorkTask.ChangeStatus;

public sealed class ChangeWorkTaskStatusHandler(IWorkTaskRepository workTaskRepository)
    : IRequestHandler<ChangeWorkTaskStatusRequest, Result<WorkTaskModel>>
{
    private readonly IWorkTaskRepository _workTaskRepository = workTaskRepository;
    public async Task<Result<WorkTaskModel>> Handle(
        ChangeWorkTaskStatusRequest request,
        CancellationToken cancellationToken)
    {
        Result<WorkTaskModel> currentWorkTask = await _workTaskRepository.GetWorkTask(
            request.TaskSeq);

        if (currentWorkTask.IsFailure)
        {
            return Result<WorkTaskModel>.Failure(currentWorkTask.Error);
        }

        if (currentWorkTask is null)
        {
            return Result<WorkTaskModel>.Failure(WorkTaskErrors.WorkTaskDoesNotExist);
        }

        if (currentWorkTask.Value.Objstate == request.Objstate)
        {
            return Result<WorkTaskModel>.Success(currentWorkTask.Value);
        }

        var changedStatus = await _workTaskRepository.ChangeStatus(
            request.TaskSeq,
            request.Objstate,
            currentWorkTask.Value.OdataEtag);

        if (changedStatus.IsFailure)
        {
            return Result<WorkTaskModel>.Failure(changedStatus.Error);
        }

        var updatedWorkTask = await _workTaskRepository.GetWorkTask(
            request.TaskSeq);

        if (updatedWorkTask.IsFailure)
        {
            return Result<WorkTaskModel>.Failure(updatedWorkTask.Error);
        }

        return Result<WorkTaskModel>.Success(updatedWorkTask.Value);
    }
}
