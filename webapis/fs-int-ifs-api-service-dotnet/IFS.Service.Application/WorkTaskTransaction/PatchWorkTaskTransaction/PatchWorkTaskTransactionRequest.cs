using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Models.IFSModels.WorkTaskTransaction;
using MediatR;

namespace IFS.Service.Application.WorkTaskTransaction.PatchWorkTaskTransaction
{
    public record PatchWorkTaskTransactionRequest(
        double? Quantity,
        string? ReportComment,
        int TaskSeq,
        DateTime? TransactionDate,
        string? ResourceGroup,
        int? ResourceGroupSeq,
        string? TimeTypeId,
        int TransactionId,
        string? Objstate,
        string OdataEtag) : IRequest<Result<WorkTaskTransactionModel>>;
}
