namespace IFS.Service.WebApi.DataTransferObjects.Out.PersonnelFile;

public record OrganizationsDto
{
    public string? luname { get; init; }
    public string? keyref { get; init; }
    public string? Structure { get; init; } 
    public string? CompanyId { get; init; } 
    public string? OrgCode { get; init; }
    public string? OrgName { get; init; }
    public string? ValidFrom { get; init; } 
    public string? ValidTo { get; init; } 
    public string? StructureId { get; init; } 
    public string? StructureName { get; init; } 
    public string? SupOrgCode { get; init; } 
    public string? SupOrgName { get; init; } 
}
