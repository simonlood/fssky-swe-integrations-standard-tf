namespace IFS.Service.WebApi.DataTransferObjects.Out;

public record FunctionalObjectDto
{
    public string? Odataetag { get; init; }
    public string? MchCode { get; init; } 
    public string? MchName { get; init; } 
    public string? Contract { get; init; } 
    public string? GroupId { get; init; } 
    public string? SupMchCode { get; init; }
    public string? SerialNo { get; init; } 
    public string? OperationalStatusDb { get; init; } 
}
