
namespace IFS.Service.WebApi.DataTransferObjects.Out;

public record WorkTaskDto
{
    public string? OdataEtag { get; init; }
    public string? Objstate { get; init; }
    public int? TaskSeq { get; init; }
    public int? WoNo { get; init; }
    public string? OriginatingSystemId { get; init; }
    public string? ResourceId { get; init; }
    public string? ResourceName { get; init; }
    public string? ResourcePhone { get; init; }
    public string? CustomerStatus { get; init; }
    public string? WoObjState { get; init; }
    public string? Site { get; init; }
    public string? OrganizationId { get; init; }
    public string? CustomerNo { get; init; }
    public string? OrganizationSite { get; init; }
    public string? ReportedObjectSite { get; init; }
    public string? ReportedObjectId { get; init; }
    public string? ReportedObjectDescription { get; init; }
    public string? ReportedObjConnLuNameDb { get; init; }
    public string? ActualObjectSite { get; init; }
    public string? ActualObjectId { get; init; }
    public string? ActualObjectDescription { get; init; }
    public string? ActualObjConnLuNameDb { get; init; }
    public string? ReportedObjConnRowkey { get; init; }
    public string? ActualObjConnRowkey { get; init; }
    public string? Company { get; init; }
    public string? PriorityId { get; init; }
    public string? WorkTypeId { get; init; }
    public string? Description { get; init; }
    public string? LongDescription { get; init; }
    public string? ReferenceNo { get; init; }
    public DateTime? CreatedDate { get; init; }
    public string? ReportedBy { get; init; }
    public DateTime? ActualStart { get; init; }
    public DateTime? ActualFinish { get; init; }
    public DateTime? LatestStart { get; init; }
    public DateTime? LatestFinish { get; init; }
    public string? CancelCause { get; init; }
    public string? ErrorDiscoverCode { get; init; }
    public string? CAffkod { get; init; }
    public string? Remark { get; init; }
    public string? InternalRemark { get; init; }
    public string? ErrorCause { get; init; }
    public string? ErrorCauseLong { get; init; }
    public string? ErrorSymptom { get; init; }
    public string? ContractId { get; init; }
    public int? LineNo { get; init; }
    public double? Duration { get; init; }
    public string? Contact { get; init; }
    public string? ContactPhoneNo { get; init; }
    public string? EMail { get; init; }
    public string? PerformedWork { get; init; }
    public DateTime? ChangedDate { get; init; }
}