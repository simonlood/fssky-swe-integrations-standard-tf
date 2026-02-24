using IFS.Service.Application.WorkTask.ChangeStatus;
using IFS.Service.Application.WorkTask.DeleteWorkTask;
using IFS.Service.Application.WorkTask.GetJtTaskCostLines;
using IFS.Service.Application.WorkTask.GetJtTaskSalesLines;
using IFS.Service.Application.WorkTask.GetWorkTask;
using IFS.Service.Application.WorkTask.GetWorkTasks;
using IFS.Service.Application.WorkTask.GetWorkTasksOrgSysId;
using IFS.Service.Application.WorkTask.PatchSupplierInvoice;
using IFS.Service.Application.WorkTask.PatchWorkTask;
using IFS.Service.Domain.Models.IFSModels.WorkTask;
using IFS.Service.WebApi.Controllers.v1.Common;
using IFS.Service.WebApi.DataTransferObjects.In;
using IFS.Service.WebApi.DataTransferObjects.Out;
using IFS.Service.WebApi.DataTransferObjects.Out.Lines;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace IFS.Service.WebApi.Controllers.v1;

public class WorkTaskController(ISender sender, IMapper mapper) : BaseController
{
    private readonly ISender _sender = sender;
    private readonly IMapper _mapper = mapper;

    [HttpGet("{taskSeq}")]
    [SwaggerOperation(
        SwaggerDescriptions.v1.SwaggerDescriptionsV1.WorkTaskController.ControllerDescription,
        SwaggerDescriptions.v1.SwaggerDescriptionsV1.WorkTaskController.GetWorkTask)]
    [SwaggerResponse(StatusCodes.Status200OK)]
    [SwaggerResponse(StatusCodes.Status400BadRequest)]
    [SwaggerResponse(StatusCodes.Status500InternalServerError)]
    public async Task<IResult> GetWorkTaskTaskSeq(int taskSeq,
        [FromQuery(Name = "$select")] string? select)
    {
        var result = await _sender.Send(new GetWorkTaskTaskSeqRequest(taskSeq, select));
        return HandleControllerResult.HandleResult<WorkTaskModel, WorkTaskDto>(result, _mapper);
    }

    [HttpGet("WoNo/{woNo}")]
    [SwaggerOperation(
        SwaggerDescriptions.v1.SwaggerDescriptionsV1.WorkTaskController.ControllerDescription,
        SwaggerDescriptions.v1.SwaggerDescriptionsV1.WorkTaskController.GetWorkTaskWoNo)]
    [SwaggerResponse(StatusCodes.Status200OK)]
    [SwaggerResponse(StatusCodes.Status400BadRequest)]
    [SwaggerResponse(StatusCodes.Status500InternalServerError)]
    public async Task<IResult> GetWorkTaskWono(int woNo,
        [FromQuery(Name = "$select")] string? select)
    {
        var result = await _sender.Send(new GetWorkTasksWoNoRequest(woNo, select));
        return HandleControllerResult.HandleResult<List<WorkTaskModel>, WorkTaskDto>(result, _mapper);
    }

    [HttpGet("{OrginatingSystemId}/{OriginatingSystem}")]
    [SwaggerResponse(StatusCodes.Status200OK)]
    [SwaggerResponse(StatusCodes.Status400BadRequest)]
    [SwaggerResponse(StatusCodes.Status500InternalServerError)]
    public async Task<IResult> GetWorkTaskOrgSysId(string OrginatingSystemId, string OriginatingSystem)
    {
        var result = await _sender.Send(new GetWorkTaskOrgSysIdRequest(
            OrginatingSystemId,
            OriginatingSystem));

        return HandleControllerResult.HandleResult(result);
    }

    [HttpPost("ChangeStatus/{taskSeq}/{objstate}")]
    [SwaggerOperation(
        SwaggerDescriptions.v1.SwaggerDescriptionsV1.WorkTaskController.ControllerDescription,
        SwaggerDescriptions.v1.SwaggerDescriptionsV1.WorkTaskController.ChangeStatus)]
    [SwaggerResponse(StatusCodes.Status200OK)]
    [SwaggerResponse(StatusCodes.Status400BadRequest)]
    [SwaggerResponse(StatusCodes.Status500InternalServerError)]
    public async Task<IResult> ChangeStatus(int taskSeq, string objstate)
    {
        var result = await _sender.Send(new ChangeWorkTaskStatusRequest(taskSeq, objstate));
        return HandleControllerResult.HandleResult(result);
    }

    [HttpPatch]
    [SwaggerOperation(
        SwaggerDescriptions.v1.SwaggerDescriptionsV1.WorkTaskController.ControllerDescription,
        SwaggerDescriptions.v1.SwaggerDescriptionsV1.WorkTaskController.PatchWorkTask)]
    [SwaggerResponse(StatusCodes.Status200OK)]
    [SwaggerResponse(StatusCodes.Status400BadRequest)]
    [SwaggerResponse(StatusCodes.Status500InternalServerError)]

    public async Task<IResult> PatchWorkTask([FromBody] PatchWorkTaskDto request)
    {
        var result = await _sender.Send(_mapper.Map<PatchWorkTaskRequest>(request));
        return HandleControllerResult.HandleResult(result);
    }

    [HttpPatch("PatchSupplierInvoice/{taskSeq}/{isSupplierInovice}")]
    [SwaggerOperation(
        SwaggerDescriptions.v1.SwaggerDescriptionsV1.WorkTaskController.ControllerDescription,
        SwaggerDescriptions.v1.SwaggerDescriptionsV1.WorkTaskController.PatchSupplierInvoice)]
    [SwaggerResponse(StatusCodes.Status200OK)]
    [SwaggerResponse(StatusCodes.Status400BadRequest)]
    [SwaggerResponse(StatusCodes.Status500InternalServerError)]

    public async Task<IResult> PatchSupplierInvoice(int taskSeq, bool isSupplierInovice)
    {
        var result = await _sender.Send(new PatchSupplierInvoiceRequest(isSupplierInovice, taskSeq));
        return HandleControllerResult.HandleResult(result);
    }

    [HttpDelete("{taskSeq}")]
    [SwaggerResponse(StatusCodes.Status200OK)]
    [SwaggerResponse(StatusCodes.Status400BadRequest)]
    [SwaggerResponse(StatusCodes.Status500InternalServerError)]

    public async Task<IResult> DeleteWorkTask(int taskSeq)
    {
        var result = await _sender.Send(new DeleteWorkTaskRequest(taskSeq));
        return HandleControllerResult.HandleResult(result);
    }

    [HttpGet("JtTaskCostLines")]
    [SwaggerOperation(
        SwaggerDescriptions.v1.SwaggerDescriptionsV1.WorkTaskController.ControllerDescription,
        SwaggerDescriptions.v1.SwaggerDescriptionsV1.WorkTaskController.GetJtTaskCostLines)]
    [SwaggerResponse(StatusCodes.Status200OK)]
    [SwaggerResponse(StatusCodes.Status400BadRequest)]
    [SwaggerResponse(StatusCodes.Status500InternalServerError)]
    public async Task<IResult> GetCostLines(
        [FromQuery(Name = "$filter")] string? filter)
    {
        var result = await _sender.Send(new GetJtTaskCostLinesRequest(filter));
        return HandleControllerResult.HandleResult<List<JtTaskCostLineModel>, CostLinesDto>(result, _mapper);
    }

    [HttpGet("JtTaskSalesLines")]
    [SwaggerOperation(
        SwaggerDescriptions.v1.SwaggerDescriptionsV1.WorkTaskController.ControllerDescription,
        SwaggerDescriptions.v1.SwaggerDescriptionsV1.WorkTaskController.GetJtTaskSalesLines)]
    [SwaggerResponse(StatusCodes.Status200OK)]
    [SwaggerResponse(StatusCodes.Status400BadRequest)]
    [SwaggerResponse(StatusCodes.Status500InternalServerError)]
    public async Task<IResult> GetSalesLines(
      [FromQuery(Name = "$filter")] string? filter)
    {
        var result = await _sender.Send(new GetJtTaskSalesLinesRequest(filter));
        return HandleControllerResult.HandleResult<List<JtTaskSalesLinesModel>, SalesLinesDto>(result, _mapper);
    }
}
