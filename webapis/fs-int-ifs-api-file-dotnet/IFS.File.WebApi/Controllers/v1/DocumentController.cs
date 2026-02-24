using AutoMapper;
using IFS.File.WebApi.Common.Interfaces;
using IFS.File.WebApi.DataTransferObjects;
using IFS.File.WebApi.Infrastructure.Attributes;
using IFS.File.WebApi.Repository.Models;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace IFS.File.WebApi.Controllers.v1;

[DomainApiKeyAuth]
public class DocumentController : BaseController
{
    private readonly IDocumentService _documentService;
    private readonly IMapper _mapper;

    public DocumentController(IDocumentService documentService, IMapper mapper)
    {
        _documentService = documentService;
        _mapper = mapper;
    }
    
    [HttpPost]
    [SwaggerOperation(Summary = "Create a new document")]
    [SwaggerResponse(StatusCodes.Status200OK)]
    [SwaggerResponse(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> CreateFile([FromBody] CreateDocumentRequest request)
    {
        var createFileResult = await _documentService.CreateDocument(request);
        return Ok(_mapper.Map<CreateDocumentDto>(createFileResult));
    }

    [HttpPost("connect")]
    [SwaggerOperation(Summary = "Connect a document")]
    [SwaggerResponse(StatusCodes.Status200OK)]
    [SwaggerResponse(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> ConnectDoucment([FromBody] ConnectDocumentRequest request)
    {
        var connectedFileResult = await _documentService.ConnectDoucment(request);
        return Ok(_mapper.Map<ConnectDocumentDto>(connectedFileResult)); 
    }

    [HttpPost("geturl")]
    [SwaggerOperation(Summary = "Generate url to upload document")]
    [SwaggerResponse(StatusCodes.Status200OK)]
    [SwaggerResponse(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetDoucmentUrl([FromBody] GetDocumentRequest request)
    {
        var getUrlResult = await _documentService.GetDoucmentUrl(request);
        return Ok(_mapper.Map<GetDocumentDto>(getUrlResult));
    }

    [HttpPost("upload")]
    [SwaggerOperation(Summary = "Upload document")]
    [SwaggerResponse(StatusCodes.Status200OK)]
    [SwaggerResponse(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> UploadDocument([FromBody] UploadDocumentRequest request)
    {
        var uploadedFieResult = await _documentService.UploadDocument(request);
        return Ok(_mapper.Map<UploadDocumentDto>(uploadedFieResult));
    }

    [HttpPost("getfilebinary")]
    [SwaggerOperation(Summary = "Get file binary")]
    [SwaggerResponse(StatusCodes.Status200OK)]
    [SwaggerResponse(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetFileBinary(string url, string fileName)
    {
        var fileBinaryResult = await _documentService.GetFileBinary(url, fileName);
        return Ok(fileBinaryResult);
    }

}
