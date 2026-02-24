using IFS.Service.Application.WorkOrder.DeleteWorkOrder;
using IFS.Service.Application.WorkOrder.GetWorkOrder;
using IFS.Service.Application.WorkOrder.PatchWorkOrder;
using IFS.Service.Application.WorkOrder.PostWorkOrder;
using IFS.Service.Domain.Models.IFSModels.WorkOrder;
using IFS.Service.WebApi.Controllers.v1.Common;
using IFS.Service.WebApi.DataTransferObjects.In;
using IFS.Service.WebApi.DataTransferObjects.Out;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace IFS.Service.WebApi.Controllers.v1;

public class WorkOrderController(ISender sender, IMapper mapper) : BaseController
{
    private readonly ISender _sender = sender;
    private readonly IMapper _mapper = mapper;

    [HttpGet("{woNo}")]
    [SwaggerResponse(StatusCodes.Status200OK)]
    [SwaggerResponse(StatusCodes.Status400BadRequest)]
    [SwaggerResponse(StatusCodes.Status500InternalServerError)]
    public async Task<IResult> GetWorkOrder(int woNo,
        [FromQuery(Name = "$filter")] string? filter,
        [FromQuery(Name = "$select")] string? select)
    {
        var result = await _sender.Send(new GetWorkOrderRequest(woNo, filter, select));
        return HandleControllerResult.HandleResult<WorkOrderModel, WorkOrderDto>(result, _mapper);
    }

    [HttpPost]
    [SwaggerOperation(
        SwaggerDescriptions.v1.SwaggerDescriptionsV1.WorkOrderController.ControllerDescription,
        SwaggerDescriptions.v1.SwaggerDescriptionsV1.WorkOrderController.PostWorkOrder)]
    [SwaggerResponse(StatusCodes.Status200OK)]
    [SwaggerResponse(StatusCodes.Status400BadRequest)]
    [SwaggerResponse(StatusCodes.Status500InternalServerError)]
    public async Task<IResult> PostWorkOrder([FromBody] PostWorkOrderDto request)
    {
        var result = await _sender.Send(_mapper.Map<PostWorkOrderRequest>(request));
        return HandleControllerResult.HandleResult<WorkOrderModel, WorkOrderDto>(result, _mapper);
    }

    [HttpPatch]
    [SwaggerOperation(
        SwaggerDescriptions.v1.SwaggerDescriptionsV1.WorkOrderController.ControllerDescription,
        SwaggerDescriptions.v1.SwaggerDescriptionsV1.WorkOrderController.PatchWorkOrder)]
    [SwaggerResponse(StatusCodes.Status200OK)]
    [SwaggerResponse(StatusCodes.Status400BadRequest)]
    [SwaggerResponse(StatusCodes.Status500InternalServerError)]
    public async Task<IResult> PatchWorkOrder([FromBody] PatchWorkOrderDto request)
    {
        var result = await _sender.Send(_mapper.Map<PatchWorkOrderRequest>(request));
        return HandleControllerResult.HandleResult(result);
    }

    [HttpDelete("{woNo}")]
    [SwaggerResponse(StatusCodes.Status200OK)]
    [SwaggerResponse(StatusCodes.Status400BadRequest)]
    [SwaggerResponse(StatusCodes.Status500InternalServerError)]
    public async Task<IResult> DeleteWorkOrder(int woNo)
    {
        var result = await _sender.Send(new DeleteWorkOrderRequest(woNo));
        return HandleControllerResult.HandleResult(result);
    }

}
