using Azure.Core;
using Azure;
using IFS.Service.Application.Common.Errors;
using IFS.Service.Application.Common.Helpers;
using IFS.Service.Application.Common.Interfaces.Repositories;
using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Models.IFSModels.CreateAndImportDocument;
using IFS.Service.Infrastructure.Extension;
using System.Net.Http;
using System.Text;
using IFS.Service.Application.CreateAndImportDocument;

namespace IFS.Service.Infrastructure.Repositories.CreateAndImportDocument;

public class CreateAndImportDocumentRepository(IHttpClientFactory factory) : ICreateAndImportDocumentRepository
{
    private readonly HttpClient _client = factory.CreateClient("IFSClient");
    private const string ServiceUri = "CreateAndImportDocument.svc";

    public async Task<Result<FileDataModel?>> GetFileDataByKey(string docClass, string docNo, string docSheet, string docRev, string docType, int fileNo)
    {
        string requestUri = $"{ServiceUri}/EdmFileSet(DocClass='{docClass}',DocNo='{docNo}',DocSheet='{docSheet}',DocRev='{docRev}',DocType='{docType}',FileNo={fileNo})/FileData";
        try
        {
            var response = await _client.GetByteArrayAsync(requestUri);
            return Result<FileDataModel?>.Success(new FileDataModel { FileData = response });
        }
        catch (Exception ex)
        {
            return Result<FileDataModel?>.Failure(IFSCustomErrors.CreateError($"File reference does not exist. Exception: {ex.Message}"));
        }
    }

    public async Task<Result<EdmFileModel>> GetEdmFileByKey(string docClass, string docNo, string docSheet, string docRev, string docType, int fileNo)
    {
        var requestUri = $"{ServiceUri}/EdmFileSet(DocClass='{docClass}',DocNo='{docNo}',DocSheet='{docSheet}',DocRev='{docRev}',DocType='{docType}',FileNo={fileNo})";
        var response = await _client.GetAsync(requestUri);

        return await response.HandleResponseDefaultOrFailure<EdmFileModel>("GetEdmFileByKey");
    }

    public async Task<Result<EdmFileModel>> PatchEdmFile(string docClass, string docNo, string docSheet, string docRev, string docType, int fileNo, string locationName, string? path)
    {
        var requestUri = $"{ServiceUri}/EdmFileSet(DocClass='{docClass}',DocNo='{docNo}',DocSheet='{docSheet}',DocRev='{docRev}',DocType='{docType}',FileNo={fileNo})";
        string payload = await JsonHelper.SerializeFromClassAsync(new { LocationName = locationName, Path = path});
        var httpContent = new StringContent(payload, Encoding.UTF8, "application/json");
        var response = await _client.PatchAsync(requestUri, httpContent);

        return await response.HandleResponseDefaultOrFailure<EdmFileModel>("PatchEdmFile");
    }
}