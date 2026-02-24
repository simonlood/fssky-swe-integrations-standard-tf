using MapsterMapper;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using TechApp.Application.Requests.PersonInfo;
using TechApp.Domain.Models;
using TechApp.WebApi.Controllers.SwaggerDescriptions.v1;
using TechApp.WebApi.Controllers.v1.Common;
using TechApp.WebApi.DTOs.Out;
using TechApp.WebApi.Infrastructure;

namespace TechApp.WebApi.Controllers.v1;

public class PersonController : BaseController
{
    private readonly ISender _sender;
    private readonly IMapper _mapper;

    public PersonController(ISender sender, IMapper mapper)
    {
        _sender = sender;
        _mapper = mapper;
    }

    [HttpGet("PersonInfo/{PersonId}")]
    [SwaggerOperation(
        SwaggerDescriptionsV1.PersonController.ControllerDescription,
        SwaggerDescriptionsV1.PersonController.GetCompanyPersonByKey
    )]
    [SwaggerResponse(StatusCodes.Status200OK, Type = typeof(PersonInfo))]
    [SwaggerResponse(StatusCodes.Status400BadRequest)]
    [SwaggerResponse(StatusCodes.Status500InternalServerError)]
    public async Task<IResult> GetCompanyPersonByKey([FromRoute] string PersonId)
    {
        var result = await _sender.Send(new GetPersonInfoByKeyRequest(PersonId));

        return HandleControllerResult.HandleResult<PersonInfoModel, PersonInfo>(result, _mapper);
    }
}
