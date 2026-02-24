using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Models.IFSModels.Resource;
using MediatR;

namespace IFS.Service.Application.Resource.PostResourcePerson;

public record PostResourcePersonRequest(
    string PersonId,
    int ResourceParentSeq,
    int ResourceSeq,
    int? PayloadResourceSeq,
    bool UseHrSchedule,
    int Utilization) : IRequest<Result<ResourcePersonModel>>;