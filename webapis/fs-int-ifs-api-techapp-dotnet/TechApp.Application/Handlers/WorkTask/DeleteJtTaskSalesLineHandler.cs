using MediatR;
using TechApp.Application.Common.Interfaces;
using TechApp.Application.Requests.WorkTask;
using TechApp.Domain.Abstractions;

namespace TechApp.Application.Handlers.WorkTask;

public sealed class DeleteJtTaskSalesLineHandler : IRequestHandler<DeleteJtTaskSalesLineRequest, Result<object?>>
{
    private readonly IWorkTaskHandlingRepository _workTaskHandlingRepository;

    public DeleteJtTaskSalesLineHandler(IWorkTaskHandlingRepository workTaskHandlingRepository)
    {
        _workTaskHandlingRepository = workTaskHandlingRepository;
    }

    public async Task<Result<object?>> Handle(DeleteJtTaskSalesLineRequest request, CancellationToken cancellationToken)
    {
        var deleteJtTaskSalesLineResult = await _workTaskHandlingRepository.DeleteJtTaskSalesLine(request.SalesLineSeq);

        if (deleteJtTaskSalesLineResult.IsFailure)
        {
            return Result<object?>.Failure(deleteJtTaskSalesLineResult.Error);
        }

        return deleteJtTaskSalesLineResult;
    }
}
