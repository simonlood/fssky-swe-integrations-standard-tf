using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Models.IFSModels.CreateAndImportDocument;

namespace IFS.Service.Application.Common.Interfaces.Repositories
{
    public interface ICreateAndImportDocumentRepository
    {
        Task<Result<FileDataModel?>> GetFileDataByKey(string docClass, string docNo, string docSheet, string docRev, string docType, int fileNo);
        Task<Result<EdmFileModel>> GetEdmFileByKey(string docClass, string docNo, string docSheet, string docRev, string docType, int fileNo);
        Task<Result<EdmFileModel>> PatchEdmFile(string docClass, string docNo, string docSheet, string docRev, string docType, int fileNo, string locationName, string? path);
    }
}