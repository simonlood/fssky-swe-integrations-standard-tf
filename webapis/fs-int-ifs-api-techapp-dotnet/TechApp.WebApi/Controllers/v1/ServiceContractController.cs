using MapsterMapper;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using TechApp.Application.Requests.ServiceContract;
using TechApp.Domain.Models;
using TechApp.WebApi.Controllers.SwaggerDescriptions.v1;
using TechApp.WebApi.Controllers.v1.Common;
using TechApp.WebApi.DTOs.Out;
using TechApp.WebApi.Infrastructure;

namespace TechApp.WebApi.Controllers.v1;

public class ServiceContractController : BaseController
{
    private readonly ISender _sender;
    private readonly IMapper _mapper;

    public ServiceContractController(ISender sender, IMapper mapper)
    {
        _sender = sender;
        _mapper = mapper;
    }

    [HttpGet("AffCode")]
    [SwaggerOperation(
        SwaggerDescriptionsV1.ServiceContractController.ControllerDescription,
        SwaggerDescriptionsV1.ServiceContractController.GetCSCAffkod
    )]
    [SwaggerResponse(StatusCodes.Status200OK, Type = typeof(List<CSCAffkod>))]
    [SwaggerResponse(StatusCodes.Status400BadRequest)]
    [SwaggerResponse(StatusCodes.Status500InternalServerError)]
    public async Task<IResult> GetCSCAffkod([FromQuery] string? filter)
    {
        var result = await _sender.Send(new GetCSCAffkodRequest(filter));

        return HandleControllerResult.HandleResult<List<CSCAffkodModel>, CSCAffkod>(result, _mapper);
    }
}
