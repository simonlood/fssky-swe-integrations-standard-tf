namespace IFS.Service.Domain.Identifiers;

public record ContractId(string Value)
{
    public static ContractId Create(string id) => new(id);

}
