using IFS.Service.Application.Common.Interfaces.Repositories;
using IFS.Service.Domain.Abstractions;
using MediatR;

namespace IFS.Service.Application.Resource.GetResourceConnSeq;
public sealed class GetResourceConnSeqHandler(IResourceRepository resourceRepository)
    : IRequestHandler<GetResourceConnSeqRequest, Result<string>>
{
    private readonly IResourceRepository _resourceRepository = resourceRepository;
    public async Task<Result<string>> Handle(
        GetResourceConnSeqRequest request, 
        CancellationToken cancellationToken)
    {
        var getResourceConnstring = await _resourceRepository.GetResourceConnectionSeq(
               request.ResourceSeq);

        // return error
        if (getResourceConnstring.IsFailure)
        {
            return Result<string>.Failure(getResourceConnstring.Error);
        }

        return Result<string>.Success(getResourceConnstring.Value);
    }
}

