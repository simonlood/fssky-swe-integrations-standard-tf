using IFS.Service.Application.Common.Helpers;
using IFS.Service.Application.Common.Interfaces.Repositories;
using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Models.IFSModels.WorkOrder;
using MediatR;

namespace IFS.Service.Application.WorkOrder.GetWorkOrder;

public sealed class GetWorkOrderHandler(IWorkOrderRepository workOrderRepository)
    : IRequestHandler<GetWorkOrderRequest, Result<WorkOrderModel>>
{
    private readonly IWorkOrderRepository _workOrderRepository = workOrderRepository;
    public async Task<Result<WorkOrderModel>> Handle(
        GetWorkOrderRequest request, 
        CancellationToken cancellationToken)
    {
        var workOrder = await _workOrderRepository.GetWorkOrder(
            request.WoNo,
            QueryHelper.Build(
                ("filter", request.Filter),
                ("select", request.Select)));

        // return error
        if (workOrder.IsFailure)
        {
            return Result<WorkOrderModel>.Failure(workOrder.Error);
        }

        return Result<WorkOrderModel>.Success(workOrder.Value);
    }
}
