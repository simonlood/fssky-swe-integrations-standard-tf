using IFS.Service.Application.Common.Helpers;
using IFS.Service.Application.Common.Interfaces.Repositories;
using IFS.Service.Domain.Abstractions;
using MediatR;

namespace IFS.Service.Application.Resource.PatchResourceConnection;

public sealed class PatchResourceConnectionHandler(IResourceRepository resourceRepository)
    : IRequestHandler<PatchResourceConnectionRequest, Result<string>>
{
    private readonly IResourceRepository _resourceRepository = resourceRepository;
    public async Task<Result<string>> Handle(
        PatchResourceConnectionRequest request, 
        CancellationToken cancellationToken)
    {
        string payload = await JsonHelper.SerializeFromClassAsync(new Dictionary<string, string?>
        {
            { "PrimaryParentGroup", null},
            { "PrimaryParentResourceSeq", null }
        });

        var patchResourceConnection = await _resourceRepository.PatchResourceConnectionCompanySite(
            payload, 
            request.ResourceConnectionSeq, 
            request.ResourceSeq);

        // return error
        if (patchResourceConnection.IsFailure)
        {
            return Result<string>.Failure(patchResourceConnection.Error);
        }

        return Result<string>.Success(patchResourceConnection.Value);
    }
}
