namespace IFS.Service.Domain.Identifiers;

public record struct CompanyOffice(string Value)
{
    public static CompanyOffice Create(string id) => new(id);
}
