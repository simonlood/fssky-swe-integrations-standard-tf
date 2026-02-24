namespace IFS.Service.WebApi.DataTransferObjects.In;

public record PatchWorkOrderDto(
    int WoNo,
    string? ReportedBy,
    string? OrgCode,
    string? WorkTypeId,
    string? MchCode,
    string? MchCodeContract,
    string? Contract,
    string? ReferenceNo,
    string? CustomerNo,
    string? WorkMasterSignId);