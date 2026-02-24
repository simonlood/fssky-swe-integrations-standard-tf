using MapsterMapper;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using TechApp.Application.Requests.WorkTask;
using TechApp.Domain.Models;
using TechApp.WebApi.Controllers.SwaggerDescriptions.v1;
using TechApp.WebApi.Controllers.v1.Common;
using TechApp.WebApi.DTOs.In;
using TechApp.WebApi.DTOs.Out;
using TechApp.WebApi.Infrastructure;

namespace TechApp.WebApi.Controllers.v1;

public class WorkTaskController : BaseController
{
    private readonly ISender _sender;
    private readonly IMapper _mapper;

    public WorkTaskController(ISender sender, IMapper mapper)
    {
        _sender = sender;
        _mapper = mapper;
    }

    [HttpPost("SalesLine")]
    [SwaggerOperation(
        SwaggerDescriptionsV1.WorkTaskController.ControllerDescription,
        SwaggerDescriptionsV1.WorkTaskController.PostJtTaskSalesLine
    )]
    [SwaggerResponse(StatusCodes.Status200OK, Type = typeof(JtTaskSalesLine))]
    [SwaggerResponse(StatusCodes.Status400BadRequest)]
    [SwaggerResponse(StatusCodes.Status500InternalServerError)]
    public async Task<IResult> PostJtTaskSalesLine([FromBody] JtTaskSalesLineRequest request)
    {
        var result = await _sender.Send(_mapper.Map<PostJtTaskSalesLineRequest>(request));

        return HandleControllerResult.HandleResult<JtTaskSalesLineModel, JtTaskSalesLine>(result, _mapper);
    }

    [HttpGet("SalesLine")]
    [SwaggerOperation(
        SwaggerDescriptionsV1.WorkTaskController.ControllerDescription,
        SwaggerDescriptionsV1.WorkTaskController.GetJtTaskSalesLine
    )]
    [SwaggerResponse(StatusCodes.Status200OK, Type = typeof(List<JtTaskSalesLine>))]
    [SwaggerResponse(StatusCodes.Status400BadRequest)]
    [SwaggerResponse(StatusCodes.Status500InternalServerError)]
    public async Task<IResult> GetJtTaskSalesLine([FromQuery] string? filter)
    {
        var result = await _sender.Send(new GetJtTaskSalesLineRequest(filter));

        return HandleControllerResult.HandleResult<List<JtTaskSalesLineModel>, JtTaskSalesLine>(result, _mapper);
    }

    [HttpDelete("SalesLine/{SalesLineSeq}")]
    [SwaggerOperation(
        SwaggerDescriptionsV1.WorkTaskController.ControllerDescription,
        SwaggerDescriptionsV1.WorkTaskController.DeleteJtTaskSalesLine
    )]
    [SwaggerResponse(StatusCodes.Status204NoContent)]
    [SwaggerResponse(StatusCodes.Status400BadRequest)]
    [SwaggerResponse(StatusCodes.Status500InternalServerError)]
    public async Task<IResult> DeleteJtTaskSalesLine([FromRoute] int SalesLineSeq)
    {
        var result = await _sender.Send(new DeleteJtTaskSalesLineRequest(SalesLineSeq));

        return HandleControllerResult.HandleResult<object?>(result);
    }
}
