using MapsterMapper;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using TechApp.Application.Requests.PersonnelFile;
using TechApp.Application.Requests.ResourceGroup;
using TechApp.Domain.Models;
using TechApp.WebApi.Controllers.SwaggerDescriptions.v1;
using TechApp.WebApi.Controllers.v1.Common;
using TechApp.WebApi.DTOs.Out;
using TechApp.WebApi.Infrastructure;

namespace TechApp.WebApi.Controllers.v1;

public class ResourceGroupController : BaseController
{
    private readonly ISender _sender;
    private readonly IMapper _mapper;

    public ResourceGroupController(ISender sender, IMapper mapper)
    {
        _sender = sender;
        _mapper = mapper;
    }

    [HttpGet("ResourceGroup")]
    [SwaggerOperation(
        SwaggerDescriptionsV1.ResourceGroupController.ControllerDescription,
        SwaggerDescriptionsV1.ResourceGroupController.GetResourceGroup
    )]
    [SwaggerResponse(StatusCodes.Status200OK, Type = typeof(List<ResourceGroup>))]
    [SwaggerResponse(StatusCodes.Status400BadRequest)]
    [SwaggerResponse(StatusCodes.Status500InternalServerError)]
    public async Task<IResult> GetResourceGroup([FromQuery] string? filter)
    {
        var result = await _sender.Send(new GetResourceGroupRequest(filter));

        return HandleControllerResult.HandleResult<List<ResourceGroupModel>, ResourceGroup>(result, _mapper);
    }
}
