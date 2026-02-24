namespace IFS.Service.Domain.Identifiers;

public record struct OrganizationCode(string Value)
{
    public static OrganizationCode Create(string id) => new(id);
}
