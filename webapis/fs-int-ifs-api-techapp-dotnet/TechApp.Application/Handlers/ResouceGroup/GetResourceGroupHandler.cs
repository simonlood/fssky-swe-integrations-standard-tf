using MediatR;
using TechApp.Application.Common.Interfaces;
using TechApp.Application.Requests.ResourceGroup;
using TechApp.Domain.Abstractions;
using TechApp.Domain.Models;
using TechApp.Application.Common.Helpers;

namespace TechApp.Application.Handlers.ResouceGroup;

public sealed class GetResourceGroupHandler : IRequestHandler<GetResourceGroupRequest, Result<List<ResourceGroupModel>>>
{
    private readonly IResourceGroupsHandlingRepository _resourceGroupsHandlingRepository;

    public GetResourceGroupHandler(IResourceGroupsHandlingRepository resourceGroupsHandlingRepository)
    {
        _resourceGroupsHandlingRepository = resourceGroupsHandlingRepository;
    }

    public async Task<Result<List<ResourceGroupModel>>> Handle(GetResourceGroupRequest request, CancellationToken cancellationToken)
    {
        var resourceGroupsResult = await _resourceGroupsHandlingRepository.GetResourceGroup(QueryHelper.Build(("filter", request.Filter)));

        if (resourceGroupsResult.IsFailure)
        {
            return Result<List<ResourceGroupModel>>.Failure(resourceGroupsResult.Error);
        }

        return Result<List<ResourceGroupModel>>.Success(resourceGroupsResult.Value);
    }
}
