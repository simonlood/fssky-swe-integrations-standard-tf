using IFS.Service.Application.Common.Interfaces.Repositories;
using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Models.IFSModels.Resource;
using MediatR;

namespace IFS.Service.Application.Resource.PostResourceDetails;

public sealed class PostResourceDetailsHandler(IResourceRepository resourceRepository)
    : IRequestHandler<PostResourceDetailsRequest, Result<List<ResourceDetailsModel>>>
{
    private readonly IResourceRepository _resourceRepository = resourceRepository;
    public async Task<Result<List<ResourceDetailsModel>>> Handle(
        PostResourceDetailsRequest request, 
        CancellationToken cancellationToken)
    {
        var resourceDetails = await _resourceRepository.PostResourceDetails(request);

        // return error
        if (resourceDetails.IsFailure)
        {
            return Result<List<ResourceDetailsModel>>.Failure(resourceDetails.Error);
        }

        return Result<List<ResourceDetailsModel>>.Success(resourceDetails.Value);
    }
}
