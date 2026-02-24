using IFS.Service.Application.Common.Helpers;
using IFS.Service.Application.Common.Interfaces.Repositories;
using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Models.IFSModels.WorkTask;
using MediatR;

namespace IFS.Service.Application.WorkTask.GetJtTaskSalesLines;

public record GetJtTaskSalesLinesRequest(string? Filter) : IRequest<Result<List<JtTaskSalesLinesModel>>>;

public sealed class GetJtTaskSalesLinesHandler(IWorkTaskRepository workTaskRepository)
    : IRequestHandler<GetJtTaskSalesLinesRequest, Result<List<JtTaskSalesLinesModel>>>
{
    private readonly IWorkTaskRepository _workTaskRepository = workTaskRepository;
    public async Task<Result<List<JtTaskSalesLinesModel>>> Handle(
        GetJtTaskSalesLinesRequest request,
        CancellationToken cancellationToken)
    {
        var salesLinesResult = await _workTaskRepository.GetWorkTaskSalesLines(
            QueryHelper.Build(("filter", request.Filter)));

        if (salesLinesResult.IsFailure)
        {
            return Result<List<JtTaskSalesLinesModel>>.Failure(salesLinesResult.Error);
        }

        return Result<List<JtTaskSalesLinesModel>>.Success(salesLinesResult.Value);
    }
}
