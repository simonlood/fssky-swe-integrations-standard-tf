using MapsterMapper;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using TechApp.Application.Requests.AffCodeParameter;
using TechApp.Domain.Models;
using TechApp.WebApi.Controllers.SwaggerDescriptions.v1;
using TechApp.WebApi.Controllers.v1.Common;
using TechApp.WebApi.DTOs.Out;
using TechApp.WebApi.Infrastructure;

namespace TechApp.WebApi.Controllers.v1;

public class AffCodeParameterController : BaseController
{
    private readonly ISender _sender;
    private readonly IMapper _mapper;

    public AffCodeParameterController(ISender sender, IMapper mapper)
    {
        _sender = sender;
        _mapper = mapper;
    }

    [HttpGet()]
    [SwaggerOperation(
        SwaggerDescriptionsV1.AffCodeParameterController.ControllerDescription,
        SwaggerDescriptionsV1.AffCodeParameterController.GetCAffkodParameter
    )]
    [SwaggerResponse(StatusCodes.Status200OK, Type = typeof(List<CAffkodParameter>))]
    [SwaggerResponse(StatusCodes.Status400BadRequest)]
    [SwaggerResponse(StatusCodes.Status500InternalServerError)]
    public async Task<IResult> GetCAffkodParameter([FromQuery] string? filter)
    {
        var result = await _sender.Send(new GetCAffkodParameterRequest(filter));

        return HandleControllerResult.HandleResult<List<CAffkodParameterModel>, CAffkodParameter>(result, _mapper);
    }
}
