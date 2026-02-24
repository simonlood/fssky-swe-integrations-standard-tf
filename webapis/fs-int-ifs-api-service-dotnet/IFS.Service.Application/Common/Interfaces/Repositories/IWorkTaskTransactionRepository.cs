using IFS.Service.Application.WorkTaskTransaction.PatchWorkTaskTransaction;
using IFS.Service.Application.WorkTaskTransaction.PostWorkTaskTransaction;
using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Identifiers;
using IFS.Service.Domain.Models.IFSModels.WorkTaskTransaction;

namespace IFS.Service.Application.Common.Interfaces.Repositories
{
    public interface IWorkTaskTransactionRepository
    {
        Task<Result<List<WorkTaskTransactionModel>>> GetWorkTaskTransaction(int taskSeq, string filter = "");
        Task<Result<WorkTaskTransactionModel>> PostWorkTaskTransaction(PostWorkTaskTransactionRequest workTaskTransaction);
        Task<Result<WorkTaskTransactionModel>> PatchWorkTaskTransaction(int taskSeq, TransactionId transactionId, PatchWorkTaskTransactionRequest request);
        Task<Result<string>> DeleteWorkTaskTransaction(int taskSeq, string odataetag, TransactionId transactionId);
    }
}
