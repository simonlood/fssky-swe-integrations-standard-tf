using IFS.Service.Application.Common.Helpers;
using IFS.Service.Application.Common.Interfaces.Repositories;
using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Models.IFSModels.WorkTaskTransaction;
using MediatR;

namespace IFS.Service.Application.WorkTaskTransaction.GetWorkTaskTransaction
{
    public sealed class GetWorkTaskTransactionHandler(IWorkTaskTransactionRepository workTaskTransactionRepository) :
        IRequestHandler<GetWorkTaskTransactionRequest, Result<List<WorkTaskTransactionModel>>>
    {
        private readonly IWorkTaskTransactionRepository _workTaskTransactionRepository = workTaskTransactionRepository;
        public async Task<Result<List<WorkTaskTransactionModel>>> Handle(
            GetWorkTaskTransactionRequest request,
            CancellationToken cancellationToken)
        {
            var workTaskTransaction = await _workTaskTransactionRepository.GetWorkTaskTransaction(
                request.TaskSeq,
                QueryHelper.Build(
                    ("filter", request.Filter),
                    ("select", request.Select)));

            // return error
            if (workTaskTransaction.IsFailure)
            {
                return Result<List<WorkTaskTransactionModel>>.Failure(workTaskTransaction.Error);
            }

            return Result<List<WorkTaskTransactionModel>>.Success(workTaskTransaction.Value);
        }
    }
}
