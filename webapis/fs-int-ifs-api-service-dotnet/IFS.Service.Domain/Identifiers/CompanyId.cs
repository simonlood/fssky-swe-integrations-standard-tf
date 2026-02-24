namespace IFS.Service.Domain.Identifiers;

public record struct CompanyId(string Value)
{
    public static CompanyId Create(string id) => new(id); 
}
