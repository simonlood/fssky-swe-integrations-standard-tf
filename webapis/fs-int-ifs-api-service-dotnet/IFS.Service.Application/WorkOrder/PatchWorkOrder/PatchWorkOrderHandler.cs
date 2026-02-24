using IFS.Service.Application.Common.Interfaces.Repositories;
using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Models.IFSModels.WorkOrder;
using MediatR;

namespace IFS.Service.Application.WorkOrder.PatchWorkOrder;

public class PatchWorkOrderHandler(IWorkOrderRepository workOrderRepository)
    : IRequestHandler<PatchWorkOrderRequest, Result<WorkOrderModel>>
{
    private readonly IWorkOrderRepository _workOrderRepository = workOrderRepository;
    public async Task<Result<WorkOrderModel>> Handle(
        PatchWorkOrderRequest request, 
        CancellationToken cancellationToken)
    {
        var workOrder = await _workOrderRepository.PatchWorkOrder(request);

        // return error
        if (workOrder.IsFailure)
        {
            return Result<WorkOrderModel>.Failure(workOrder.Error);
        }

        return Result<WorkOrderModel>.Success(workOrder.Value);
    }
}
