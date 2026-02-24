using IFS.Service.Application.Common.Interfaces.Repositories;
using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Models.IFSModels.CreateAndImportDocument;
using MediatR;

namespace IFS.Service.Application.CreateAndImportDocument
{
    public record PatchEdmFileRequest(
        string docClass,
        string docNo,
        string docSheet,
        string docRev,
        string docType,
        int fileNo,
        string locationName,
        string? path)
        : IRequest<Result<EdmFileModel>>;

    public sealed class PatchEdmFileHandler(ICreateAndImportDocumentRepository createAndImportDocumentRepository)
        : IRequestHandler<PatchEdmFileRequest, Result<EdmFileModel>>
    {
        private readonly ICreateAndImportDocumentRepository _createAndImportDocumentRepository = createAndImportDocumentRepository;

        public async Task<Result<EdmFileModel>> Handle(PatchEdmFileRequest request, CancellationToken cancellationToken)
        {
            var edmFileResult = await _createAndImportDocumentRepository.PatchEdmFile(
                request.docClass,
                request.docNo,
                request.docSheet,
                request.docRev,
                request.docType,
                request.fileNo,
                request.locationName,
                request.path);

            if (edmFileResult.IsFailure)
            {
                return Result<EdmFileModel>.Failure(edmFileResult.Error);
            }

            return Result<EdmFileModel>.Success(edmFileResult.Value);
        }
    }
}