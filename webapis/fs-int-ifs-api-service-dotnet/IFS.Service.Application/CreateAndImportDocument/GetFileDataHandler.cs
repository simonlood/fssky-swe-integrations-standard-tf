using IFS.Service.Application.Common.Interfaces.Repositories;
using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Models.IFSModels.CreateAndImportDocument;
using MediatR;

namespace IFS.Service.Application.CreateAndImportDocument
{
    public record GetFileDataRequest(
        string docClass,
        string docNo,
        string docSheet,
        string docRev,
        string docType,
        int fileNo = 1) 
        : IRequest<Result<FileDataModel>>;

    public sealed class GetFileDataHandler(ICreateAndImportDocumentRepository createAndImportDocumentRepository)
        : IRequestHandler<GetFileDataRequest, Result<FileDataModel>>
    {
        private readonly ICreateAndImportDocumentRepository _createAndImportDocumentRepository = createAndImportDocumentRepository;
        
        public async Task<Result<FileDataModel>> Handle(
            GetFileDataRequest request, 
            CancellationToken cancellationToken)
        {
            var fileDataResult = await _createAndImportDocumentRepository.GetFileDataByKey(
                request.docClass,
                request.docNo,
                request.docSheet,
                request.docRev,
                request.docType,
                request.fileNo
            );

            // return error
            if (fileDataResult.IsFailure)
            {
                return Result<FileDataModel>.Failure(fileDataResult.Error);
            }

            return Result<FileDataModel>.Success(fileDataResult.Value);
        }
    }
}