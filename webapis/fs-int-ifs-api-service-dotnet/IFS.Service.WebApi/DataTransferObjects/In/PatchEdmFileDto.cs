namespace IFS.Service.WebApi.DataTransferObjects.In
{
    public record PatchEdmFileDto(
        string LocationName,
        string? Path);
}