using IFS.Service.Application.Common.Helpers;
using IFS.Service.Application.Common.Interfaces.Repositories;
using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Models.IFSModels.WorkTask;
using MediatR;

namespace IFS.Service.Application.WorkTask.GetWorkTasksOrgSysId;

public sealed class GetWorkTaskOrgSysIdHandler(
    IWorkTaskRepository workTaskRepository, 
    IWorkOrderRepository workOrderRepository)
    : IRequestHandler<GetWorkTaskOrgSysIdRequest, Result<List<WorkTaskModel>>>
{
    private readonly IWorkTaskRepository _workTaskRepository = workTaskRepository;
    private readonly IWorkOrderRepository _workOrderRepository = workOrderRepository;
    public async Task<Result<List<WorkTaskModel>>> Handle(
        GetWorkTaskOrgSysIdRequest request, 
        CancellationToken cancellationToken)
    {
       var workOrder = await _workOrderRepository.GetWorkOrderWithOrgSysId(
            request.OriginatingSystemId, 
            request.OriginatingSystem);

        // return error
        if (workOrder.IsFailure)
        {
            return Result<List<WorkTaskModel>>.Failure(workOrder.Error);
        }

        string selectQuery = $"WoNo eq {workOrder.Value.FirstOrDefault()!.WoNo}";

        var workTask = await _workTaskRepository.GetWorkTasks(
            QueryHelper.Build(("filter", selectQuery)));

        // return error
        if (workOrder.IsFailure)
        {
            return Result<List<WorkTaskModel>>.Failure(workTask.Error);
        }

        return Result<List<WorkTaskModel>>.Success(workTask.Value);

    }
}
