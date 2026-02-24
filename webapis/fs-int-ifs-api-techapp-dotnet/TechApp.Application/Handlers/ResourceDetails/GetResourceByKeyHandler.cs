using MediatR;
using TechApp.Application.Common.Interfaces;
using TechApp.Application.Requests.ResourceDetails;
using TechApp.Domain.Abstractions;
using TechApp.Domain.Models;

namespace TechApp.Application.Handlers.ResourceDetails;

public sealed class GetResourceByKeyHandler : IRequestHandler<GetResourceByKeyRequest, Result<ResourceModel>>
{
    private readonly IResourceDetailsHandlingRespository _resourceDetailsHandlingRespository;

    public GetResourceByKeyHandler(IResourceDetailsHandlingRespository resourceDetailsHandlingRespository)
    {
        _resourceDetailsHandlingRespository = resourceDetailsHandlingRespository;
    }

    public async Task<Result<ResourceModel>> Handle(GetResourceByKeyRequest request, CancellationToken cancellationToken)
    {
        var resourceResult = await _resourceDetailsHandlingRespository.GetResourceByKey(request.ResourceSeq);

        if (resourceResult.IsFailure)
        {
            return Result<ResourceModel>.Failure(resourceResult.Error);
        }

        return Result<ResourceModel>.Success(resourceResult.Value);
    }
}
