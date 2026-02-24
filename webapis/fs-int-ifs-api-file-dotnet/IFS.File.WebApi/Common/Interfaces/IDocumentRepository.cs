using IFS.File.WebApi.Domain.Models;
using IFS.File.WebApi.Repository.Models;

namespace IFS.File.WebApi.Common.Interfaces;

public interface IDocumentRepository
{
    public Task<CreateDocumentResponse> CreateDocumentAsync(CreateDocumentModel document);
    public Task<ConnectDocumentResponse> ConnectDoucmentAsync(ConnectDocumentModel document);
    public Task<GetDocumentResponse> GetDocumentUrlAsync(GetDocumentModel document);
    public Task<UploadDocumentResponse> UploadDocumentAsync(UploadDocumentModel document, string url);
    public Task<string> GetFileBinaryAsync(string url, string fileName);

}
