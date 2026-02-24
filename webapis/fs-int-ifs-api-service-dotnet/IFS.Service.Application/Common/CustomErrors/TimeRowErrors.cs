using IFS.Service.Domain.Abstractions;

namespace IFS.Service.Application.Common.Errors;

public static class TimeRowErrors
{
    public static readonly Error TimeRowDoesNotExist =
        new("Timerow with does not exist on work task.");
}
