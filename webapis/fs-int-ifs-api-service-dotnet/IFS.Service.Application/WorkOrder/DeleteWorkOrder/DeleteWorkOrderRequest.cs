using IFS.Service.Domain.Abstractions;
using MediatR;
namespace IFS.Service.Application.WorkOrder.DeleteWorkOrder;

public record DeleteWorkOrderRequest(
    int WoNo) : IRequest<Result<string>>;
