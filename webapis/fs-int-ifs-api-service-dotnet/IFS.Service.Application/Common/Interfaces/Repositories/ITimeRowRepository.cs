using IFS.Service.Application.TimeRow.PostTimeRow;
using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Identifiers;
using IFS.Service.Domain.Models.IFSModels.TimeRow;

namespace IFS.Service.Application.Common.Interfaces.Repositories;

public interface ITimeRowRepository
{
    public Task<Result<List<TimeRowModel>>> GetTimeRows(int taskSeq, string filter = "");
    public Task<Result<TimeRowModel>> PostTimeRow(PostTimeRowRequest timerow);
    public Task<Result<TimeRowModel>> PatchTimeRow(string odataetag, int taskSeq,
        TransactionId transactionId, double quantity, string reportComment);
    public Task<Result<string>> DeleteTimeRow(string odataetag, int taskSeq, TransactionId transactionId);
}
