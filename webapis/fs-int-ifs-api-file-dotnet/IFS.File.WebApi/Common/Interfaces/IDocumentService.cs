using IFS.File.WebApi.Repository.Models;

namespace IFS.File.WebApi.Common.Interfaces;

public interface IDocumentService
{
    public Task<CreateDocumentResponse> CreateDocument(CreateDocumentRequest request);
    public Task<ConnectDocumentResponse> ConnectDoucment(ConnectDocumentRequest request);
    public Task<GetDocumentResponse> GetDoucmentUrl(GetDocumentRequest request);
    public Task<UploadDocumentResponse> UploadDocument(UploadDocumentRequest request);
    public Task<string> GetFileBinary(string url, string fileName);
}
