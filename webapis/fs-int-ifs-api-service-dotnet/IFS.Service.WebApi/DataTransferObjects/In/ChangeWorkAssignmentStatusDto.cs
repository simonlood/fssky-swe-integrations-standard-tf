namespace IFS.Service.WebApi.DataTransferObjects.In;

public record ChangeWorkAssignmentStatusDto(
    int TaskSeq,
    int ExecutionInstanceSeq,
    string WorkTaskObjstate);
