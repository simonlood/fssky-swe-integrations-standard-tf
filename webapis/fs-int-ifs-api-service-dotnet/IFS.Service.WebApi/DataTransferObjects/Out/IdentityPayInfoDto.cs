namespace IFS.Service.WebApi.DataTransferObjects.Out;


public record IdentityPayInfoDto
{
    public string? odataetag { get; init; }
    public string Company { get; init; }
    public string Identity { get; init; }
    public string OtherPayeeIdentity { get; init; }
    public string CustomerId { get; init; }
    public string Cf_C_Iban { get; init; }
    public string Cf_C_Konto_Bg { get; init; }
    public string Cf_C_Konto_Pg { get; init; }
    public bool? Cf_Invoice_Factoring { get; init; }
    public string PartyType { get; init; }
}

