namespace IFS.Service.Domain.Identifiers;

public readonly record struct ResourceParentId(string Value)
{
    public static ResourceParentId Create(string str) => new(str);
}
