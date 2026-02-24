namespace IFS.Service.WebApi.DataTransferObjects.In;

public record PatchWorkTaskDto(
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
    string? ErrorSymptom);