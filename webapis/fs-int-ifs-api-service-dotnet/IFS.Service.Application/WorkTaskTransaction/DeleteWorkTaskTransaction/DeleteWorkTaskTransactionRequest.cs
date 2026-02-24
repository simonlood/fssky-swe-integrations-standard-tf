using IFS.Service.Domain.Abstractions;
using MediatR;

namespace IFS.Service.Application.WorkTaskTransaction.DeleteWorkTaskTransaction
{
    public record DeleteWorkTaskTransactionRequest(
        int TaskSeq,
        int TransactionId,
        string OdataEtag) : IRequest<Result<string>>;
}
