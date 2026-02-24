using MediatR;
using TechApp.Application.Common.Interfaces;
using TechApp.Application.Requests.ResourceDetails;
using TechApp.Domain.Abstractions;
using TechApp.Domain.Models;

namespace TechApp.Application.Handlers.ResourceDetails;

public sealed class GetResourcePersonHandler : IRequestHandler<GetResourcePersonRequest, Result<ResourcePersonModel>>
{
    private readonly IResourceDetailsHandlingRespository _resourceDetailsHandlingRespository;

    public GetResourcePersonHandler(IResourceDetailsHandlingRespository resourceDetailsHandlingRespository)
    {
        _resourceDetailsHandlingRespository = resourceDetailsHandlingRespository;
    }

    public async Task<Result<ResourcePersonModel>> Handle(GetResourcePersonRequest request, CancellationToken cancellation)
    {
        var resourcePersonResult = await _resourceDetailsHandlingRespository.GetResourcePersonByKey(request.PersonId);

        if (resourcePersonResult.IsFailure)
        {
            return Result<ResourcePersonModel>.Failure(resourcePersonResult.Error);
        }

        return Result<ResourcePersonModel>.Success(resourcePersonResult.Value);
    }
}
