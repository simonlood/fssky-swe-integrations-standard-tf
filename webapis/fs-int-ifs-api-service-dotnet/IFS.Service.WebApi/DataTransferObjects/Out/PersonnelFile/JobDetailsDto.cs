namespace IFS.Service.WebApi.DataTransferObjects.Out.PersonnelFile;

public record JobDetailsDto
{
    public string? Odataetag { get; init; }
    public string? luname { get; init; }
    public string? keyref { get; init; }
    public string? CompanyId { get; init; }
    public string? ValidFrom { get; init; }
    public string JobTitle { get; init; }
    public string? ValidTo { get; init; }
    public string? JobId { get; init; }
    public string? JobGrade { get; init; }
    public string? JobGradeNo { get; init; }
    public bool? PrimaryJob { get; init; }
    public bool? ValidData { get; init; }
    public bool? DefaultSearchValue { get; init; }
    public bool? DefaultOtherSearchValue { get; init; }
}
