using IFS.Service.Application.CompanyPerson.GetCompanyEmployeeProps;
using IFS.Service.Application.CompanyPerson.GetEmployeeCategoryRef;
using IFS.Service.Application.CompanyPerson.GetEmployeeWorkLocationRef;
using IFS.Service.Application.CompanyPerson.GetEntitiesInCompanyPerson;
using IFS.Service.Application.CompanyPerson.GetJobIdRef;
using IFS.Service.Application.CompanyPerson.GetPersonIdRef;
using IFS.Service.Application.PersonnelFile.GetCompWorkLoc;
using IFS.Service.Application.PersonnelFileHandling.GetPersonnelFileHandling;
using IFS.Service.Domain.Models.IFSModels.PersonnelFileHandling;
using IFS.Service.WebApi.Controllers.v1.Common;
using IFS.Service.WebApi.DataTransferObjects.Out;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace IFS.Service.WebApi.Controllers.v1.PersonalFile;

public class PersonnelFileController(ISender sender, IMapper mapper) : BaseController
{
    private readonly IMapper _mapper = mapper;
    private readonly ISender _sender = sender;

    [HttpGet("{empNo}")]
    [SwaggerResponse(StatusCodes.Status200OK)]
    [SwaggerResponse(StatusCodes.Status400BadRequest)]
    [SwaggerResponse(StatusCodes.Status500InternalServerError)]
    public async Task<IResult> GetCompanyPerson(string empNo,
        [FromQuery(Name = "$select")] string? select)
    {
        var result = await _sender.Send(new GetCompanyPersonRequest(empNo, select));
        return HandleControllerResult.HandleResult<PersonnelFileModel, PersonnelFileDto>(result, _mapper);
    }


    [HttpGet("entities")]
    [SwaggerResponse(StatusCodes.Status200OK)]
    [SwaggerResponse(StatusCodes.Status400BadRequest)]
    [SwaggerResponse(StatusCodes.Status500InternalServerError)]
    public async Task<IResult> GetEntitiesCompanyPerson(
        [FromQuery(Name = "$select")] string? filter,
        [FromQuery(Name = "$select")] string? select,
        [FromQuery(Name = "$select")] string? skip,
        [FromQuery(Name = "$select")] string? top,
        [FromQuery(Name = "$select")] string? count,
        [FromQuery(Name = "$select")] string? orderby,
        [FromQuery(Name = "$select")] string? expand)
    {
        var result = await _sender.Send(new GetEntitiesInCompanyPersonRequest(
            filter, select, expand, top, skip, orderby, count));
        return HandleControllerResult.HandleResult<List<PersonnelFileModel>, PersonnelFileDto>(result, _mapper);
    }

    [HttpGet("PersonIdRef/{empNo}")]
    [SwaggerResponse(StatusCodes.Status200OK)]
    [SwaggerResponse(StatusCodes.Status400BadRequest)]
    [SwaggerResponse(StatusCodes.Status500InternalServerError)]
    public async Task<IResult> GetPersonIdRef(string empNo,
        [FromQuery(Name = "$filter")] string? filter,
        [FromQuery(Name = "$select")] string? select)
    {
        var result = await _sender.Send(new GetPersonIdRefRequest(empNo, filter, select));
        return HandleControllerResult.HandleResult<PersonIdRefModel, PersonIdRefDto>(result, _mapper);
    }

    [HttpGet("JobIdRef/{empNo}")]
    [SwaggerResponse(StatusCodes.Status200OK)]
    [SwaggerResponse(StatusCodes.Status400BadRequest)]
    [SwaggerResponse(StatusCodes.Status500InternalServerError)]
    public async Task<IResult> GetJobIdRef(string empNo)
    {
        var result = await _sender.Send(new GetJobIdRefRequest(empNo));
        return HandleControllerResult.HandleResult(result);
    }

    [HttpGet("WorkLocationRef/{empNo}")]
    [SwaggerResponse(StatusCodes.Status200OK)]
    [SwaggerResponse(StatusCodes.Status400BadRequest)]
    [SwaggerResponse(StatusCodes.Status500InternalServerError)]
    public async Task<IResult> GetWorkLocationRef(string empNo)
    {
        var result = await _sender.Send(new GetEmployeeWorkLocationRefRequest(empNo));
        return HandleControllerResult.HandleResult(result);
    }

    [HttpGet("CategoryRef/{empNo}")]
    [SwaggerResponse(StatusCodes.Status200OK)]
    [SwaggerResponse(StatusCodes.Status400BadRequest)]
    [SwaggerResponse(StatusCodes.Status500InternalServerError)]
    public async Task<IResult> GetCategoryRef(string empNo)
    {
        var result = await _sender.Send(new GetEmployeeCategoryRefRequest(empNo));
        return HandleControllerResult.HandleResult(result);
    }

    [HttpGet("CompanyWorkLocation/{companyId}/{companyOffice}")]
    [SwaggerResponse(StatusCodes.Status200OK)]
    [SwaggerResponse(StatusCodes.Status400BadRequest)]
    [SwaggerResponse(StatusCodes.Status500InternalServerError)]
    public async Task<IResult> GetCompanyWorkLocation(string companyId, string companyOffice)
    {
        var result = await _sender.Send(new GetCompWorkLocationRequest(companyId, companyOffice));
        return HandleControllerResult.HandleResult(result);
    }

    [HttpGet("CompanyEmployeeProperties")]
    [SwaggerResponse(StatusCodes.Status200OK)]
    [SwaggerResponse(StatusCodes.Status400BadRequest)]
    [SwaggerResponse(StatusCodes.Status500InternalServerError)]
    public async Task<IResult> GetCompanyEmployeeProperties(
        [FromQuery(Name = "$filter")] string? filter,
        [FromQuery(Name = "$select")] string? select,
        [FromQuery(Name = "$expand")] string? expand,
        [FromQuery(Name = "$skip")] string? skip,
        [FromQuery(Name = "$count")] string? count,
        [FromQuery(Name = "$orderby")] string? orderby)
    {
        var result = await _sender.Send(new GetCompanyEmployeePropsRequest(filter, select, expand, skip, count, orderby));
        return HandleControllerResult.HandleResult(result);
    }
}
