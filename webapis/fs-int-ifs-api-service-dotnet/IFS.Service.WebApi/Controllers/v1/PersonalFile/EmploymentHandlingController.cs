using IFS.Service.Application.EmploymentAssignment.GetActiveEmployee;
using IFS.Service.Application.EmploymentAssignment.GetEmpWorkLocation;
using IFS.Service.Application.EmploymentAssignment.GetJobDetails;
using IFS.Service.Application.EmploymentAssignment.GetJobIdDetails;
using IFS.Service.Application.EmploymentAssignment.GetLovCompanyJob;
using IFS.Service.Application.EmploymentAssignment.GetOrganizations;
using IFS.Service.Application.EmploymentAssignment.GetOrganizationSet;
using IFS.Service.Application.EmploymentAssignment.GetWorkLocDetails;
using IFS.Service.Application.EmploymentAssignment.PatchCompanySet;
using IFS.Service.Application.EmploymentAssignment.PatchEmpWorkLocation;
using IFS.Service.Application.EmploymentAssignment.PatchJobDetails;
using IFS.Service.Application.EmploymentAssignment.PatchOrganizationSet;
using IFS.Service.Domain.Models.IFSModels.PersonnelFileHandling;
using IFS.Service.Domain.Models.IFSModels.PersonnelFileHandling.Employment;
using IFS.Service.Domain.Models.IFSModels.PersonnelPrivateFile;
using IFS.Service.WebApi.Controllers.v1.Common;
using IFS.Service.WebApi.DataTransferObjects.Out;
using IFS.Service.WebApi.DataTransferObjects.Out.PersonnelFile;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace IFS.Service.WebApi.Controllers.v1.PersonalFile;

public class EmploymentHandlingController(ISender sender, IMapper mapper) : BaseController
{
    private readonly IMapper _mapper = mapper;
    private readonly ISender _sender = sender;

    [HttpGet("LovCompanyJob")]
    [SwaggerOperation(
        SwaggerDescriptions.v1.SwaggerDescriptionsV1.EmploymentHandlingController.ControllerDescription,
        SwaggerDescriptions.v1.SwaggerDescriptionsV1.EmploymentHandlingController.GetLovCompanyJob)]
    [SwaggerResponse(StatusCodes.Status200OK)]
    [SwaggerResponse(StatusCodes.Status400BadRequest)]
    [SwaggerResponse(StatusCodes.Status500InternalServerError)]
    public async Task<IResult> GetJobDetail(
    [FromQuery(Name = "$filter")] string? filter,
    [FromQuery(Name = "$select")] string? select,
    [FromQuery(Name = "$top")] string? top,
    [FromQuery(Name = "$skip")] string? skip,
    [FromQuery(Name = "orderby")] string? orderby)
    {
        var result = await _sender.Send(new GetLovCompanyJobRequest(filter, select, top, skip, orderby));
        return HandleControllerResult.HandleResult<List<LovCompanyJobModel>, LovCompanyJobDto>(result, _mapper);
    }

    [HttpGet("ActiveEmployee/{empNo}/{companyId}")]
    [SwaggerResponse(StatusCodes.Status200OK)]
    [SwaggerResponse(StatusCodes.Status400BadRequest)]
    [SwaggerResponse(StatusCodes.Status500InternalServerError)]
    public async Task<IResult> GetActiveEmployee(
        [FromRoute] string empNo,
        [FromRoute] string companyId,
        [FromQuery(Name = "$select")] string? select)
    {
        var result = await _sender.Send(new GetActiveEmployeeRequest(companyId, empNo, select));
        return HandleControllerResult.HandleResult<ActiveEmployeeModel, ActiveEmployeeDto>(result, _mapper);
    }

    [HttpGet("WorkLocationDetails/{companyId}/{companyOffice}")]
    [SwaggerOperation(
        SwaggerDescriptions.v1.SwaggerDescriptionsV1.EmploymentHandlingController.ControllerDescription,
        SwaggerDescriptions.v1.SwaggerDescriptionsV1.EmploymentHandlingController.GetWorkLocationDetails)]
    [SwaggerResponse(StatusCodes.Status200OK)]
    [SwaggerResponse(StatusCodes.Status400BadRequest)]
    [SwaggerResponse(StatusCodes.Status500InternalServerError)]
    public async Task<IResult> GetWorkLocationDetails(string companyId, string companyOffice)
    {
        var result = await _sender.Send(new GetWorkLocDetailsRequest(companyId, companyOffice));
        return HandleControllerResult.HandleResult<WorkLocationDetailsModel, WorkLocationDetailsDto>(result, _mapper);
    }

    [HttpGet("JobDetails/{empNo}/{companyId}")]
    [SwaggerOperation(
        SwaggerDescriptions.v1.SwaggerDescriptionsV1.EmploymentHandlingController.ControllerDescription,
        SwaggerDescriptions.v1.SwaggerDescriptionsV1.EmploymentHandlingController.GetJobDetails)]
    [SwaggerResponse(StatusCodes.Status200OK)]
    [SwaggerResponse(StatusCodes.Status400BadRequest)]
    [SwaggerResponse(StatusCodes.Status500InternalServerError)]
    public async Task<IResult> GetJobDetails(
        [FromRoute] string empNo,
        [FromRoute] string companyId,
        [FromQuery(Name = "$filter")] string? filter,
        [FromQuery(Name = "$select")] string? select,
        [FromQuery(Name = "$top")] string? top,
        [FromQuery(Name = "$skip")] string? skip,
        [FromQuery(Name = "orderby")] string? orderby,
        [FromQuery(Name = "expand")] string? expand)
    {
        var result = await _sender.Send(new GetJobDetailsRequest(
            empNo, companyId, filter, select, top, skip, orderby, expand));

        return HandleControllerResult.HandleResult<List<JobDetailsModel>, JobDetailsDto>(result, _mapper);
    }

    [HttpGet("JobIdDetails/{companyId}/{jobId}")]
    [SwaggerOperation(
        SwaggerDescriptions.v1.SwaggerDescriptionsV1.EmploymentHandlingController.ControllerDescription,
        SwaggerDescriptions.v1.SwaggerDescriptionsV1.EmploymentHandlingController.GetJobIdDetails)]
    [SwaggerResponse(StatusCodes.Status200OK)]
    [SwaggerResponse(StatusCodes.Status400BadRequest)]
    [SwaggerResponse(StatusCodes.Status500InternalServerError)]
    public async Task<IResult> GetJobIdDetails(
    [FromRoute] string companyId,
    [FromRoute] string jobId)
    {
        var result = await _sender.Send(new GetJobIdDetailsRequest(companyId, jobId));
        return HandleControllerResult.HandleResult(result);
    }

    [HttpGet("OrganizationSet/{empNo}/{companyId}")]
    [SwaggerOperation(
        SwaggerDescriptions.v1.SwaggerDescriptionsV1.EmploymentHandlingController.ControllerDescription,
        SwaggerDescriptions.v1.SwaggerDescriptionsV1.EmploymentHandlingController.GetOrganizationSet)]
    [SwaggerResponse(StatusCodes.Status200OK)]
    [SwaggerResponse(StatusCodes.Status400BadRequest)]
    [SwaggerResponse(StatusCodes.Status500InternalServerError)]
    public async Task<IResult> GetOrganizationSet(
        [FromRoute] string empNo,
        [FromRoute] string companyId,
        [FromQuery(Name = "$filter")] string? filter,
        [FromQuery(Name = "$select")] string? select,
        [FromQuery(Name = "$top")] string? top,
        [FromQuery(Name = "$skip")] string? skip,
        [FromQuery(Name = "orderby")] string? orderby)
    {
        var result = await _sender.Send(new GetOrganizationSetRequest(empNo, companyId, filter, select, top, skip, orderby));
        return HandleControllerResult.HandleResult<List<OrganizationSetModel>, OrganizationSetDto>(result, _mapper);
    }

    [HttpGet("Organizations/{companyId}/{orgCode}")]
    [SwaggerOperation(
        SwaggerDescriptions.v1.SwaggerDescriptionsV1.EmploymentHandlingController.ControllerDescription,
        SwaggerDescriptions.v1.SwaggerDescriptionsV1.EmploymentHandlingController.GetOrganizations)]
    [SwaggerResponse(StatusCodes.Status200OK)]
    [SwaggerResponse(StatusCodes.Status400BadRequest)]
    [SwaggerResponse(StatusCodes.Status500InternalServerError)]
    public async Task<IResult> GetOrganizations(
    [FromRoute] string companyId,
    [FromRoute] string orgCode,
    [FromQuery(Name = "$select")] string? select)
    {
        var result = await _sender.Send(new GetOrganizationsRequest(companyId, orgCode, select));
        return HandleControllerResult.HandleResult<OrganizationsModel, OrganizationsDto>(result, _mapper);
    }

    [HttpGet("AssignmentEmployeeWorkLocationSet/{empNo}/{companyId}")]
    [SwaggerResponse(StatusCodes.Status200OK)]
    [SwaggerResponse(StatusCodes.Status400BadRequest)]
    [SwaggerResponse(StatusCodes.Status500InternalServerError)]
    public async Task<IResult> GetAssignmentEmployeeWorkLocationSet(
        [FromRoute] string empNo,
        [FromRoute] string companyId,
        [FromQuery(Name = "$filter")] string? filter,
        [FromQuery(Name = "$select")] string? select,
        [FromQuery(Name = "$top")] string? top,
        [FromQuery(Name = "$skip")] string? skip,
        [FromQuery(Name = "orderby")] string? orderby)
    {
        var result = await _sender.Send(new GetAssignmentEmpWorkLocationRequest(empNo, companyId, filter, select, top, skip, orderby));
        return HandleControllerResult.HandleResult(result);
    }

    [HttpPatch("JobDetails")]
    [SwaggerOperation(
        SwaggerDescriptions.v1.SwaggerDescriptionsV1.EmploymentHandlingController.ControllerDescription,
        SwaggerDescriptions.v1.SwaggerDescriptionsV1.EmploymentHandlingController.PatchJobDetails)]
    [SwaggerResponse(StatusCodes.Status200OK)]
    [SwaggerResponse(StatusCodes.Status400BadRequest)]
    [SwaggerResponse(StatusCodes.Status500InternalServerError)]
    public async Task<IResult> PatchJobDetails([FromBody] PatchJobDetailsRequest request)
    {
        var result = await _sender.Send(request);
        return HandleControllerResult.HandleResult<List<JobDetailsModel>, JobDetailsDto>(result, _mapper);
    }

    [HttpPatch("CompanyPersonSet")]
    [SwaggerOperation(
        SwaggerDescriptions.v1.SwaggerDescriptionsV1.EmploymentHandlingController.ControllerDescription,
        SwaggerDescriptions.v1.SwaggerDescriptionsV1.EmploymentHandlingController.PatchCompanyPersonSet)]
    [SwaggerResponse(StatusCodes.Status200OK)]
    [SwaggerResponse(StatusCodes.Status400BadRequest)]
    [SwaggerResponse(StatusCodes.Status500InternalServerError)]
    public async Task<IResult> PatchCompanyPersonSet([FromBody] PatchCompanyPersonSetRequest request)
    {
        var result = await _sender.Send(request);
        return HandleControllerResult.HandleResult<CompanyPersonModel, CompanyPersonDto>(result, _mapper);
    }

    [HttpPatch("OrganizationSet")]
    [SwaggerOperation(
        SwaggerDescriptions.v1.SwaggerDescriptionsV1.EmploymentHandlingController.ControllerDescription,
        SwaggerDescriptions.v1.SwaggerDescriptionsV1.EmploymentHandlingController.PatchOrganizationSet)]
    [SwaggerResponse(StatusCodes.Status200OK)]
    [SwaggerResponse(StatusCodes.Status400BadRequest)]
    [SwaggerResponse(StatusCodes.Status500InternalServerError)]
    public async Task<IResult> PatchOrganizationSet([FromBody] PatchOrganizationSetRequest request)
    {
        var result = await _sender.Send(request);
        return HandleControllerResult.HandleResult<List<OrganizationSetModel>, OrganizationSetDto>(result, _mapper);
    }

    /* Add In DTO */
    [HttpPatch("AssignmentEmployeeWorkLocationSet")]
    [SwaggerOperation(
        SwaggerDescriptions.v1.SwaggerDescriptionsV1.EmploymentHandlingController.ControllerDescription,
        SwaggerDescriptions.v1.SwaggerDescriptionsV1.EmploymentHandlingController.PatchAssignmentEmployeeWorkLocationSet)]
    [SwaggerResponse(StatusCodes.Status200OK)]
    [SwaggerResponse(StatusCodes.Status400BadRequest)]
    [SwaggerResponse(StatusCodes.Status500InternalServerError)]
    public async Task<IResult> PatchAssignmentEmployeeWorkLocationSet([FromBody] PatchAssignmentEmpWorkLocationRequest request)
    {
        var result = await _sender.Send(request);
        return HandleControllerResult.HandleResult(result);
    }
}
