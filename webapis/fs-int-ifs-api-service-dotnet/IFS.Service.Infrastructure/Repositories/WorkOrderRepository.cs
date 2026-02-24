using IFS.Service.Application.Common.Extensions;
using IFS.Service.Application.Common.Helpers;
using IFS.Service.Application.Common.Interfaces.Repositories;
using IFS.Service.Application.WorkOrder.PatchWorkOrder;
using IFS.Service.Application.WorkOrder.PostWorkOrder;
using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Models.IFSModels.WorkOrder;
using IFS.Service.Infrastructure.Extension;
using System.Text;

namespace IFS.Service.Infrastructure.Repositories;

public class WorkOrderRepository(IHttpClientFactory factory) : IWorkOrderRepository
{
    private readonly HttpClient _client = factory.CreateClient("IFSClient");
    private const string ServiceUri = "ActiveWorkOrdersHandling.svc/ActiveSeparateSet";

    public async Task<Result<WorkOrderModel>> GetWorkOrder(int WoNo, string filter = "")
    {
        string requestUri = $"{ServiceUri}(WoNo={WoNo}){filter}";
        var response = await _client.GetAsync(requestUri);
        return await response.HandleResponseDefaultOrFailure<WorkOrderModel>("GetWorkOrders");
    }

    public async Task<Result<List<WorkOrderModel>>> GetWorkOrderWithOrgSysId(string originatingSystemId, string originatingSystem)
    {
        string requestUri = $"{ServiceUri}?$filter=OriginatingSystemId eq '{originatingSystemId}' and ReportedBy eq '{originatingSystem}'";
        var response = await _client.GetAsync(requestUri);
        return await response.HandleResponseDefaultOrFailure<List<WorkOrderModel>>("GetWorkOrders");
    }

    public async Task<Result<WorkOrderModel>> PostWorkOrder(PostWorkOrderRequest request)
    {
        string payload = await JsonHelper.SerializeFromClassAsync(request);
        var httpContent = new StringContent(payload, Encoding.UTF8, "application/json");
        var response = await _client.PostAsync(ServiceUri, httpContent);
        return await response.HandleResponseDefaultOrFailure<WorkOrderModel>("PostWorkOrder");
    }

    /* Fix this should not return a workordermodel has to be tested */
    public async Task<Result<WorkOrderModel>> DeleteWorkOrder(int WoNo, string odataetag)
    {
        string requestUri = $"{ServiceUri}(WoNo={WoNo})";
        var response = await _client.SendAsyncWithHeaders(HttpMethod.Delete, requestUri, "", new Dictionary<string, string>()
        {
            ["If-Match"] = odataetag
        });
        return await response.HandleResponseDefaultOrFailure<WorkOrderModel>("DeleteWorkOrder");
    }

    public async Task<Result<WorkOrderModel>> PatchWorkOrder(PatchWorkOrderRequest request)
    {
        string requestUri = $"{ServiceUri}(WoNo={request.WoNo})";
        string payload = await JsonHelper.SerializeFromClassAsync(request);
        var httpContent = new StringContent(payload, Encoding.UTF8, "application/json");
        var response = await _client.PatchAsync(requestUri, httpContent);
        return await response.HandleResponseDefaultOrFailure<WorkOrderModel>("PatchWorkOrder");
    }
}
