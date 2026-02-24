namespace IFS.Service.WebApi.DataTransferObjects.Out.Resource;

public record ResourceDto
{
    public string? luname { get; init; } 
    public string? keyref { get; init; } 
    public string? ResourceId { get; init; } 
    public string? Description { get; init; } 
    public string? ResourceParentId { get; init; } 
    public string? ResourceParentDesc { get; init; } 
    public string? ResourceType { get; init; } 
    public string? Company { get; init; }
    public string? Site { get; init; } 
    public string? OrgCode { get; init; } 
    public int? ResourceSeq { get; init; }
    public int? ResourceParentSeq { get; init; }
    public string? VendorNo { get; init; } 
}
