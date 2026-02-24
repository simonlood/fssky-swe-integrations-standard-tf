using MapsterMapper;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using TechApp.Application.Requests.MaintenanceCauseCode;
using TechApp.Domain.Models;
using TechApp.WebApi.Controllers.SwaggerDescriptions.v1;
using TechApp.WebApi.Controllers.v1.Common;
using TechApp.WebApi.DTOs.Out;
using TechApp.WebApi.Infrastructure;

namespace TechApp.WebApi.Controllers.v1;

public class CauseCodeController : BaseController
{
    private readonly ISender _sender;
    private readonly IMapper _mapper;

    public CauseCodeController(ISender sender, IMapper mapper)
    {
        _sender = sender;
        _mapper = mapper;
    }

    [HttpGet()]
    [SwaggerOperation(
    SwaggerDescriptionsV1.CauseCodeController.ControllerDescription,
    SwaggerDescriptionsV1.CauseCodeController.GetCompanyPersonByKey
    )]
    [SwaggerResponse(StatusCodes.Status200OK, Type = typeof(List<MaintenanceCauseCode>))]
    [SwaggerResponse(StatusCodes.Status400BadRequest)]
    [SwaggerResponse(StatusCodes.Status500InternalServerError)]
    public async Task<IResult> GetCompanyPersonByKey([FromQuery] string? Filter)
    {
        var result = await _sender.Send(new GetMaintenanceCauseCodeRequest(Filter));

        return HandleControllerResult.HandleResult<List<MaintenanceCauseCodeModel>, MaintenanceCauseCode>(result, _mapper);
    }
}
