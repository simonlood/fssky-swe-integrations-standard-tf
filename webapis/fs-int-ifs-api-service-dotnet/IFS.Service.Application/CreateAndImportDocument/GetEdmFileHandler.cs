using IFS.Service.Application.Common.Interfaces.Repositories;
using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Models.IFSModels.CreateAndImportDocument;
using MediatR;

namespace IFS.Service.Application.CreateAndImportDocument
{
    public record GetEdmFileRequest(
        string docClass,
        string docNo,
        string docSheet,
        string docRev,
        string docType,
        int fileNo = 1)
        : IRequest<Result<EdmFileModel>>;

    public sealed class GetEdmFileHandler(ICreateAndImportDocumentRepository createAndImportDocumentRepository)
        : IRequestHandler<GetEdmFileRequest, Result<EdmFileModel>>
    {
        private readonly ICreateAndImportDocumentRepository _createAndImportDocumentRepository = createAndImportDocumentRepository;

        public async Task<Result<EdmFileModel>> Handle(GetEdmFileRequest request, CancellationToken cancellationToken)
        {
            var edmFileResult = await _createAndImportDocumentRepository.GetEdmFileByKey(
                request.docClass,
                request.docNo,
                request.docSheet,
                request.docRev,
                request.docType,
                request.fileNo);

            if (edmFileResult.IsFailure)
            {
                return Result<EdmFileModel>.Failure(edmFileResult.Error);
            }

            return Result<EdmFileModel>.Success(edmFileResult.Value);
        }
    }
}