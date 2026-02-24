using IFS.Service.Application.Common.Helpers;
using IFS.Service.Application.Common.Interfaces.Repositories;
using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Models.IFSModels.Resource;
using MediatR;

namespace IFS.Service.Application.Resource.PostResourceEmployee;

public sealed class PostResourceEmployeeHandler(IResourceRepository resourceRepository)
    : IRequestHandler<PostResourceEmployeeRequest, Result<ResourceEmployeeModel>>
{
    private readonly IResourceRepository _resourceRepository = resourceRepository;
    public async Task<Result<ResourceEmployeeModel>> Handle(
        PostResourceEmployeeRequest request,
        CancellationToken cancellationToken)
    {
        string payload = await JsonHelper.SerializeFromClassAsync(request);

        var resourceEmployee = await _resourceRepository.PostResourceEmployeeArray(payload, request.ResourceSeq);

        // return error
        if (resourceEmployee.IsFailure)
        {
            return Result<ResourceEmployeeModel>.Failure(resourceEmployee.Error);
        }

        return Result<ResourceEmployeeModel>.Success(resourceEmployee.Value);
    }
}
