using IFS.Service.Application.Common.Interfaces.Repositories;
using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Identifiers;
using MediatR;

namespace IFS.Service.Application.WorkTaskTransaction.DeleteWorkTaskTransaction
{
    public class DeleteWorkTaskTransactionHandler(IWorkTaskTransactionRepository workTaskTransactionRepository)
        : IRequestHandler<DeleteWorkTaskTransactionRequest, Result<string>>
    {
        private readonly IWorkTaskTransactionRepository _workTaskTransactionRepository = workTaskTransactionRepository;
        public async Task<Result<string>> Handle(
            DeleteWorkTaskTransactionRequest request,
            CancellationToken cancellationToken)
        {
            var workTaskTransaction = await _workTaskTransactionRepository.DeleteWorkTaskTransaction(request.TaskSeq, request.OdataEtag, TransactionId.Create(request.TransactionId));

            // return error
            if (workTaskTransaction.IsFailure)
            {
                return Result<string>.Failure(workTaskTransaction.Error);
            }

            return Result<string>.Success("Work Task Transaction was successfully deleted.");
        }
    }
}
