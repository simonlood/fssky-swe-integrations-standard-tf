using MapsterMapper;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using TechApp.Application.Requests.WorkOrderTimeType;
using TechApp.Domain.Models;
using TechApp.WebApi.Controllers.SwaggerDescriptions.v1;
using TechApp.WebApi.Controllers.v1.Common;
using TechApp.WebApi.DTOs.Out;
using TechApp.WebApi.Infrastructure;

namespace TechApp.WebApi.Controllers.v1;

public class WorkOrderTimeTypeController : BaseController
{
    private readonly ISender _sender;
    private readonly IMapper _mapper;

    public WorkOrderTimeTypeController(ISender sender, IMapper mapper)
    {
        _sender = sender;
        _mapper = mapper;
    }

    [HttpGet("TimeTypes")]
    [SwaggerOperation(
        SwaggerDescriptionsV1.WorkOrderTimeTypeController.ControllerDescription,
        SwaggerDescriptionsV1.WorkOrderTimeTypeController.GetTimeTypes
    )]
    [SwaggerResponse(StatusCodes.Status200OK, Type = typeof(List<TimeType>))]
    [SwaggerResponse(StatusCodes.Status400BadRequest)]
    [SwaggerResponse(StatusCodes.Status500InternalServerError)]
    public async Task<IResult> GetTimeTypes([FromQuery] string? filter)
    {
        var result = await _sender.Send(new GetTimeTypesRequest(filter));

        return HandleControllerResult.HandleResult<List<TimeTypeModel>, TimeType>(result, _mapper);
    }

    [HttpGet("WoTimeTypeResource")]
    [SwaggerOperation(
        SwaggerDescriptionsV1.WorkOrderTimeTypeController.ControllerDescription,
        SwaggerDescriptionsV1.WorkOrderTimeTypeController.GetWoTimeResources
    )]
    [SwaggerResponse(StatusCodes.Status200OK, Type = typeof(List<WoTimeTypeResource>))]
    [SwaggerResponse(StatusCodes.Status400BadRequest)]
    [SwaggerResponse(StatusCodes.Status500InternalServerError)]
    public async Task<IResult> GetWoTimeResources([FromQuery] string? filter)
    {
        var result = await _sender.Send(new GetWoTimeTypeResourceRequest(filter));

        return HandleControllerResult.HandleResult<List<WoTimeTypeResourceModel>, WoTimeTypeResource>(result, _mapper);
    }
}
