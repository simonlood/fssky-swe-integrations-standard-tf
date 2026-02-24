using IFS.Service.Application.Common.Interfaces.Repositories;
using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Identifiers;
using IFS.Service.Domain.Models.IFSModels.WorkTaskTransaction;
using MediatR;

namespace IFS.Service.Application.WorkTaskTransaction.PatchWorkTaskTransaction
{
    public class PatchWorkTaskTransactionHandler(IWorkTaskTransactionRepository workTaskTransactionRepository)
        : IRequestHandler<PatchWorkTaskTransactionRequest, Result<WorkTaskTransactionModel>>
    {
        private readonly IWorkTaskTransactionRepository _workTaskTransactionRepository = workTaskTransactionRepository;
        public async Task<Result<WorkTaskTransactionModel>> Handle(
            PatchWorkTaskTransactionRequest request,
            CancellationToken cancellationToken)
        {
            var workTaskTransaction = await _workTaskTransactionRepository.PatchWorkTaskTransaction(request.TaskSeq, TransactionId.Create(request.TransactionId), request);

            // return error
            if (workTaskTransaction.IsFailure)
            {
                return Result<WorkTaskTransactionModel>.Failure(workTaskTransaction.Error);
            }

            return Result<WorkTaskTransactionModel>.Success(workTaskTransaction.Value);
        }
    }
}
