using IFS.Service.Application.Common.Helpers;
using IFS.Service.Application.Common.Interfaces.Repositories;
using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Models.IFSModels.Resource;
using MediatR;
using System.Resources;

namespace IFS.Service.Application.Resource.PostResourcePerson;

public sealed class PostResourcePersonHandler(IResourceRepository resourceRepository)
    : IRequestHandler<PostResourcePersonRequest, Result<ResourcePersonModel>>
{
    private readonly IResourceRepository _resourceRepository = resourceRepository;
    public async Task<Result<ResourcePersonModel>> Handle(
        PostResourcePersonRequest request, 
        CancellationToken cancellationToken)
    {
        string payload = await JsonHelper.SerializeFromClassAsync(new
        {
            request.PersonId,
            ResourceSeq = request.PayloadResourceSeq,
            request.ResourceParentSeq,
            request.UseHrSchedule,
            request.Utilization,
        });

        var resourcePerson = await _resourceRepository.PostResourcePerson(payload, request.ResourceSeq);

        // return error
        if (resourcePerson.IsFailure)
        {
            return Result<ResourcePersonModel>.Failure(resourcePerson.Error);
        }

        return Result<ResourcePersonModel>.Success(resourcePerson.Value);
    }
}
