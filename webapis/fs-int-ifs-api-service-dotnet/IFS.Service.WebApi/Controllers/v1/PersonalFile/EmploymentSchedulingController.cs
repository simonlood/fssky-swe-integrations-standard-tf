using IFS.Service.Application.EmploymentScheduling.GetEmpSchedule;
using IFS.Service.Application.EmploymentScheduling.PatchEmpSchedule;
using IFS.Service.WebApi.Controllers.v1.Common;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace IFS.Service.WebApi.Controllers.v1.PersonalFile;

public class EmploymentSchedulingController(IMapper mapper, ISender sender) : BaseController
{
    private readonly IMapper _mapper = mapper;
    private readonly ISender _sender = sender;

    [HttpGet("{empNo}/{companyId}")]
    [SwaggerResponse(StatusCodes.Status200OK)]
    [SwaggerResponse(StatusCodes.Status400BadRequest)]
    [SwaggerResponse(StatusCodes.Status500InternalServerError)]
    public async Task<IResult> GetWorkLocation(
        [FromRoute] string empNo,
        [FromRoute] string companyId,
        [FromQuery(Name = "$filter")] string? filter,
        [FromQuery(Name = "$select")] string? select,
        [FromQuery(Name = "$top")] string? top,
        [FromQuery(Name = "$skip")] string? skip,
        [FromQuery(Name = "orderby")] string? orderby,
        [FromQuery(Name = "expand")] string? expand)
    {
        var result = await _sender.Send(new GetEmpScheduleRequest(empNo, companyId, filter, select, top, skip, orderby, expand));
        return HandleControllerResult.HandleResult(result);
    }

    [HttpPatch()]
    [SwaggerOperation(
        SwaggerDescriptions.v1.SwaggerDescriptionsV1.EmploymentSchedulingController.ControllerDescription,
        SwaggerDescriptions.v1.SwaggerDescriptionsV1.EmploymentSchedulingController.PatchEmploymentSchedule)]
    [SwaggerResponse(StatusCodes.Status200OK)]
    [SwaggerResponse(StatusCodes.Status400BadRequest)]
    [SwaggerResponse(StatusCodes.Status500InternalServerError)]
    public async Task<IResult> PatchEmpSchedule([FromBody] PatchEmpScheduleRequest request)
    {
        var result = await _sender.Send(request);
        return HandleControllerResult.HandleResult(result);
    }
}
