using IFS.Service.Application.Common.Interfaces.Repositories;
using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Models.IFSModels.Resource;
using MediatR;

namespace IFS.Service.Application.Resource.GetResourceDetails;

public sealed class GetResourceDetailsHandler(IResourceRepository resourceRepository)
    : IRequestHandler<GetResourceDetailsRequest, Result<List<ResourceDetailsModel>>>
{
    private readonly IResourceRepository _resourceRepository = resourceRepository;
    public async Task<Result<List<ResourceDetailsModel>>> Handle(
        GetResourceDetailsRequest request, 
        CancellationToken cancellationToken)
    {
        var resourceDetails = await _resourceRepository.GetResourceDetails(
                request.ResourceParentId);

        // return error
        if (resourceDetails.IsFailure)
        {
            return Result<List<ResourceDetailsModel>>.Failure(resourceDetails.Error);
        }

        return Result<List<ResourceDetailsModel>>.Success(resourceDetails.Value);
    }
}
