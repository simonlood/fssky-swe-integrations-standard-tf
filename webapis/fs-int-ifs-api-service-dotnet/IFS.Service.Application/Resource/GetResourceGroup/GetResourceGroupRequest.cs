using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Models.IFSModels.Resource;
using MediatR;

namespace IFS.Service.Application.Resource.GetResourceGroup;

public record GetResourceGroupRequest(
    string ResourceId,
    string ResourceParentId) : IRequest<Result<List<ResourceModel>>>;