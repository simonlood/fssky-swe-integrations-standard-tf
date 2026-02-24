using IFS.File.WebApi.Common.Interfaces;
using IFS.File.WebApi.Domain.Models;
using IFS.File.WebApi.Repository.Models;

namespace IFS.File.WebApi.Domain.Services;

public class DocumentService : IDocumentService
{
    private readonly IDocumentRepository _documentRepository;

    public DocumentService(IDocumentRepository documentRepository)
    {
        _documentRepository = documentRepository;
    }

    public async Task<CreateDocumentResponse> CreateDocument(CreateDocumentRequest request)
    {
        var createDocument = CreateDocumentModel.Create(
            request.DocClass, 
            request.Title,
            "YES");

        var result = await _documentRepository.CreateDocumentAsync(createDocument);
        return result;
    }

    public async Task<ConnectDocumentResponse> ConnectDoucment(ConnectDocumentRequest request)
    {
        var connectDoucment = ConnectDocumentModel.Create(
            request.DocClass,
            request.DocNo,
            request.DocSheet,
            request.DocRev,
            "JtTask",
            $"TASK_SEQ={request.TaskSeq}^");

        var result = await _documentRepository.ConnectDoucmentAsync(connectDoucment);
        return result;
    }

    public async Task<GetDocumentResponse> GetDoucmentUrl(GetDocumentRequest request)
    {
        var urlDocument = GetDocumentModel.Create(
            request.DocClass,
            request.DocNo,
            request.DocSheet,
            request.DocRev);

        var result = await _documentRepository.GetDocumentUrlAsync(urlDocument);
        return result;
    }

    public async Task<UploadDocumentResponse> UploadDocument(UploadDocumentRequest request)
    {
        var uploadDocument = UploadDocumentModel.Create(
            request.file64, request.fileName);

        var result = await _documentRepository.UploadDocumentAsync(uploadDocument, request.url);
        return result;
    }

    public async Task<string> GetFileBinary(string url, string fileName)
    {
        var result = await _documentRepository.GetFileBinaryAsync(url, fileName);
        return result;
    }
}
