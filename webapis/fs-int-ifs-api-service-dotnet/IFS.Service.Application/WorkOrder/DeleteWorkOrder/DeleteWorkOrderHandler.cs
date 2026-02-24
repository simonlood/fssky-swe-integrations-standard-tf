using IFS.Service.Application.Common.Errors;
using IFS.Service.Application.Common.Helpers;
using IFS.Service.Application.Common.Interfaces.Repositories;
using IFS.Service.Domain.Abstractions;
using MediatR;

namespace IFS.Service.Application.WorkOrder.DeleteWorkOrder;

public sealed class DeleteWorkOrderHandler(
    IWorkOrderRepository workOrderRepository, 
    IWorkTaskRepository workTaskRepository)
    : IRequestHandler<DeleteWorkOrderRequest, Result<string>>
{
    private readonly IWorkOrderRepository _workOrderRepository = workOrderRepository;
    private readonly IWorkTaskRepository _workTaskRepository = workTaskRepository;
    public async Task<Result<string>> Handle(
        DeleteWorkOrderRequest request, 
        CancellationToken cancellationToken)
    {

        var workOrder = await _workOrderRepository.GetWorkOrder(
            request.WoNo);

        if(workOrder.IsFailure)
        {
            return Result<string>.Failure(workOrder.Error);
        }

        if(workOrder is null) 
        {
            return Result<string>.Failure(WorkOrderErrors.WorkOrderDoesNotExist);
        }

        /* Check WorkOrder Delete Constrain. No workTask on order */

        string selectQuery = $"WoNo eq {request.WoNo}";

        var workTask = await _workTaskRepository.GetWorkTasks(
            QueryHelper.Build(("filter", selectQuery)));

        if (workTask.IsFailure)
        {
            return Result<string>.Failure(workTask.Error);
        }

        if (workTask.Value.Count > 0)
        {
            return Result<string>.Failure(WorkOrderErrors.WorkTaskOnWorkOrder);
        }

        await _workOrderRepository.DeleteWorkOrder(
            request.WoNo,
            workOrder.Value.OdataEtag);

        return Result<string>.Success("Workorder was successfully deleted");
    }
}

