namespace IFS.Service.WebApi.DataTransferObjects.In
{
    public record ChangeWorkAssignmentStatusByKeyDto(
        int TaskSeq,
        int ExecutionInstanceSeq,
        string WorkAssignmentObjstate);
}
