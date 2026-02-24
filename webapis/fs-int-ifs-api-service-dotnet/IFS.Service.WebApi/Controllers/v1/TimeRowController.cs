using IFS.Service.Application.TimeRow.DeleteTimeRow;
using IFS.Service.Application.TimeRow.GetTimeRow;
using IFS.Service.Application.TimeRow.PatchTimeRow;
using IFS.Service.Application.TimeRow.PostTimeRow;
using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Models.IFSModels.TimeRow;
using IFS.Service.WebApi.Controllers.v1.Common;
using IFS.Service.WebApi.DataTransferObjects.In;
using IFS.Service.WebApi.DataTransferObjects.Out;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace IFS.Service.WebApi.Controllers.v1;


public class TimeRowController(ISender sender, IMapper mapper) : BaseController
{
    private readonly ISender _sender = sender;
    private readonly IMapper _mapper = mapper;

    [HttpGet("{taskSeq}")]
    [SwaggerOperation(
        SwaggerDescriptions.v1.SwaggerDescriptionsV1.TimerowController.ControllerDescription,
        SwaggerDescriptions.v1.SwaggerDescriptionsV1.TimerowController.GetTimerow)]
    [SwaggerResponse(StatusCodes.Status200OK)]
    [SwaggerResponse(StatusCodes.Status400BadRequest)]
    [SwaggerResponse(StatusCodes.Status500InternalServerError)]
    public async Task<IResult> GetTimeRows(int taskSeq,
        [FromQuery(Name = "$filter")] string? filter,
        [FromQuery(Name = "$select")] string? select)
    {
        var result = await _sender.Send(new GetTimeRowRequest(taskSeq, filter, select));
        return HandleControllerResult.HandleResult<List<TimeRowModel>, TimeRowDto>(result, _mapper);
    }

    [HttpPost]
    [SwaggerOperation(
        SwaggerDescriptions.v1.SwaggerDescriptionsV1.TimerowController.ControllerDescription,
        SwaggerDescriptions.v1.SwaggerDescriptionsV1.TimerowController.PostTimerow)]
    [SwaggerResponse(StatusCodes.Status200OK)]
    [SwaggerResponse(StatusCodes.Status400BadRequest)]
    [SwaggerResponse(StatusCodes.Status500InternalServerError)]
    public async Task<IResult> PostTimeRow([FromBody] PostTimeRowRequest request)
    {
        var result = await _sender.Send(request);
        return HandleControllerResult.HandleResult(result);
    }

    [HttpPatch("{taskSeq}")]
    [SwaggerOperation(
        SwaggerDescriptions.v1.SwaggerDescriptionsV1.TimerowController.ControllerDescription,
        SwaggerDescriptions.v1.SwaggerDescriptionsV1.TimerowController.PatchTimerow)]
    [SwaggerResponse(StatusCodes.Status200OK)]
    [SwaggerResponse(StatusCodes.Status400BadRequest)]
    [SwaggerResponse(StatusCodes.Status500InternalServerError)]
    public async Task<IResult> PatchTimeRow(int taskSeq,
        [FromBody] PatchTimeRowDto request,
        [FromQuery(Name = "$filter")] string? filter)
    {
        var result = await _sender.Send(new PatchTimeRowRequest(request.Quantity, request.ReportComment, taskSeq, filter));
        return HandleControllerResult.HandleResult(result);
    }

    [HttpDelete("{taskSeq}")]
    [SwaggerOperation(
        SwaggerDescriptions.v1.SwaggerDescriptionsV1.TimerowController.ControllerDescription,
        SwaggerDescriptions.v1.SwaggerDescriptionsV1.TimerowController.DeleteTimerow)]
    [SwaggerResponse(StatusCodes.Status200OK)]
    [SwaggerResponse(StatusCodes.Status400BadRequest)]
    [SwaggerResponse(StatusCodes.Status500InternalServerError)]
    public async Task<IResult> DeleteTimeRow(int taskSeq,
        [FromQuery(Name = "$filter")] string? filter)
    {
        Result<string> result = await _sender.Send(new DeleteTimeRowRequest(taskSeq, filter));
        return HandleControllerResult.HandleResult(result);
    }
}

