using IFS.Service.Application.NewEmployee.PostAddressDetails;
using IFS.Service.Application.NewEmployee.PostEmpAssistant;
using IFS.Service.Application.NewEmployee.PostInsertPosition;
using IFS.Service.Application.NewEmployee.PostNewEmployee;
using IFS.Service.Application.NewEmployee.PostVirtualAddress;
using IFS.Service.Application.NewEmployee.PostWorkLocation;
using IFS.Service.Domain.Models.IFSModels.NewEmployeeHandling;
using IFS.Service.WebApi.Controllers.v1.Common;
using IFS.Service.WebApi.DataTransferObjects.In;
using IFS.Service.WebApi.DataTransferObjects.Out;
using IFS.Service.WebApi.DataTransferObjects.Out.Employee;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace IFS.Service.WebApi.Controllers.v1.Employee;

public class EmployeeController(ISender sender, IMapper mapper) : BaseController
{
    private readonly IMapper _mapper = mapper;
    private readonly ISender _sender = sender;

    [HttpPost("NewEmployee")]
    [SwaggerOperation(
        SwaggerDescriptions.v1.SwaggerDescriptionsV1.EmployeeController.ControllerDescription,
        SwaggerDescriptions.v1.SwaggerDescriptionsV1.EmployeeController.PostNewEmployeeSummary)]
    [SwaggerResponse(StatusCodes.Status200OK)]
    [SwaggerResponse(StatusCodes.Status400BadRequest)]
    [SwaggerResponse(StatusCodes.Status500InternalServerError)]
    public async Task<IResult> PostNewEmployee(PostNewEmployeeRequest request)
    {
        var result = await _sender.Send(request);
        return HandleControllerResult.HandleResult<NewEmploymentModel, NewEmploymentDto>(result, _mapper);
    }

    [HttpPost("VirtualAddress")]
    [SwaggerOperation(
        SwaggerDescriptions.v1.SwaggerDescriptionsV1.EmployeeController.ControllerDescription,
        SwaggerDescriptions.v1.SwaggerDescriptionsV1.EmployeeController.PostVirtualAddress)]
    [SwaggerResponse(StatusCodes.Status200OK)]
    [SwaggerResponse(StatusCodes.Status400BadRequest)]
    [SwaggerResponse(StatusCodes.Status500InternalServerError)]
    public async Task<IResult> PostVirutalAddress(PostVirtualAddressDto request)
    {
        var result = await _sender.Send(_mapper.Map<PostVirtualAddressRequest>(request));
        return HandleControllerResult.HandleResult<VirtualAddressModel, VirtualAddressDto>(result, _mapper);
    }

    [HttpPost("AddressDetails")]
    [SwaggerOperation(
        SwaggerDescriptions.v1.SwaggerDescriptionsV1.EmployeeController.ControllerDescription,
        SwaggerDescriptions.v1.SwaggerDescriptionsV1.EmployeeController.PostAddressDetails)]
    [SwaggerResponse(StatusCodes.Status200OK)]
    [SwaggerResponse(StatusCodes.Status400BadRequest)]
    [SwaggerResponse(StatusCodes.Status500InternalServerError)]
    public async Task<IResult> PostAddressDetails(PostAddressDetailsRequest request)
    {
        var result = await _sender.Send(request);
        return HandleControllerResult.HandleResult(result);
    }

    [HttpPost("WorkLocation")]
    [SwaggerOperation(
        SwaggerDescriptions.v1.SwaggerDescriptionsV1.EmployeeController.ControllerDescription,
        SwaggerDescriptions.v1.SwaggerDescriptionsV1.EmployeeController.PostWorkLocation)]
    [SwaggerResponse(StatusCodes.Status200OK)]
    [SwaggerResponse(StatusCodes.Status400BadRequest)]
    [SwaggerResponse(StatusCodes.Status500InternalServerError)]
    public async Task<IResult> PostWorkLocation(PostWorkLocationRequest request)
    {
        var result = await _sender.Send(request);
        return HandleControllerResult.HandleResult<WorkLocationModel, WorkLocationDto>(result, _mapper);
    }

    /* Add Dto */
    [HttpPost("InsertPosition")]
    [SwaggerOperation(
        SwaggerDescriptions.v1.SwaggerDescriptionsV1.EmployeeController.ControllerDescription,
        SwaggerDescriptions.v1.SwaggerDescriptionsV1.EmployeeController.PostInsertPosition)]
    [SwaggerResponse(StatusCodes.Status200OK)]
    [SwaggerResponse(StatusCodes.Status400BadRequest)]
    [SwaggerResponse(StatusCodes.Status500InternalServerError)]
    public async Task<IResult> PostInsertPosition(PostInsertPositionRequest request)
    {
        var result = await _sender.Send(request);
        return HandleControllerResult.HandleResult(result);
    }

    /* Add Dto */
    [HttpPost("EmpAssistantFinish/{objKey}")]
    [SwaggerOperation(
        SwaggerDescriptions.v1.SwaggerDescriptionsV1.EmployeeController.ControllerDescription,
        SwaggerDescriptions.v1.SwaggerDescriptionsV1.EmployeeController.PostNewEmployeeSummary)]
    [SwaggerResponse(StatusCodes.Status200OK)]
    [SwaggerResponse(StatusCodes.Status400BadRequest)]
    [SwaggerResponse(StatusCodes.Status500InternalServerError)]
    public async Task<IResult> PostEmpAssistantFinish(string objKey)
    {
        var result = await _sender.Send(new PostEmpAssistantRequest(objKey));
        return HandleControllerResult.HandleResult(result);
    }
}
