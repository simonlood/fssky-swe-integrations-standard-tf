namespace IFS.Service.Domain.Identifiers;

public record struct JobId(string Value)
{
    public static JobId Create(string id) => new(id);
}
