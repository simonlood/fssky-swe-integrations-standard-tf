namespace IFS.Service.WebApi.DataTransferObjects.Out.Employee;

public record WorkLocationDto
{
    public string? Odataetag { get; init; }
    public string? luname { get; init; } 
    public string? keyref { get; init; } 
    public string? Objkey { get; init; }
    public string? ParentObjkey { get; init; }
    public DateTime? Objmodified { get; init; }
    public string? CompanyId { get; init; } 
    public string? EmpNo { get; init; }
    public string? CompanyOffice { get; init; } 
    public string? CategoryId { get; init; } 
    public string? AddressId { get; init; } 
    public string? Country { get; init; } 
    public string? Address1 { get; init; } 
    public string? Address2 { get; init; } 
    public string? Address3 { get; init; } 
    public string? Address4 { get; init; } 
    public string? Address5 { get; init; } 
    public string? Address6 { get; init; } 
    public string? ZipCode { get; init; } 
    public string? City { get; init; } 
    public string? State { get; init; }
    public DateTime? WorkLocationValidFrom { get; init; }
    public DateTime? WorkLocationValidTo { get; init; }
}
