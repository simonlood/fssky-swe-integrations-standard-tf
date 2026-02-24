using IFS.Service.Domain.Abstractions;

namespace IFS.Service.Application.Common.CustomErrors;

public class ResourceErrors
{

    public static readonly Error ResourceNotExist =
     new("Resource entities on current employee does not exist.");
}
