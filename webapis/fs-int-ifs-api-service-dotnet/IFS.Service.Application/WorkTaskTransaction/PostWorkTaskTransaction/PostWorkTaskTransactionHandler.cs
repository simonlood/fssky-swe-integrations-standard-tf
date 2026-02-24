using IFS.Service.Application.Common.Interfaces.Repositories;
using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Models.IFSModels.WorkTaskTransaction;
using MediatR;

namespace IFS.Service.Application.WorkTaskTransaction.PostWorkTaskTransaction
{
    public sealed class PostWorkTaskTransactionHandler(IWorkTaskTransactionRepository workTaskTransactionRepository)
        : IRequestHandler<PostWorkTaskTransactionRequest, Result<WorkTaskTransactionModel>>
    {
        private readonly IWorkTaskTransactionRepository _workTaskTransactionRepository = workTaskTransactionRepository;
        public async Task<Result<WorkTaskTransactionModel>> Handle(PostWorkTaskTransactionRequest request, CancellationToken cancellationToken)
        {
            var workTaskTransaction = await _workTaskTransactionRepository.PostWorkTaskTransaction(request);

            if (workTaskTransaction.IsFailure)
            {
                return Result<WorkTaskTransactionModel>.Failure(workTaskTransaction.Error);
            }

            return Result<WorkTaskTransactionModel>.Success(workTaskTransaction.Value);
        }
    }
}
