using IFS.Service.Application.Common.Extensions;
using IFS.Service.Application.Common.Helpers;
using IFS.Service.Application.Common.Interfaces.Repositories;
using IFS.Service.Application.TimeRow.PostTimeRow;
using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Identifiers;
using IFS.Service.Domain.Models.IFSModels.TimeRow;
using IFS.Service.Infrastructure.Extension;
using System.Text;

namespace IFS.Service.Infrastructure.Repositories;

public class TimeRowRepository(IHttpClientFactory factory) : ITimeRowRepository
{
    private readonly HttpClient _client = factory.CreateClient("IFSClient");
    private const string ServiceUri = "WorkTaskHandling.svc/JtTaskSet";

    public async Task<Result<List<TimeRowModel>>> GetTimeRows(int taskSeq, string filter = "")
    {
        var requestUri = $"{ServiceUri}(TaskSeq={taskSeq})/WorkTaskTransactionArray{filter}";
        var response = await _client.GetAsync(requestUri);
        return await response.HandleResponseDefaultOrFailure<List<TimeRowModel>>("GetTimeRows");
    }

    public async Task<Result<TimeRowModel>> PostTimeRow(PostTimeRowRequest timerow)
    {
        string payload = await JsonHelper.SerializeFromClassAsync(timerow);
        string filter = $"(TaskSeq={timerow.TaskSeq})/WorkTaskTransactionArray";
        var requestUri = $"{ServiceUri}{filter}";
        var httpContent = new StringContent(payload, Encoding.UTF8, "application/json");
        var response = await _client.PostAsync(requestUri, httpContent);
        return await response.HandleResponseDefaultOrFailure<TimeRowModel>("PostTimeRow");
    }

    public async Task<Result<TimeRowModel>> PatchTimeRow(string odataetag, int taskSeq, TransactionId transactionId, double quantity, string reportComment)
    {
        string payload = await JsonHelper.SerializeFromClassAsync(new { Quantity = quantity, ReportComment = reportComment });
        string filter = $"(TaskSeq={taskSeq})/WorkTaskTransactionArray(TaskSeq={taskSeq},TransactionId={transactionId.Value})";
        string requestUri = $"{ServiceUri}{filter}";
        var response = await _client.SendAsyncWithHeaders(HttpMethod.Patch, requestUri, payload, new Dictionary<string, string>()
        {
            ["If-Match"] = odataetag
        });
        return await response.HandleResponseDefaultOrFailure<TimeRowModel>("PatchTimeRow");
    }

    public async Task<Result<string>> DeleteTimeRow(string odataetag, int taskSeq, TransactionId transactionId)
    {
        string filter = $"(TaskSeq={taskSeq})/WorkTaskTransactionArray(TaskSeq={taskSeq},TransactionId={transactionId.Value})";
        string requestUri = $"{ServiceUri}{filter}";
        var response = await _client.SendAsyncWithHeaders(HttpMethod.Delete, requestUri, "", new Dictionary<string, string>()
        {
            ["If-Match"] = odataetag
        });

        return await response.HandleStringResponseOrFailure("DeleteTimeRow");
    }
}