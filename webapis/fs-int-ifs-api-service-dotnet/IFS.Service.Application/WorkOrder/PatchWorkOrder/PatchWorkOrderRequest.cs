using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Models.IFSModels.WorkOrder;
using MediatR;

namespace IFS.Service.Application.WorkOrder.PatchWorkOrder;

public record PatchWorkOrderRequest(
    int WoNo,
    string? ReportedBy,
    string? OrgCode,
    string? WorkTypeId,
    string? MchCode,
    string? MchCodeContract,
    string? Contract,
    string? ReferenceNo,
    string? CustomerNo,
    string? WorkMasterSignId) : IRequest<Result<WorkOrderModel>>;

/* OriginatingSystem + OriginatingSystemId */
