using IFS.Service.Domain.IFSCustom;

namespace IFS.Service.Domain.Abstractions;

public sealed record Error(string Code, string? Description = "No error description found.", IFSDBErrorMessage? IfsDbErrorMsg = null)
{
    public static readonly Error None = new(string.Empty);
}