using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Models.IFSModels.Resource;
using MediatR;

namespace IFS.Service.Application.Resource.PostResourceDetails;

public record PostResourceDetailsRequest(
    string PersonId,
    int? Utilization,
    bool? UseHrSchedule,
    int? ResourceSeq,
    int ResourceParentSeq) : IRequest<Result<List<ResourceDetailsModel>>>;

