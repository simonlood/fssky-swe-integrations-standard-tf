using IFS.Service.Application.Common.Interfaces.Repositories;
using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Models.IFSModels.Resource;
using MediatR;

namespace IFS.Service.Application.Resource.GetResource;

public sealed class GetResourceHandler(IResourceRepository resourceRepository)
    : IRequestHandler<GetResourceRequest, Result<List<ResourceModel>>>
{
    private readonly IResourceRepository _resourceRepository = resourceRepository;
    public async Task<Result<List<ResourceModel>>> Handle(
        GetResourceRequest request, 
        CancellationToken cancellationToken)
    {
        var resource = await _resourceRepository.GetResource(
            request.ResourceId);

        // return error
        if (resource.IsFailure)
        {
            return Result<List<ResourceModel>>.Failure(resource.Error);
        }
        
        return Result<List<ResourceModel>>.Success(resource.Value);
    }
}
