using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Models.IFSModels.Resource;
using MediatR;

namespace IFS.Service.Application.Resource.GetResource;

public record GetResourceRequest(
    string ResourceId) : IRequest<Result<List<ResourceModel>>>;

