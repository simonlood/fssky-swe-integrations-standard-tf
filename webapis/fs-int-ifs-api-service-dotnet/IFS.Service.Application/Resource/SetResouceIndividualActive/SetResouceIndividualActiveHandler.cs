using IFS.Service.Application.Common.CustomErrors;
using IFS.Service.Application.Common.Helpers;
using IFS.Service.Application.Common.Interfaces.Repositories;
using IFS.Service.Domain.Abstractions;
using MediatR;

namespace IFS.Service.Application.Resource.ChangeResouceIndividualStatus;

public record SetResouceIndividualActiveRequest(string ResourceId) : IRequest<Result<string>>;

public sealed class SetResouceIndividualActiveHandler(IResourceRepository resourceRepository)
    : IRequestHandler<SetResouceIndividualActiveRequest, Result<string>>
{
    private readonly IResourceRepository _resourceRepository = resourceRepository;
    public async Task<Result<string>> Handle(
        SetResouceIndividualActiveRequest request,
        CancellationToken cancellationToken)
    {

        var resource = await _resourceRepository.GetResourceIndividual(
            QueryHelper.Build(("filter", $"ResourceId eq '{request.ResourceId}'")));

        if (resource.IsFailure)
        {
            return Result<string>.Failure(resource.Error);
        }

        var resourceResult = resource.Value.FirstOrDefault();

        if (resourceResult is null)
        {
            return Result<string>.Failure(ResourceErrors.ResourceNotExist);
        }

        var resourceInd = await _resourceRepository.SetActive(
            resourceResult.Odataetag,
            resourceResult.ResourceSeq);

        if (resourceInd.IsFailure)
        {
            return Result<string>.Failure(resourceInd.Error);
        }

        return Result<string>.Success(resourceInd.Value);

    }
}
