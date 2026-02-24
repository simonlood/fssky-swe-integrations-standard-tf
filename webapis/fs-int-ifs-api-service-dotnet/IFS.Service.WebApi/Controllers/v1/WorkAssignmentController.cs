using IFS.Service.Application.WorkAssignment.ChangeStatus;
using IFS.Service.Application.WorkAssignment.GetWorkAssignment;
using IFS.Service.Application.WorkAssignment.PostWorkAssignment;
using IFS.Service.Domain.Models.IFSModels.WorkAssignment;
using IFS.Service.WebApi.Controllers.v1.Common;
using IFS.Service.WebApi.DataTransferObjects.In;
using IFS.Service.WebApi.DataTransferObjects.Out;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace IFS.Service.WebApi.Controllers.v1;

public class WorkAssignmentController(ISender sender, IMapper mapper) : BaseController
{
    private readonly ISender _sender = sender;
    private readonly IMapper _mapper = mapper;

    [HttpGet]
    [SwaggerOperation(
        SwaggerDescriptions.v1.SwaggerDescriptionsV1.WorkAssignmentController.ControllerDescription,
        SwaggerDescriptions.v1.SwaggerDescriptionsV1.WorkAssignmentController.GetWorkAssignment)]
    [SwaggerResponse(StatusCodes.Status200OK)]
    [SwaggerResponse(StatusCodes.Status400BadRequest)]
    [SwaggerResponse(StatusCodes.Status500InternalServerError)]
    public async Task<IResult> GetWorkAssignment(
        [FromQuery(Name = "$filter")] string? filter,
        [FromQuery(Name = "$select")] string? select)
    {
        var result = await _sender.Send(new GetWorkAssignmentRequest(filter, select));
        return HandleControllerResult.HandleResult<List<WorkAssignmentModel>, WorkAssignmentDto>(result, _mapper);
    }

    [HttpPost("{woNo}/{resourceSeq}")]
    [SwaggerOperation(
        SwaggerDescriptions.v1.SwaggerDescriptionsV1.WorkAssignmentController.ControllerDescription,
        SwaggerDescriptions.v1.SwaggerDescriptionsV1.WorkAssignmentController.PostWorkAssignment)]
    [SwaggerResponse(StatusCodes.Status200OK)]
    [SwaggerResponse(StatusCodes.Status400BadRequest)]
    [SwaggerResponse(StatusCodes.Status500InternalServerError)]
    public async Task<IResult> PostWorkAssignment(int woNo, int resourceSeq)
    {
        var result = await _sender.Send(new PostWorkAssignmentRequest(woNo, resourceSeq));
        return HandleControllerResult.HandleResult(result);
    }

    [HttpPost("ChangeStatus")]
    [SwaggerOperation(
        SwaggerDescriptions.v1.SwaggerDescriptionsV1.WorkAssignmentController.ControllerDescription,
        SwaggerDescriptions.v1.SwaggerDescriptionsV1.WorkAssignmentController.ChangeStatus)]
    [SwaggerResponse(StatusCodes.Status200OK)]
    [SwaggerResponse(StatusCodes.Status400BadRequest)]
    [SwaggerResponse(StatusCodes.Status500InternalServerError)]
    public async Task<IResult> ChangeWorkAssignmentStatus([FromBody] ChangeWorkAssignmentStatusDto request)
    {
        var result = await _sender.Send(_mapper.Map<ChangeWorkAssignmentStatusRequest>(request));
        return HandleControllerResult.HandleResult(result);
    }

    [HttpPost("ChangeStatusByKey")]
    [SwaggerOperation(
    SwaggerDescriptions.v1.SwaggerDescriptionsV1.WorkAssignmentController.ControllerDescription,
    SwaggerDescriptions.v1.SwaggerDescriptionsV1.WorkAssignmentController.ChangeStatusByKey)]
    [SwaggerResponse(StatusCodes.Status200OK)]
    [SwaggerResponse(StatusCodes.Status400BadRequest)]
    [SwaggerResponse(StatusCodes.Status500InternalServerError)]
    public async Task<IResult> ChangeWorkAssignmentStatusByKey([FromBody] ChangeWorkAssignmentStatusByKeyDto request)
    {
        var result = await _sender.Send(_mapper.Map<ChangeWorkAssignmentStatusByKeyRequest>(request));
        return HandleControllerResult.HandleResult(result);
    }
}
