using IFS.Service.Application.Common.Helpers;
using IFS.Service.Application.Common.Interfaces.Repositories;
using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Models.IFSModels.WorkTask;
using MediatR;

namespace IFS.Service.Application.WorkTask.GetJtTaskCostLines;

public record GetJtTaskCostLinesRequest(string? Filter) : IRequest<Result<List<JtTaskCostLineModel>>>;

public sealed class GetJtTaskCostLinesHandler(IWorkTaskRepository workTaskRepository) :
    IRequestHandler<GetJtTaskCostLinesRequest, Result<List<JtTaskCostLineModel>>>
{
    private readonly IWorkTaskRepository _workTaskRepository = workTaskRepository;
    public async Task<Result<List<JtTaskCostLineModel>>> Handle(
        GetJtTaskCostLinesRequest request,
        CancellationToken cancellationToken)
    {
        var costLinesResult = await _workTaskRepository.GetWorkTaskCostLines(
            QueryHelper.Build(("filter", request.Filter)));

        // return error
        if (costLinesResult.IsFailure)
        {
            return Result<List<JtTaskCostLineModel>>.Failure(costLinesResult.Error);
        }

        return Result<List<JtTaskCostLineModel>>.Success(costLinesResult.Value);

    }
}
