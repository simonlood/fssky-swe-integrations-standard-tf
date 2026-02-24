namespace IFS.Service.WebApi.DataTransferObjects.Out;

public record CustOrdCustomerDto
{
    public string? odataetag { get; init; }
    public string? CustomerNo { get; init; }
    public string? CustRef { get; init; }
    public string? DateDel { get; init; }
}
