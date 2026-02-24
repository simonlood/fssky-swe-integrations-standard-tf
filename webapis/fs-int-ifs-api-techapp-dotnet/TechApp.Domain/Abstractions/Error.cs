using TechApp.Domain.ErrorMessages;

namespace TechApp.Domain.Abstractions;

public sealed class Error(string Code, string? Description = "No error description found.", IfsDbErrorMessage? IfsDbErrorMessage = null)
{
    public static readonly Error None = new(string.Empty);
}
