using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Models.IFSModels.Resource;
using MediatR;

namespace IFS.Service.Application.Resource.GetResourceDetails;

public record GetResourceDetailsRequest(
    string ResourceParentId) : IRequest<Result<List<ResourceDetailsModel>>>;

