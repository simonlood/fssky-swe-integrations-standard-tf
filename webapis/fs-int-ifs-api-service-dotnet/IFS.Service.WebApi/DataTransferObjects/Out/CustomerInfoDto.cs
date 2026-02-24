namespace IFS.Service.WebApi.DataTransferObjects.Out;

public record CustomerInfoDto(
    string Identity,
    string CustomerId,
    string AssociationNo);
