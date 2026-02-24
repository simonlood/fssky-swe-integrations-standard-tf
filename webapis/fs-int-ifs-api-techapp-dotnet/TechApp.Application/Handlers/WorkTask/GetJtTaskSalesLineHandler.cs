using MediatR;
using TechApp.Application.Common.Helpers;
using TechApp.Application.Common.Interfaces;
using TechApp.Application.Requests.WorkTask;
using TechApp.Domain.Abstractions;
using TechApp.Domain.Models;

namespace TechApp.Application.Handlers.WorkTask;

public sealed class GetJtTaskSalesLineHandler : IRequestHandler<GetJtTaskSalesLineRequest, Result<List<JtTaskSalesLineModel>>>
{
    private readonly IWorkTaskHandlingRepository _workTaskHandlingRepository;

    public GetJtTaskSalesLineHandler(IWorkTaskHandlingRepository workTaskHandlingRepository)
    {
        _workTaskHandlingRepository = workTaskHandlingRepository;
    }

    public async Task<Result<List<JtTaskSalesLineModel>>> Handle(GetJtTaskSalesLineRequest request, CancellationToken cancellationToken)
    {
        var jtTaskSalesLineResult = await _workTaskHandlingRepository.GetJtTaskSalesLine(QueryHelper.Build(("filter", request.Filter)));

        if (jtTaskSalesLineResult.IsFailure)
        {
            return Result<List<JtTaskSalesLineModel>>.Failure(jtTaskSalesLineResult.Error);
        }

        return Result<List<JtTaskSalesLineModel>>.Success(jtTaskSalesLineResult.Value);
    }
}
