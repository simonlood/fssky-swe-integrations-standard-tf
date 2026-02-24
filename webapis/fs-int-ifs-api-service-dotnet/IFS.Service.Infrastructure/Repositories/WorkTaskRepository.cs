using IFS.Service.Application.Common.Errors;
using IFS.Service.Application.Common.Extensions;
using IFS.Service.Application.Common.Helpers;
using IFS.Service.Application.Common.Interfaces.Repositories;
using IFS.Service.Application.WorkTask.PatchWorkTask;
using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Models.IFSModels.WorkTask;
using IFS.Service.Infrastructure.Extension;
using System.Text;

namespace IFS.Service.Infrastructure.Repositories;

public class WorkTaskRepository(IHttpClientFactory factory) : IWorkTaskRepository
{
    private readonly HttpClient _client = factory.CreateClient("IFSClient");
    private const string ServiceUri = "WorkTaskHandling.svc/JtTaskSet";

    public async Task<Result<WorkTaskModel>> GetWorkTask(int taskSeq, string filter = "")
    {
        var requestUri = $"{ServiceUri}(TaskSeq={taskSeq}){filter}";
        var response = await _client.GetAsync(requestUri);
        return await response.HandleResponseDefaultOrFailure<WorkTaskModel>("GetWorkTask");
    }

    public async Task<Result<List<WorkTaskModel>>> GetWorkTasks(string filter)
    {
        var requestUri = $"{ServiceUri}{filter}";
        var response = await _client.GetAsync(requestUri);
        return await response.HandleResponseDefaultOrFailure<List<WorkTaskModel>>("GetWorkTasks");
    }

    public async Task<Result<WorkTaskModel>> PatchWorkTask(PatchWorkTaskRequest workTask)
    {
        string requestUri = $"{ServiceUri}(TaskSeq={workTask.TaskSeq})";
        string payload = await JsonHelper.SerializeFromClassAsync(workTask);
        var response = await _client.SendAsyncWithHeaders(HttpMethod.Patch, requestUri, payload, []);
        return await response.HandleResponseDefaultOrFailure<WorkTaskModel>("PatchWorkTask");
    }
    public async Task<Result<string>> DeleteWorkTask(int taskSeq, string odataetag)
    {
        string requestUri = $"{ServiceUri}(TaskSeq={taskSeq})";
        var response = await _client.SendAsyncWithHeaders(HttpMethod.Delete, requestUri, "", new Dictionary<string, string>()
        {
            ["If-Match"] = odataetag
        });
        return Result<string>.Success(response.ReasonPhrase ?? "Success");
    }

    public async Task<Result<string>> ChangeStatus(int taskSeq, string objstate, string odataetag)
    {
        string ifsStatusMethod = objstate switch
        {
            "RELEASED" => "IfsApp.WorkTaskHandling.JtTask.Release",
            "WORKSTARTED" => "IfsApp.WorkTaskHandling.JtTask.StartWork",
            "WORKDONE" => "IfsApp.WorkTaskHandling.JtTask.EndWork",
            "REPORTED" => "IfsApp.WorkTaskHandling.JtTask.Report",
            "FINISHED" => "IfsApp.WorkTaskHandling.JtTask.Finish",
            "CANCELED" => "IfsApp.WorkTaskHandling.JtTask.Cancel",
            "CANCELLED" => "IfsApp.WorkTaskHandling.JtTask.Cancel",
            "REOPEN" => "IfsApp.WorkTaskHandling.JtTask.ReOpen",
            _ => ""
        };

        if (ifsStatusMethod == "")
        {
            return Result<string>.Failure(WorkTaskErrors.StatusNotMatching);
        }

        var requestUri = $"{ServiceUri}(TaskSeq={taskSeq})/{ifsStatusMethod}";
        var response = await _client.SendAsyncWithHeaders(HttpMethod.Post, requestUri, "{}", new Dictionary<string, string>()
        {
            ["If-Match"] = odataetag
        });

        return await response.HandleStringResponseOrFailure("ChangeStatus");
    }

    public async Task<Result<string>> PatchSupplierInvoice(bool supplierInvioceStatus, int taskSeq)
    {
        var payload = await JsonHelper.SerializeFromClassAsync(new { CWaitingForSupInv = supplierInvioceStatus });
        var httpContent = new StringContent(payload, Encoding.UTF8, "application/json");
        string requestUri = $"{ServiceUri}(TaskSeq={taskSeq})";
        var response = await _client.PatchAsync(requestUri, httpContent);
        return await response.HandleStringResponseOrFailure("PatchSupplierInvoice");
    }

    // CostLines and SalesLines 
    public async Task<Result<List<JtTaskCostLineModel>>> GetWorkTaskCostLines(string filter)
    {
        var requestUri = $"WorkTaskHandling.svc/Reference_JtTaskCostLine{filter}";
        var response = await _client.GetAsync(requestUri);
        return await response.HandleResponseDefaultOrFailure<List<JtTaskCostLineModel>>("GetWorkTaskCostLines");
    }

    public async Task<Result<List<JtTaskSalesLinesModel>>> GetWorkTaskSalesLines(string filter)
    {
        var requestUri = $"WorkTaskHandling.svc/Reference_JtTaskSalesLine{filter}";
        var response = await _client.GetAsync(requestUri);
        return await response.HandleResponseDefaultOrFailure<List<JtTaskSalesLinesModel>>("GetWorkTaskSalesLines");
    }

}
