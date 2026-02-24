using IFS.Service.Domain.Abstractions;

namespace IFS.Service.Application.Common.Errors;

public static class WorkTaskErrors
{
    public static readonly Error StatusNotMatching =
    new("Work task objectstate has no corresponding status on WorkTaskHandling." +
        "Try again with a different status");

    public static readonly Error WorkTaskDoesNotExist =
        new("Work task does not exist");

    public static readonly Error TimeRowOnWorkTask =
        new("Cannot delete work task beacuse there is at least one active timerow on it." +
            "Delete timerow first and try again.");
}
