using IFS.File.WebApi.Common.Interfaces;
using System.Text.Json;
using System.Text;
using IFS.File.WebApi.Domain.Models;
using System.Net.Http.Headers;
using IFS.File.WebApi.Repository.Models;
using IFS.File.WebApi.Common.Helpers;
using IFS.File.WebApi.Repository.Exceptions;

namespace IFS.File.WebApi.Repository;

public class DocumentRepository : IDocumentRepository
{
    private readonly IHttpClientManager _clientManager;
    private readonly string IFSHttpClient = "IFSHttpClient";

    public DocumentRepository(IHttpClientManager clientManager)
    {
        _clientManager = clientManager;
    }

    public async Task<CreateDocumentResponse> CreateDocumentAsync(CreateDocumentModel document)
    {
        var httpContent = new StringContent(JsonSerializer.Serialize(document), Encoding.UTF8, "application/json");
        var httpClient = _clientManager.GetHttpClient(IFSHttpClient);
        var result = await httpClient.PostAsync("CreateAndImportDocument.svc/CreateDocument", httpContent);
        return await result.HandleResponseOrThrowException<CreateDocumentResponse>(nameof(CreateDocumentAsync));
    }

    public async Task<ConnectDocumentResponse> ConnectDoucmentAsync(ConnectDocumentModel document)
    {
        var httpContent = new StringContent(JsonSerializer.Serialize(document), Encoding.UTF8, "application/json");
        var httpClient = _clientManager.GetHttpClient(IFSHttpClient);
        var result = await httpClient.PostAsync("CreateAndImportDocument.svc/ConnectObject", httpContent);
        return await result.HandleResponseOrThrowException<ConnectDocumentResponse>(nameof(ConnectDoucmentAsync));

    }

    public async Task<GetDocumentResponse> GetDocumentUrlAsync(GetDocumentModel document)
    {
        var httpContent = new StringContent(JsonSerializer.Serialize(document), Encoding.UTF8, "application/json");
        var httpClient = _clientManager.GetHttpClient(IFSHttpClient);
        var result = await httpClient.PostAsync("CreateAndImportDocument.svc/GetDocumentUrl", httpContent);
        return await result.HandleResponseOrThrowException<GetDocumentResponse>(nameof(GetDocumentUrlAsync));
    }

    public async Task<UploadDocumentResponse> UploadDocumentAsync(UploadDocumentModel document, string url)
    {
        // Base64 Encode filename
        var bytes = Encoding.UTF8.GetBytes(document.FileName);
        var base64String = Convert.ToBase64String(bytes);
        
        // Get file as byte[]
        byte[] file = Convert.FromBase64String(document.File64);

  
        var httpContent = new ByteArrayContent(file);
        httpContent.Headers.ContentType = new MediaTypeHeaderValue("application/octet-stream");
        var httpClient = _clientManager.GetHttpClient(IFSHttpClient);
        httpClient.DefaultRequestHeaders.TryAddWithoutValidation("If-Match", "Etag here");
        httpClient.DefaultRequestHeaders.Add("X-IFS-Content-Disposition", $"filename={base64String}");
        var result = await httpClient.PatchAsync(url.Split("v1/")[1], httpContent);
        var stringResult = result.Content.ReadAsStringAsync().Result;
        
        if (result.IsSuccessStatusCode)
        {
            return new UploadDocumentResponse("File was uploaded.");
        }

        throw new IfsCustomException(nameof(UploadDocumentAsync) + stringResult);
    }

    public async Task<string> GetFileBinaryAsync(string url, string fileName)
    {
        // Base64 Encode filename
        var bytes = Encoding.UTF8.GetBytes(fileName);
        var base64String = Convert.ToBase64String(bytes);

        var httpClient = _clientManager.GetHttpClient(IFSHttpClient);
        httpClient.DefaultRequestHeaders.TryAddWithoutValidation("If-Match", "Etag here");
        httpClient.DefaultRequestHeaders.Add("X-IFS-Content-Disposition", $"filename={base64String}");
        var result = await httpClient.GetAsync(url.Split("v1/")[1]);
        var stringResult = result.Content.ReadAsStringAsync().Result;

        if (result.IsSuccessStatusCode)
        {
            return "Ok";
        }

        throw new IfsCustomException(nameof(GetFileBinaryAsync) + stringResult);
    }
}
