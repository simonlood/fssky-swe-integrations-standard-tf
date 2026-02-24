namespace IFS.Service.Domain.Identifiers;

public record struct CustomerId(string Value)
{
    public static CustomerId Create(string id) => new(id);
}
