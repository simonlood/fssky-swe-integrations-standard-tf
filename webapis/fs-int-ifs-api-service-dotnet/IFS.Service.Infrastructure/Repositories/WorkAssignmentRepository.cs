using IFS.Service.Application.Common.Errors;
using IFS.Service.Application.Common.Extensions;
using IFS.Service.Application.Common.Helpers;
using IFS.Service.Application.Common.Interfaces.Repositories;
using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Models.IFSModels.WorkAssignment;
using IFS.Service.Domain.Models.IFSModels.WorkTask;
using IFS.Service.Infrastructure.Extension;
using System.Text;

namespace IFS.Service.Infrastructure.Repositories;

public class WorkAssignmentRepository(IHttpClientFactory factory) : IWorkAssignmentRepository
{
    private readonly HttpClient _client = factory.CreateClient("IFSClient");
    private const string ServiceUri = "WorkAssignmentsHandling.svc/JtExecutionInstanceSet";

    public async Task<Result<List<WorkAssignmentModel>>> GetWorkAssignments(string filter = "")
    {
        string requestUri = $"{ServiceUri}{filter}";
        var response = await _client.GetAsync(requestUri);
        return await response.HandleResponseDefaultOrFailure<List<WorkAssignmentModel>>("GetWorkAssignments");
    }

    public async Task<Result<string>> PostWorkAssignment(int woNo, int resourceSeq)
    {
        Dictionary<string, int> assignment = new Dictionary<string, int>
        {{ "ResourceSeq", resourceSeq }, { "WoNo", woNo }};

        string payload = await JsonHelper.SerializeFromClassAsync(assignment);
        string requesUri = $"PrepareWorkOrderHandling.svc/CreateWaWithWoNo";
        var httpContent = new StringContent(payload, Encoding.UTF8, "application/json");
        var response = await _client.PostAsync(requesUri, httpContent);
        return await response.HandleStringResponseOrFailure("PostWorkAssignment");
    }

    public async Task<Result<string>> ChangeWorkAssignmentStatus(int taskSeq, int executionInstanceSeq,
        string WorkTaskObjstate, string odataetag)
    {
        string ifsStatusMethod = WorkTaskObjstate switch
        {
            "ACCEPTED" => "IfsApp.WorkAssignmentsHandling.JtExecutionInstance_Accept",
            "WORKSTARTED" => "IfsApp.WorkAssignmentsHandling.JtExecutionInstance_StartWork",
            "WORKDONE" => "IfsApp.WorkAssignmentsHandling.JtExecutionInstance_Complete",
            "REPORTED" => "IfsApp.WorkAssignmentsHandling.JtExecutionInstance_Complete",
            "CANCELED" => "IfsApp.WorkAssignmentsHandling.JtExecutionInstance_Cancel",
            _ => ""
        };

        if(ifsStatusMethod == "")
        {
            return Result<string>.Failure(WorkAssignmentErrors.StatusNotMatching);
        }

        var requestUri = $"{ServiceUri}(TaskSeq={taskSeq},ExecutionInstanceSeq={executionInstanceSeq})/{ifsStatusMethod}";
        var response = await _client.SendAsyncWithHeaders(HttpMethod.Post, requestUri, "{}", new Dictionary<string, string>()
        {
            ["If-Match"] = odataetag
        });

        return await response.HandleStringResponseOrFailure("ChangeWorkAssignmentStatus");
    }

    public async Task<Result<string>> ChangeWorkAssignmentStatusByKey(int taskSeq, int executionInstanceSeq,
    string WorkAssignmentObjstate, string odataetag)
    {
        string ifsStatusMethod = WorkAssignmentObjstate switch
        {
            "ACCEPTED" => "IfsApp.WorkAssignmentsHandling.JtExecutionInstance_Accept",
            "CANCELLED" => "IfsApp.WorkAssignmentsHandling.JtExecutionInstance_Cancel",
            "COMPLETED" => "IfsApp.WorkAssignmentsHandling.JtExecutionInstance_Complete",
            "HANDOVER" => "IfsApp.WorkAssignmentsHandling.JtExecutionInstance_DoHandover",
            "INCOMPLETED" => "IfsApp.WorkAssignmentsHandling.JtExecutionInstance_Incomplete",
            "ONROUTE" => "IfsApp.WorkAssignmentsHandling.JtExecutionInstance_Travel",
            "PENDINGCOMPLETION" => "IfsApp.WorkAssignmentsHandling.JtExecutionInstance_Pending",
            "WAITINGATLOCATION" => "IfsApp.WorkAssignmentsHandling.JtExecutionInstance_Arrived",
            "WORKSTARTED" => "IfsApp.WorkAssignmentsHandling.JtExecutionInstance_StartWork",
            _ => ""
        };

        if (ifsStatusMethod == "")
        {
            return Result<string>.Failure(WorkAssignmentErrors.StatusNotMatching);
        }

        var requestUri = $"{ServiceUri}(TaskSeq={taskSeq},ExecutionInstanceSeq={executionInstanceSeq})/{ifsStatusMethod}";
        var response = await _client.SendAsyncWithHeaders(HttpMethod.Post, requestUri, "{}", new Dictionary<string, string>()
        {
            ["If-Match"] = odataetag
        });

        return await response.HandleStringResponseOrFailure("ChangeWorkAssignmentStatusByKey");
    }

    /* properly escape filter */
    private string? EscapeFilter(string filter) =>
        filter is not null
        ? $"?$filter={Uri.EscapeDataString(filter)}"
        : filter;
}
