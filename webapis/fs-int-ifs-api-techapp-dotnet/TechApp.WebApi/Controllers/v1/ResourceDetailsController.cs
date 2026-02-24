using MapsterMapper;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using TechApp.Application.Requests.ResourceDetails;
using TechApp.Domain.Models;
using TechApp.WebApi.Controllers.SwaggerDescriptions.v1;
using TechApp.WebApi.Controllers.v1.Common;
using TechApp.WebApi.DTOs.Out;
using TechApp.WebApi.Infrastructure;

namespace TechApp.WebApi.Controllers.v1;

public class ResourceDetailsController : BaseController
{
    private readonly ISender _sender;
    private readonly IMapper _mapper;

    public ResourceDetailsController(ISender sender, IMapper mapper)
    {
        _sender = sender;
        _mapper = mapper;
    }

    [HttpGet("ResourcePerson/{PersonId}")]
    [SwaggerOperation(
        SwaggerDescriptionsV1.ResourceDetailsController.ControllerDescription,
        SwaggerDescriptionsV1.ResourceDetailsController.GetResourcePersonByKey
    )]
    [SwaggerResponse(StatusCodes.Status200OK, Type = typeof(ResourcePerson))]
    [SwaggerResponse(StatusCodes.Status400BadRequest)]
    [SwaggerResponse(StatusCodes.Status500InternalServerError)]
    public async Task<IResult> GetResourcePersonByKey([FromRoute] string PersonId)
    {
        var result = await _sender.Send(new GetResourcePersonRequest(PersonId));

        return HandleControllerResult.HandleResult<ResourcePersonModel, ResourcePerson>(result, _mapper);
    }

    [HttpGet("Resource/{ResourceSeq}/ResourceIdRef")]
    [SwaggerOperation(
    SwaggerDescriptionsV1.ResourceDetailsController.ControllerDescription,
    SwaggerDescriptionsV1.ResourceDetailsController.GetResourceByKey
    )]
    [SwaggerResponse(StatusCodes.Status200OK, Type = typeof(Resource))]
    [SwaggerResponse(StatusCodes.Status400BadRequest)]
    [SwaggerResponse(StatusCodes.Status500InternalServerError)]
    public async Task<IResult> GetResourceByKey([FromRoute] int ResourceSeq)
    {
        var result = await _sender.Send(new GetResourceByKeyRequest(ResourceSeq));

        return HandleControllerResult.HandleResult<ResourceModel, Resource>(result, _mapper);
    }
}
