using IFS.Service.Application.EmployementPeriod.GetEmpEmployedTimes;
using IFS.Service.Application.EmployementPeriod.GetEmployeePeriods;
using IFS.Service.Application.EmployementPeriod.PatchEmployeePeriod;
using IFS.Service.Application.EmployementPeriod.PostEmployeePeriod;
using IFS.Service.Domain.Models.IFSModels.EmploymentPeriodsHandling;
using IFS.Service.Domain.Models.IFSModels.PersonnelFileHandling;
using IFS.Service.WebApi.Controllers.v1.Common;
using IFS.Service.WebApi.DataTransferObjects.Out;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace IFS.Service.WebApi.Controllers.v1.Employee;

public class EmploymentPeriodController(ISender sender, IMapper mapper) : BaseController
{
    private readonly IMapper _mapper = mapper;
    private readonly ISender _sender = sender;

    [HttpGet("EmployedTimes")]
    [SwaggerResponse(StatusCodes.Status200OK)]
    [SwaggerResponse(StatusCodes.Status400BadRequest)]
    [SwaggerResponse(StatusCodes.Status500InternalServerError)]
    public async Task<IResult> GetEmpEmployedTimes(
        [FromQuery(Name = "$filter")] string? filter,
        [FromQuery(Name = "$select")] string? select,
        [FromQuery(Name = "$expand")] string? expand,
        [FromQuery(Name = "$skip")] string? skip)
    {
        var result = await _sender.Send(new GetEmpEmployedTimesRequest(filter, select, expand, skip));
        return HandleControllerResult.HandleResult<List<EmpEmployedTimeModel>, EmpEmployedTimeDto>(result, _mapper);
    }

    [HttpGet("{empNo}/{companyId}")]
    [SwaggerOperation(
        SwaggerDescriptions.v1.SwaggerDescriptionsV1.EmployeePeriodController.ControllerDescription,
        SwaggerDescriptions.v1.SwaggerDescriptionsV1.EmployeePeriodController.GetEmployeePeriod)]
    [SwaggerResponse(StatusCodes.Status200OK)]
    [SwaggerResponse(StatusCodes.Status400BadRequest)]
    [SwaggerResponse(StatusCodes.Status500InternalServerError)]
    public async Task<IResult> GetEmployeePeriods(
       [FromRoute] string empNo,
       [FromRoute] string companyId,
       [FromQuery(Name = "$filter")] string? filter,
       [FromQuery(Name = "$select")] string? select,
       [FromQuery(Name = "orderby")] string? orderby,
       [FromQuery(Name = "expand")] string? expand,
       [FromQuery(Name = "$skip")] string? skip)
    {
        var result = await _sender.Send(new GetEmployeePeriodsRequest(empNo, companyId, filter, select, orderby, expand, skip));
        return HandleControllerResult.HandleResult<List<PeriodsSetModel>, PeriodSetDto>(result, _mapper);
    }

    [HttpPost()]
    [SwaggerOperation(
        SwaggerDescriptions.v1.SwaggerDescriptionsV1.EmployeePeriodController.ControllerDescription,
        SwaggerDescriptions.v1.SwaggerDescriptionsV1.EmployeePeriodController.PostEmployeePeriod)]
    [SwaggerResponse(StatusCodes.Status200OK)]
    [SwaggerResponse(StatusCodes.Status400BadRequest)]
    [SwaggerResponse(StatusCodes.Status500InternalServerError)]
    public async Task<IResult> PostEmployeePeriod([FromBody] PostEmployeePeriodRequest request)
    {
        var result = await _sender.Send(request);
        return HandleControllerResult.HandleResult<PeriodsSetModel, PeriodSetDto>(result, _mapper);
    }

    [HttpPatch()]
    [SwaggerOperation(
        SwaggerDescriptions.v1.SwaggerDescriptionsV1.EmployeePeriodController.ControllerDescription,
        SwaggerDescriptions.v1.SwaggerDescriptionsV1.EmployeePeriodController.PatchEmployeePeriod)]
    [SwaggerResponse(StatusCodes.Status200OK)]
    [SwaggerResponse(StatusCodes.Status400BadRequest)]
    [SwaggerResponse(StatusCodes.Status500InternalServerError)]
    public async Task<IResult> PatchEmployeePeriod([FromBody] PatchEmployeePeriodRequest request)
    {
        var result = await _sender.Send(request);
        return HandleControllerResult.HandleResult<PeriodsSetModel, PeriodSetDto>(result, _mapper);
    }

}
