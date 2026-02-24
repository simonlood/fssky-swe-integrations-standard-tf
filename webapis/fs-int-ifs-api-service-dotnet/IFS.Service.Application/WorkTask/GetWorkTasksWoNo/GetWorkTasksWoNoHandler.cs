using IFS.Service.Application.Common.Helpers;
using IFS.Service.Application.Common.Interfaces.Repositories;
using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Models.IFSModels.WorkTask;
using MediatR;

namespace IFS.Service.Application.WorkTask.GetWorkTasks;

public sealed class GetWorkTasksWoNoHandler(IWorkTaskRepository workTaskRepository)
    : IRequestHandler<GetWorkTasksWoNoRequest, Result<List<WorkTaskModel>>>
{
    private readonly IWorkTaskRepository _workTaskRepository = workTaskRepository;
    public async Task<Result<List<WorkTaskModel>>> Handle(
        GetWorkTasksWoNoRequest request,
        CancellationToken cancellationToken)
    {
        string selectQuery = $"WoNo eq {request.WoNo}";

        var workTasks = await _workTaskRepository.GetWorkTasks(
            QueryHelper.Build(("filter", selectQuery), ("select", request.Select)));
     
        // return error
        if (workTasks.IsFailure)
        {
            return Result<List<WorkTaskModel>>.Failure(workTasks.Error);
        }

        return Result<List<WorkTaskModel>>.Success(workTasks.Value);
    }
}
