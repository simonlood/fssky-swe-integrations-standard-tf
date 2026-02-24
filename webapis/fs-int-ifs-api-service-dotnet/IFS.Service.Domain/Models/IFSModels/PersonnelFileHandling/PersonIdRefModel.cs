namespace IFS.Service.Domain.Models.IFSModels.PersonnelFileHandling;

public class PersonIdRefModel
{
    public string luname { get; set; } = string.Empty;
    public string keyref { get; set; } = string.Empty;
    public string PersonId { get; set; } = string.Empty;
    public string InternalDisplayName { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public string UserId { get; set; } = string.Empty;
    public string Fname { get; set; } = string.Empty;
    public string Lname { get; set; } = string.Empty;
    public DateTime? DateOfBirth { get; set; }
}