using MapsterMapper;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using TechApp.Application.Requests.PersonnelFile;
using TechApp.Domain.Models;
using TechApp.WebApi.Controllers.SwaggerDescriptions.v1;
using TechApp.WebApi.Controllers.v1.Common;
using TechApp.WebApi.DTOs.Out;
using TechApp.WebApi.Infrastructure;

namespace TechApp.WebApi.Controllers.v1;

public class PersonnelFileController : BaseController
{
    private readonly ISender _sender;
    private readonly IMapper _mapper;

    public PersonnelFileController(ISender sender, IMapper mapper)
    {
        _sender = sender;
        _mapper = mapper;
    }

    [HttpGet("EmpEmployedTimeRow")]
    [SwaggerOperation(
        SwaggerDescriptionsV1.PersonnelFileController.ControllerDescription,
        SwaggerDescriptionsV1.PersonnelFileController.GetEmpEmployedTimes
    )]
    [SwaggerResponse(StatusCodes.Status200OK, Type = typeof(List<EmpEmployedTimeRow>))]
    [SwaggerResponse(StatusCodes.Status400BadRequest)]
    [SwaggerResponse(StatusCodes.Status500InternalServerError)]
    public async Task<IResult> GetEmpEmployedTimeRow([FromQuery] string? Filter)
    {
        var result = await _sender.Send(new GetEmpEmployedTimeRowRequest(Filter));

        return HandleControllerResult.HandleResult<List<EmpEmployedTimeRowModel>, EmpEmployedTimeRow>(result, _mapper);
    }

    [HttpGet("CompanyPerson/{CompanyId}/{EmpNo}")]
    [SwaggerOperation(
    SwaggerDescriptionsV1.PersonnelFileController.ControllerDescription,
    SwaggerDescriptionsV1.PersonnelFileController.GetCompanyPersonByKey
    )]
    [SwaggerResponse(StatusCodes.Status200OK, Type = typeof(CompanyPerson))]
    [SwaggerResponse(StatusCodes.Status400BadRequest)]
    [SwaggerResponse(StatusCodes.Status500InternalServerError)]
    public async Task<IResult> GetCompanyPersonByKey(
        [FromRoute] string CompanyId,
        [FromRoute] string EmpNo
        )
    {
        var result = await _sender.Send(new GetCompanyPersonByKeyRequest(CompanyId, EmpNo));

        return HandleControllerResult.HandleResult<CompanyPersonModel, CompanyPerson>(result, _mapper);
    }

    [HttpGet("PrivateContactInfo")]
    [SwaggerOperation(
        SwaggerDescriptionsV1.PersonnelFileController.ControllerDescription,
        SwaggerDescriptionsV1.PersonnelFileController.GetPrivateContactInfo
    )]
    [SwaggerResponse(StatusCodes.Status200OK, Type = typeof(List<PrivateContactInfo>))]
    [SwaggerResponse(StatusCodes.Status400BadRequest)]
    [SwaggerResponse(StatusCodes.Status500InternalServerError)]
    public async Task<IResult> GetPrivateContactInfo([FromQuery] string? filter)
    {
        var result = await _sender.Send(new GetPrivateContactInfoRequest(filter));

        return HandleControllerResult.HandleResult<List<PrivateContactInfoModel>, PrivateContactInfo>(result, _mapper);
    }
}
