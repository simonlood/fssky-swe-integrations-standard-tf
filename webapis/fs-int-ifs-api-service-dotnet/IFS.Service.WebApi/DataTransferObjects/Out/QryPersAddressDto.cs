namespace IFS.Service.WebApi.DataTransferObjects.Out;

public record QryPersAddressDto
{
    public string? CompanyId { get; init; }
    public string? EmpNo { get; init; }
    public string? Address1 { get; init; }
    public string? ZipCode { get; init; }
    public string? City { get; init; }
}
