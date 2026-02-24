using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Models.IFSModels.WorkOrder;
using MediatR;

namespace IFS.Service.Application.WorkOrder.PostWorkOrder;

public class PostWorkOrderRequest : IRequest<Result<WorkOrderModel>>
{
    public string? OriginatingSystemId { get; set; }
    public string? ErrDescr { get; set; }
    public string? ErrDescrLo { get; set; }
    public string? ReportedBy { get; set; }
    public string? PriorityId { get; set; }
    public string? OrgCode { get; set; }
    public string? ErrDiscoverCode { get; set; }
    public string? WorkTypeId { get; set; }
    public string? MchCode { get; set; }
    public string? MchCodeContract { get; set; }
    public string? ErrCause { get; set; }
    public string? Contract { get; set; }
    public string? PhoneNo { get; set; }
    public string? EMail { get; set; }
    public string? CustomerNo { get; set; }
    public string? ContractId { get; set; }
    public int? LineNo { get; set; }
    public string? RegDate { get; set; }
    public string? ReferenceNo { get; set; }
    public string? Contact { get; set; }
    public string? LatestFinish { get; set; }
    public string? WorkMasterSignId { get; set; }
}