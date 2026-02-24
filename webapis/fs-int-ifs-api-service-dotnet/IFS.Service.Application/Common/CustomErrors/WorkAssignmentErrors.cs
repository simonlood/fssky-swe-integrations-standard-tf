using IFS.Service.Domain.Abstractions;

namespace IFS.Service.Application.Common.Errors;

public static class WorkAssignmentErrors
{
    public static readonly Error StatusNotMatching =
        new("Work task objectstate has no corresponding status on WorkAssignmentsHandling." +
            "Try again with a different status");

    public static readonly Error AssignmentDoesNotExist =
        new("Assignment does not exist on work task");

}
