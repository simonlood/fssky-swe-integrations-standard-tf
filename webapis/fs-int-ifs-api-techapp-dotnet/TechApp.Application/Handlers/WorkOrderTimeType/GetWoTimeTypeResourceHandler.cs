using MediatR;
using TechApp.Application.Common.Helpers;
using TechApp.Application.Common.Interfaces;
using TechApp.Application.Requests.WorkOrderTimeType;
using TechApp.Domain.Abstractions;
using TechApp.Domain.Models;

namespace TechApp.Application.Handlers.WorkOrderTimeType;

public sealed class GetWoTimeTypeResourceHandler : IRequestHandler<GetWoTimeTypeResourceRequest, Result<List<WoTimeTypeResourceModel>>>
{
    private readonly IWorkOrderTimeTypeHandlingRepository _workOrderTimeTypeHandlingRepository;

    public GetWoTimeTypeResourceHandler(IWorkOrderTimeTypeHandlingRepository workOrderTimeTypeHandlingRepository)
    {
        _workOrderTimeTypeHandlingRepository = workOrderTimeTypeHandlingRepository;
    }

    public async Task<Result<List<WoTimeTypeResourceModel>>> Handle(GetWoTimeTypeResourceRequest request, CancellationToken cancellationToken)
    {
        var woTimeTypeResourceResult = await _workOrderTimeTypeHandlingRepository.GetWoTimeTypeResources(QueryHelper.Build(("filter", request.Filter)));

        if (woTimeTypeResourceResult.IsFailure)
        {
            return Result<List<WoTimeTypeResourceModel>>.Failure(woTimeTypeResourceResult.Error);
        }

        return Result<List<WoTimeTypeResourceModel>>.Success(woTimeTypeResourceResult.Value);
    }
}
