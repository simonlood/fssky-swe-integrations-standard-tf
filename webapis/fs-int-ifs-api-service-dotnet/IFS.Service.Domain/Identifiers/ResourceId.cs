namespace IFS.Service.Domain.Identifiers;

public readonly record struct ResourceId(string Value)
{
    public static ResourceId Create(string str) => new(str);
}
