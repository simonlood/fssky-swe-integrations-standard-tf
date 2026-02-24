using MediatR;
using TechApp.Application.Common.Helpers;
using TechApp.Application.Common.Interfaces;
using TechApp.Application.Requests.WorkOrderTimeType;
using TechApp.Domain.Abstractions;
using TechApp.Domain.Models;

namespace TechApp.Application.Handlers.WorkOrderTimeType;

public sealed class GetTimeTypesHandler : IRequestHandler<GetTimeTypesRequest, Result<List<TimeTypeModel>>>
{
    private readonly IWorkOrderTimeTypeHandlingRepository _workOrderTimeTypeHandlingRepository;

    public GetTimeTypesHandler(IWorkOrderTimeTypeHandlingRepository workOrderTimeTypeHandlingRepository)
    {
        _workOrderTimeTypeHandlingRepository = workOrderTimeTypeHandlingRepository;
    }
    public async Task<Result<List<TimeTypeModel>>> Handle(GetTimeTypesRequest request, CancellationToken cancellationToken)
    {
        var timeTypesResult = await _workOrderTimeTypeHandlingRepository.GetTimeTypes(QueryHelper.Build(("filter", request.Filter)));

        if (timeTypesResult.IsFailure)
        {
            return Result<List<TimeTypeModel>>.Failure(timeTypesResult.Error);
        }

        return Result<List<TimeTypeModel>>.Success(timeTypesResult.Value);
    }
}
