using MediatR;
using TechApp.Application.Common.Helpers;
using TechApp.Application.Common.Interfaces;
using TechApp.Application.Requests.MaintenanceCauseCode;
using TechApp.Domain.Abstractions;
using TechApp.Domain.Models;

namespace TechApp.Application.Handlers.MaintenanceCauseCode;

public sealed class GetMaintenanceCauseCodeHandler : IRequestHandler<GetMaintenanceCauseCodeRequest, Result<List<MaintenanceCauseCodeModel>>>
{
    private readonly IMaintenanceCausesHandlingRepository _maintenanceCausesHandlingRepository;

    public GetMaintenanceCauseCodeHandler(IMaintenanceCausesHandlingRepository maintenanceCausesHandlingRepository)
    {
        _maintenanceCausesHandlingRepository = maintenanceCausesHandlingRepository;
    }

    public async Task<Result<List<MaintenanceCauseCodeModel>>> Handle(GetMaintenanceCauseCodeRequest request, CancellationToken cancellationToken)
    {
        
        var maintenanceCauseCodeResult = await _maintenanceCausesHandlingRepository.GetMaintenanceCauseCode(QueryHelper.Build(("filter", request.Filter)));

        if (maintenanceCauseCodeResult.IsFailure)
        {
            return Result<List<MaintenanceCauseCodeModel>>.Failure(maintenanceCauseCodeResult.Error);
        }

        return Result<List<MaintenanceCauseCodeModel>>.Success(maintenanceCauseCodeResult.Value);
    }
}
