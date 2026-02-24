using AutoMapper;
using IFS.File.WebApi.Repository.Models;

namespace IFS.File.WebApi.DataTransferObjects.Configurations;

public class MapConfigurations : Profile
{
    public MapConfigurations()
    {
        CreateMap<CreateDocumentResponse, CreateDocumentDto>();
        CreateMap<ConnectDocumentResponse, ConnectDocumentDto>();
        CreateMap<GetDocumentResponse, GetDocumentDto>();
        CreateMap<UploadDocumentResponse, UploadDocumentDto>();
    }
}
