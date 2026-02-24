namespace IFS.Service.WebApi.DataTransferObjects.Out.PersonnelFile;

public record WorkLocationDetailsDto
{
    public string? AddressId { get; init; }
    public string? FullAddress { get; init; } 
    public string? ZipCode { get; init; } 
    public string? City { get; init; } 
    public string? State { get; init; } 
    public string? Country { get; init; }
}
