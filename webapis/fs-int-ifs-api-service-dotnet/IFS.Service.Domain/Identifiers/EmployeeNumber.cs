namespace IFS.Service.Domain.Identifiers;

public record struct EmployeeNumber(string Value)
{
    public static EmployeeNumber Create(string id) => new (id);
}
