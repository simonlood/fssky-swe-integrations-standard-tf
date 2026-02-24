using IFS.Service.Application.Common.Extensions;
using IFS.Service.Application.Common.Helpers;
using IFS.Service.Application.Common.Interfaces.Repositories;
using IFS.Service.Application.WorkTaskTransaction.PatchWorkTaskTransaction;
using IFS.Service.Application.WorkTaskTransaction.PostWorkTaskTransaction;
using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Identifiers;
using IFS.Service.Domain.Models.IFSModels.WorkTaskTransaction;
using IFS.Service.Infrastructure.Extension;
using System.Text;

namespace IFS.Service.Infrastructure.Repositories
{
    public class WorkTaskTransactionRepository(IHttpClientFactory factory) : IWorkTaskTransactionRepository
    {
        private readonly HttpClient _client = factory.CreateClient("IFSClient");
        private const string ServiceUri = "WorkTaskHandling.svc/JtTaskSet";

        public async Task<Result<List<WorkTaskTransactionModel>>> GetWorkTaskTransaction(int taskSeq, string filter = "")
        {
            var requestUri = $"{ServiceUri}(TaskSeq={taskSeq})/WorkTaskTransactionArray{filter}";
            var response = await _client.GetAsync(requestUri);
            return await response.HandleResponseDefaultOrFailure<List<WorkTaskTransactionModel>>("GetTimeRows");
        }

        public async Task<Result<WorkTaskTransactionModel>> PostWorkTaskTransaction(PostWorkTaskTransactionRequest workTaskTransaction)
        {
            string payload = await JsonHelper.SerializeFromClassAsync(workTaskTransaction);
            string filter = $"(TaskSeq={workTaskTransaction.TaskSeq})/WorkTaskTransactionArray";
            var requestUri = $"{ServiceUri}{filter}";
            var httpContent = new StringContent(payload, Encoding.UTF8, "application/json");
            var response = await _client.PostAsync(requestUri, httpContent);
            return await response.HandleResponseDefaultOrFailure<WorkTaskTransactionModel>("PostWorkTaskTransaction");
        }

        public async Task<Result<WorkTaskTransactionModel>> PatchWorkTaskTransaction(int taskSeq, TransactionId transactionId, PatchWorkTaskTransactionRequest request)
        {
            string payload = await JsonHelper.SerializeFromClassAsync(new {
                request.Quantity,
                request.ReportComment,
                request.TransactionDate,
                request.ResourceGroup,
                request.ResourceGroupSeq,
                request.Objstate,
                request.TimeTypeId
            });
            string filter = $"(TaskSeq={taskSeq})/WorkTaskTransactionArray(TaskSeq={taskSeq},TransactionId={transactionId.Value})";
            string requestUri = $"{ServiceUri}{filter}";
            var response = await _client.SendAsyncWithHeaders(HttpMethod.Patch, requestUri, payload, new Dictionary<string, string>()
            {
                ["If-Match"] = request.OdataEtag
            });
            return await response.HandleResponseDefaultOrFailure<WorkTaskTransactionModel>("PatchWorkTaskTransaction");
        }

        public async Task<Result<string>> DeleteWorkTaskTransaction(int taskSeq, string odataetag, TransactionId transactionId)
        {
            string filter = $"(TaskSeq={taskSeq})/WorkTaskTransactionArray(TaskSeq={taskSeq},TransactionId={transactionId.Value})";
            string requestUri = $"{ServiceUri}{filter}";
            var response = await _client.SendAsyncWithHeaders(HttpMethod.Delete, requestUri, "", new Dictionary<string, string>()
            {
                ["If-Match"] = odataetag
            });

            return await response.HandleStringResponseOrFailure("DeleteWorkTaskTransaction");
        }
    }
}
