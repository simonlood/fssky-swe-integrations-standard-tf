using MediatR;
using TechApp.Application.Common.Helpers;
using TechApp.Application.Common.Interfaces;
using TechApp.Application.Requests.AffCodeParameter;
using TechApp.Domain.Abstractions;
using TechApp.Domain.Models;

namespace TechApp.Application.Handlers.AffCodeParameter;

public sealed class GetCAffkodParameterHandler : IRequestHandler<GetCAffkodParameterRequest, Result<List<CAffkodParameterModel>>>
{
    private readonly ICAffkodParametersHandlingRepository _cAffkodParametersHandlingRepository;

    public GetCAffkodParameterHandler(ICAffkodParametersHandlingRepository cAffkodParametersHandlingRepository)
    {
        _cAffkodParametersHandlingRepository = cAffkodParametersHandlingRepository;
    }

    public async Task<Result<List<CAffkodParameterModel>>> Handle(GetCAffkodParameterRequest request, CancellationToken cancellationToken)
    {
        var cAffkodParametersResult = await _cAffkodParametersHandlingRepository.GetCAffkodParameter(QueryHelper.Build(("filter", request.Filter)));

        if (cAffkodParametersResult.IsFailure)
        {
            return Result<List<CAffkodParameterModel>>.Failure(cAffkodParametersResult.Error);
        }

        return Result<List<CAffkodParameterModel>>.Success(cAffkodParametersResult.Value);
    }
}