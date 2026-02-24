namespace IFS.Service.WebApi.DataTransferObjects.Out;

public record PersonIdRefDto
{
    public string? PersonId { get; init; }
    public string? InternalDisplayName { get; init; }
    public string? Country { get; init; }
    public string? UserId { get; init; }
    public string? Fname { get; init; }
    public string? Lname { get; init; }
    public DateTime? DateOfBirth { get; init; }
}
