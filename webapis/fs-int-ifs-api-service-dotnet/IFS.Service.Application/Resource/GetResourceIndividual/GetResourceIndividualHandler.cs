using IFS.Service.Application.Common.Helpers;
using IFS.Service.Application.Common.Interfaces.Repositories;
using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Models.IFSModels.Resource;
using MediatR;

namespace IFS.Service.Application.Resource.GetResourceIndividual;


public record GetResourceIndividualRequest(
    string? Filter, string? Select) : IRequest<Result<List<ResourceIndividualModel>>>;


public sealed class GetResourceIndividualHandler(IResourceRepository resourceRepository)
    : IRequestHandler<GetResourceIndividualRequest, Result<List<ResourceIndividualModel>>>
{
    private readonly IResourceRepository _resourceRepository = resourceRepository;

    public async Task<Result<List<ResourceIndividualModel>>> Handle(
        GetResourceIndividualRequest request,
        CancellationToken cancellationToken)
    {
        string filter = QueryHelper.Build(
            ("filter", request.Filter),
            ("select", request.Select));

        var resourceInd = await _resourceRepository.GetResourceIndividual(filter);

        if (resourceInd.IsFailure)
        {
            return Result<List<ResourceIndividualModel>>.Failure(resourceInd.Error);
        }

        return Result<List<ResourceIndividualModel>>.Success(resourceInd.Value);
    }
}
