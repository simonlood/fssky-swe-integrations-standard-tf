using IFS.Service.Application.Common.Interfaces.Repositories;
using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Models.IFSModels.Resource;
using MediatR;

namespace IFS.Service.Application.Resource.GetResourceGroup;

public sealed class GetResourceGroupHandler(IResourceRepository resourceRepository)
    : IRequestHandler<GetResourceGroupRequest, Result<List<ResourceModel>>>
{
    private readonly IResourceRepository _resourceRepository = resourceRepository;
    public async Task<Result<List<ResourceModel>>> Handle(
        GetResourceGroupRequest request,
        CancellationToken cancellationToken)
    {
        var resources = await _resourceRepository.GetResourceGroup(
            request.ResourceId,
            request.ResourceParentId);

        // return error
        if (resources.IsFailure)
        {
            return Result<List<ResourceModel>>.Failure(resources.Error);
        }

        return Result<List<ResourceModel>>.Success(resources.Value);
    }
}
