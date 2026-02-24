using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Models.IFSModels.WorkOrder;
using MediatR;

namespace IFS.Service.Application.WorkOrder.GetWorkOrder;

public record GetWorkOrderRequest(
    int WoNo,
    string? Filter,
    string? Select) : IRequest<Result<WorkOrderModel>>;
