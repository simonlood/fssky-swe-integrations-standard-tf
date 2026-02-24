using IFS.Service.Application.WorkOrder.PatchWorkOrder;
using IFS.Service.Application.WorkOrder.PostWorkOrder;
using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Models.IFSModels.WorkOrder;

namespace IFS.Service.Application.Common.Interfaces.Repositories;

public interface IWorkOrderRepository
{
    public Task<Result<WorkOrderModel>> PostWorkOrder(PostWorkOrderRequest request);
    public Task<Result<WorkOrderModel>> GetWorkOrder(int WoNo, string filter = "");
    public Task<Result<List<WorkOrderModel>>> GetWorkOrderWithOrgSysId(string originatingSystemId, string originatingSystem);
    public Task<Result<WorkOrderModel>> DeleteWorkOrder(int WoNo, string odataetag);
    public Task<Result<WorkOrderModel>> PatchWorkOrder(PatchWorkOrderRequest request);
}
