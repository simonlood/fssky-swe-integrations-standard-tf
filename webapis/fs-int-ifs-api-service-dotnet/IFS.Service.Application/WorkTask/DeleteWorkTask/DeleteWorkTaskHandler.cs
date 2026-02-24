using IFS.Service.Application.Common.Errors;
using IFS.Service.Application.Common.Interfaces.Repositories;
using IFS.Service.Domain.Abstractions;
using MediatR;

namespace IFS.Service.Application.WorkTask.DeleteWorkTask;

public sealed class DeleteWorkTaskHandler(
    IWorkTaskRepository workTaskRepository,
    ITimeRowRepository timeRowRepository)
    : IRequestHandler<DeleteWorkTaskRequest, Result<string>>
{
    private readonly IWorkTaskRepository _workTaskRepository = workTaskRepository;
    private readonly ITimeRowRepository _timeRowRepository = timeRowRepository;
    public async Task<Result<string>> Handle(
        DeleteWorkTaskRequest request, 
        CancellationToken cancellationToken)
    {
        /* Check if workTask exist */
        var existingWorktask = await _workTaskRepository.GetWorkTask(request.TaskSeq);


        // return error
        if (existingWorktask.IsFailure)
        {
            return Result<string>.Failure(existingWorktask.Error);
        }

        if (existingWorktask is null)
        {
            return Result<string>.Failure(WorkTaskErrors.WorkTaskDoesNotExist);
        }

        /* Check work task delete constrain. No timerow. */ 

        var timerows = await _timeRowRepository.GetTimeRows(
            (int)existingWorktask.Value.TaskSeq!, "");

        if(timerows.IsFailure)
        {
            return Result<string>.Failure(timerows.Error);
        }

        if (timerows.Value.Count > 0)
        {
            return Result<string>.Failure(WorkTaskErrors.TimeRowOnWorkTask);
        }

        var deltedWt = await _workTaskRepository.DeleteWorkTask(
            request.TaskSeq,
            existingWorktask.Value.OdataEtag);

        if( deltedWt.IsFailure )
        {
            return Result<string>.Failure(deltedWt.Error);
        }

        return Result<string>.Success(deltedWt.Value);
    }
}
