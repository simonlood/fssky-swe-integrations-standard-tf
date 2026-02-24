using IFS.Service.Domain.Abstractions;

namespace IFS.Service.Application.Common.Errors;

public class IFSCustomErrors
{
    public static Error CreateError(string errorMessage)
    {
        return new Error(errorMessage);
    }   
}
