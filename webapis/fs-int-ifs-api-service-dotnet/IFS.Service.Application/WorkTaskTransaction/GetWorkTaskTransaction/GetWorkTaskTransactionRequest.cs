using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Models.IFSModels.WorkTaskTransaction;
using MediatR;

namespace IFS.Service.Application.WorkTaskTransaction.GetWorkTaskTransaction
{
    public record GetWorkTaskTransactionRequest(
        int TaskSeq,
        string? Filter,
        string? Select) : IRequest<Result<List<WorkTaskTransactionModel>>>;
}
