using IFS.Service.Domain.Abstractions;

namespace IFS.Service.Application.Common.Errors;

public class WorkOrderErrors
{
    public static readonly Error WorkOrderDoesNotExist =
        new("Work order does not exist on work task");

    public static readonly Error WorkTaskOnWorkOrder =
       new("Work order cannot be deleted since it has at least one active worktask");
}
