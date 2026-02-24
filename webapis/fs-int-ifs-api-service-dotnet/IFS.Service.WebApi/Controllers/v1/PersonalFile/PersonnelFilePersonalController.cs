using IFS.Service.Application.PersonnelFilePersonal.PatchPersonalInfo;
using IFS.Service.Application.PersonnelPersonalFile.GetPersonnelPrivateFile;
using IFS.Service.Domain.Models.IFSModels.PersonnelFileHandling;
using IFS.Service.WebApi.Controllers.v1.Common;
using IFS.Service.WebApi.DataTransferObjects.Out;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace IFS.Service.WebApi.Controllers.v1.PersonalFile;

public class PersonnelFilePersonalController(ISender sender, IMapper mapper) : BaseController
{
    private readonly IMapper _mapper = mapper;
    private readonly ISender _sender = sender;

    [HttpGet()]
    [SwaggerOperation(
        SwaggerDescriptions.v1.SwaggerDescriptionsV1.PersonnelFilePersonalController.ControllerDescription,
        SwaggerDescriptions.v1.SwaggerDescriptionsV1.PersonnelFilePersonalController.GetPersonnelFilePersonal)]
    [SwaggerResponse(StatusCodes.Status200OK)]
    [SwaggerResponse(StatusCodes.Status400BadRequest)]
    [SwaggerResponse(StatusCodes.Status500InternalServerError)]
    public async Task<IResult> GetCompanyEmployeeProperties(
        [FromQuery(Name = "$filter")] string? filter,
        [FromQuery(Name = "$select")] string? select,
        [FromQuery(Name = "$expand")] string? expand,
        [FromQuery(Name = "$skip")] string? skip)
    {
        var result = await _sender.Send(new GetPersonnelFilePersonalRequest(filter, select, expand, skip));
        return HandleControllerResult.HandleResult<List<PersonnelFileModel>, PersonnelFileDto>(result, _mapper);
    }

    /* Add In DTO */
    [HttpPatch()]
    [SwaggerOperation(
        SwaggerDescriptions.v1.SwaggerDescriptionsV1.PersonnelFilePersonalController.ControllerDescription,
        SwaggerDescriptions.v1.SwaggerDescriptionsV1.PersonnelFilePersonalController.PatchPersonnelFilePersonal)]
    [SwaggerResponse(StatusCodes.Status200OK)]
    [SwaggerResponse(StatusCodes.Status400BadRequest)]
    [SwaggerResponse(StatusCodes.Status500InternalServerError)]
    public async Task<IResult> PatchPersonalInfo([FromBody] PatchPersonalInfoRequest request)
    {
        var result = await _sender.Send(request);
        return HandleControllerResult.HandleResult(result);
    }

}
