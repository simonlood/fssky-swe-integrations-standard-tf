using IFS.Service.Application.CreateAndImportDocument;
using IFS.Service.Domain.Models.IFSModels.CreateAndImportDocument;
using IFS.Service.WebApi.Controllers.v1.Common;
using IFS.Service.WebApi.DataTransferObjects.In;
using IFS.Service.WebApi.DataTransferObjects.Out.CreateAndImportDocument;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace IFS.Service.WebApi.Controllers.v1.CreateAndImportDocument
{
    public class CreateAndImportDocumentController(ISender sender, IMapper mapper) : BaseController
    {
        private readonly IMapper _mapper = mapper;
        private readonly ISender _sender = sender;

        [HttpGet("FileData/{docClass}/{docNo}/{docSheet}/{docRev}/{docType}/{fileNo}")]
        [SwaggerOperation(
            SwaggerDescriptions.v1.SwaggerDescriptionsV1.CreateAndImportDocumentController.ControllerDescription,
            SwaggerDescriptions.v1.SwaggerDescriptionsV1.CreateAndImportDocumentController.GetFileData
            )]
        public async Task<IResult> GetFileData(
            string docClass,
            string docNo,
            string docSheet,
            string docRev,
            string docType,
            int fileNo = 1)
        {
            var result = await _sender.Send(new GetFileDataRequest(docClass, docNo, docSheet, docRev, docType, fileNo));
            return HandleControllerResult.HandleResult<FileDataModel, FileDataDto>(result, _mapper, 500);
        }

        [HttpGet("EdmFile/{docClass}/{docNo}/{docSheet}/{docRev}/{docType}/{fileNo}")]
        [SwaggerOperation(
            SwaggerDescriptions.v1.SwaggerDescriptionsV1.CreateAndImportDocumentController.ControllerDescription,
            SwaggerDescriptions.v1.SwaggerDescriptionsV1.CreateAndImportDocumentController.GetEdmFile)]
        public async Task<IResult> GetEdmFile(
            string docClass,
            string docNo,
            string docSheet,
            string docRev,
            string docType,
            int fileNo)
        {
            var result = await _sender.Send(new GetEdmFileRequest(docClass, docNo, docSheet, docRev, docType, fileNo));
            return HandleControllerResult.HandleResult<EdmFileModel, EdmFileDto>(result, _mapper);
        }

        [HttpPatch("EdmFile/{docClass}/{docNo}/{docSheet}/{docRev}/{docType}/{fileNo}")]
        [SwaggerOperation(
            SwaggerDescriptions.v1.SwaggerDescriptionsV1.CreateAndImportDocumentController.ControllerDescription,
            SwaggerDescriptions.v1.SwaggerDescriptionsV1.CreateAndImportDocumentController.PatchEdmFile)]
        public async Task<IResult> PatchEdmFile(
            string docClass,
            string docNo,
            string docSheet,
            string docRev,
            string docType,
            int fileNo,
            [FromBody] PatchEdmFileDto request)

        {
            var result = await _sender.Send(new PatchEdmFileRequest(docClass, docNo, docSheet, docRev, docType, fileNo, request.LocationName, request.Path));
            return HandleControllerResult.HandleResult<EdmFileModel, EdmFileDto>(result, _mapper);
        }
    }
}