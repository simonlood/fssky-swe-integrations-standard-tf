namespace IFS.Service.WebApi.DataTransferObjects.In;

public record PostResourceDetailsDto(
    string PersonId,
    int? Utilization,
    bool? UseHrSchedule,
    int? ResourceSeq,
    int ResourceParentSeq);
