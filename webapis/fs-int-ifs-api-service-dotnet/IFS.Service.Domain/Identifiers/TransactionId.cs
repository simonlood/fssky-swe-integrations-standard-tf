namespace IFS.Service.Domain.Identifiers;

public readonly record struct TransactionId(long Value)
{
    public static TransactionId Create(long value) => new(value);
}
