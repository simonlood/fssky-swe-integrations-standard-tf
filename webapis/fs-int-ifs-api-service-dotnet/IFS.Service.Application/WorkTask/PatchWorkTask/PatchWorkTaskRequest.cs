using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Models.IFSModels.WorkTask;
using MediatR;

namespace IFS.Service.Application.WorkTask.PatchWorkTask;

public record PatchWorkTaskRequest(
    int TaskSeq,
    string? PriorityId,
    string? Description,
    string? LongDescription,
    string? InternalRemark,
    string? ReferenceNo,
    string? ReportedBy,
    string? CAffkod,
    string? Remark,
    string? ErrorCause,
    string? ErrorCauseLong,
    string? Contact,
    string? ContactPhoneNo,
    string? EMail,
    string? PerformedWork,
    string? LatestFinish,
    string? ErrorSymptom) : IRequest<Result<WorkTaskModel>>;

