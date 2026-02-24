using TechApp.Domain.Abstractions;

namespace TechApp.Application.Common.Errors;

public static class IfsCustomError
{
    public static Error CreateError(string errorMessage)
    {
        return new Error(errorMessage);
    }
}
