using IFS.Service.Application.Resource.ChangeResouceIndividualStatus;
using IFS.Service.Application.Resource.GetResource;
using IFS.Service.Application.Resource.GetResourceConnSeq;
using IFS.Service.Application.Resource.GetResourceDetails;
using IFS.Service.Application.Resource.GetResourceGroup;
using IFS.Service.Application.Resource.GetResourceIndividual;
using IFS.Service.Application.Resource.PatchMaintInfo;
using IFS.Service.Application.Resource.PatchMaintPersonEmployee;
using IFS.Service.Application.Resource.PatchResourceConnection;
using IFS.Service.Application.Resource.PostResourceDetails;
using IFS.Service.Application.Resource.PostResourceEmployee;
using IFS.Service.Application.Resource.PostResourcePerson;
using IFS.Service.Domain.Models.IFSModels.Resource;
using IFS.Service.WebApi.Controllers.v1.Common;
using IFS.Service.WebApi.DataTransferObjects.In;
using IFS.Service.WebApi.DataTransferObjects.Out;
using IFS.Service.WebApi.DataTransferObjects.Out.Resource;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace IFS.Service.WebApi.Controllers.v1;

public class ResourceController(ISender sender, IMapper mapper) : BaseController
{
    private readonly IMapper _mapper = mapper;
    private readonly ISender _sender = sender;

    [HttpGet("{resourceId}")]
    [SwaggerOperation(
        SwaggerDescriptions.v1.SwaggerDescriptionsV1.ResourceController.ControllerDescription,
        SwaggerDescriptions.v1.SwaggerDescriptionsV1.ResourceController.GetResource)]
    [SwaggerResponse(StatusCodes.Status200OK)]
    [SwaggerResponse(StatusCodes.Status400BadRequest)]
    [SwaggerResponse(StatusCodes.Status500InternalServerError)]
    public async Task<IResult> GetResource(string resourceId)
    {
        var result = await _sender.Send(new GetResourceRequest(resourceId));
        return HandleControllerResult.HandleResult<List<ResourceModel>, ResourceDto>(result, _mapper);
    }

    [HttpGet("ResourceIndividual")]
    [SwaggerOperation(
        SwaggerDescriptions.v1.SwaggerDescriptionsV1.ResourceController.ControllerDescription,
        SwaggerDescriptions.v1.SwaggerDescriptionsV1.ResourceController.GetResourceIndividual)]
    [SwaggerResponse(StatusCodes.Status200OK)]
    [SwaggerResponse(StatusCodes.Status400BadRequest)]
    [SwaggerResponse(StatusCodes.Status500InternalServerError)]
    public async Task<IResult> GetResourceIndividual(
        [FromQuery(Name = "$filter")] string? filter,
        [FromQuery(Name = "$select")] string? select)
    {
        var result = await _sender.Send(new GetResourceIndividualRequest(filter, select));
        return HandleControllerResult.HandleResult<List<ResourceIndividualModel>, ResourceIndividualDto>(result, _mapper);
    }

    [HttpPost("ResourceIndividual/SetActive/{resourceId}")]
    [SwaggerOperation(
        SwaggerDescriptions.v1.SwaggerDescriptionsV1.ResourceController.ControllerDescription,
        SwaggerDescriptions.v1.SwaggerDescriptionsV1.ResourceController.PostResourceIndividual)]
    [SwaggerResponse(StatusCodes.Status200OK)]
    [SwaggerResponse(StatusCodes.Status400BadRequest)]
    [SwaggerResponse(StatusCodes.Status500InternalServerError)]
    public async Task<IResult> PatchResourceIndividual(string resourceId)
    {
        var result = await _sender.Send(new SetResouceIndividualActiveRequest(resourceId));
        return HandleControllerResult.HandleResult(result);
    }

    [HttpGet("{resourceId}/{resourceParentId}")]
    [SwaggerOperation(
        SwaggerDescriptions.v1.SwaggerDescriptionsV1.ResourceController.ControllerDescription,
        SwaggerDescriptions.v1.SwaggerDescriptionsV1.ResourceController.GetResourceGroup)]
    [SwaggerResponse(StatusCodes.Status200OK)]
    [SwaggerResponse(StatusCodes.Status400BadRequest)]
    [SwaggerResponse(StatusCodes.Status500InternalServerError)]
    public async Task<IResult> GetResourceGroup(string resourceId, string resourceParentId)
    {
        var result = await _sender.Send(new GetResourceGroupRequest(resourceId, resourceParentId));
        return HandleControllerResult.HandleResult<List<ResourceModel>, ResourceDto>(result, _mapper);
    }


    [HttpGet("ResourceDetails/{resourceParentId}")]
    [SwaggerOperation(
        SwaggerDescriptions.v1.SwaggerDescriptionsV1.ResourceController.ControllerDescription,
        SwaggerDescriptions.v1.SwaggerDescriptionsV1.ResourceController.GetResourceDetails)]
    [SwaggerResponse(StatusCodes.Status200OK)]
    [SwaggerResponse(StatusCodes.Status400BadRequest)]
    [SwaggerResponse(StatusCodes.Status500InternalServerError)]
    public async Task<IResult> GetResourceDetails(string resourceParentId)
    {
        var result = await _sender.Send(new GetResourceDetailsRequest(resourceParentId));
        return HandleControllerResult.HandleResult<List<ResourceDetailsModel>, ResourceDetailsDto>(result, _mapper);
    }

    [HttpGet("ConnectionSeq/{resourceSeq}")]
    [SwaggerOperation(
        SwaggerDescriptions.v1.SwaggerDescriptionsV1.ResourceController.ControllerDescription,
        SwaggerDescriptions.v1.SwaggerDescriptionsV1.ResourceController.GetConnectionSeq)]
    [SwaggerResponse(StatusCodes.Status200OK)]
    [SwaggerResponse(StatusCodes.Status400BadRequest)]
    [SwaggerResponse(StatusCodes.Status500InternalServerError)]
    public async Task<IResult> GetResourceDetails(int resourceSeq)
    {
        var result = await _sender.Send(new GetResourceConnSeqRequest(resourceSeq));
        return HandleControllerResult.HandleResult(result);
    }

    [HttpPost("ResourceDetails")]
    [SwaggerOperation(
        SwaggerDescriptions.v1.SwaggerDescriptionsV1.ResourceController.ControllerDescription,
        SwaggerDescriptions.v1.SwaggerDescriptionsV1.ResourceController.PostResourceDetails)]
    [SwaggerResponse(StatusCodes.Status200OK)]
    [SwaggerResponse(StatusCodes.Status200OK)]
    [SwaggerResponse(StatusCodes.Status400BadRequest)]
    [SwaggerResponse(StatusCodes.Status500InternalServerError)]
    public async Task<IResult> PostResourceDetails([FromBody] PostResourceDetailsDto request)
    {
        var result = await _sender.Send(_mapper.Map<PostResourceDetailsRequest>(request));
        return HandleControllerResult.HandleResult(result);
    }

    [HttpPatch("MaintPersonEmployee")]
    [SwaggerResponse(StatusCodes.Status200OK)]
    [SwaggerResponse(StatusCodes.Status400BadRequest)]
    [SwaggerResponse(StatusCodes.Status500InternalServerError)]
    public async Task<IResult> PatchOrganizationSet([FromBody] PatchMaintPersonEmployeeRequest request)
    {
        var result = await _sender.Send(request);
        return HandleControllerResult.HandleResult<List<ResourceModel>, ResourceDto>(result, _mapper);
    }

    [HttpPatch("MaintInfo")]
    [SwaggerOperation(
        SwaggerDescriptions.v1.SwaggerDescriptionsV1.ResourceController.ControllerDescription,
        SwaggerDescriptions.v1.SwaggerDescriptionsV1.ResourceController.PatchMaintInfo)]
    [SwaggerResponse(StatusCodes.Status200OK)]
    [SwaggerResponse(StatusCodes.Status400BadRequest)]
    [SwaggerResponse(StatusCodes.Status500InternalServerError)]
    public async Task<IResult> PatchMaintInfo([FromBody] PatchMaintInfoRequest request)
    {
        var result = await _sender.Send(request);
        return HandleControllerResult.HandleResult(result);
    }

    [HttpPatch("ConnectionSeq")]
    [SwaggerOperation(
        SwaggerDescriptions.v1.SwaggerDescriptionsV1.ResourceController.ControllerDescription,
        SwaggerDescriptions.v1.SwaggerDescriptionsV1.ResourceController.PatchConnectionSeq)]
    [SwaggerResponse(StatusCodes.Status200OK)]
    [SwaggerResponse(StatusCodes.Status400BadRequest)]
    [SwaggerResponse(StatusCodes.Status500InternalServerError)]
    public async Task<IResult> PatchResourceConnection([FromBody] PatchResourceConnectionRequest request)
    {
        var result = await _sender.Send(request);
        return HandleControllerResult.HandleResult(result);
    }

    [HttpPost("ResourcePerson")]
    [SwaggerOperation(
        SwaggerDescriptions.v1.SwaggerDescriptionsV1.ResourceController.ControllerDescription,
        SwaggerDescriptions.v1.SwaggerDescriptionsV1.ResourceController.PostResourcePerson)]
    [SwaggerResponse(StatusCodes.Status200OK)]
    [SwaggerResponse(StatusCodes.Status400BadRequest)]
    [SwaggerResponse(StatusCodes.Status500InternalServerError)]
    public async Task<IResult> PostResourcePerson([FromBody] PostResourcePersonRequest request)
    {
        var result = await _sender.Send(request);
        return HandleControllerResult.HandleResult<ResourcePersonModel, ResourcePersonDto>(result, _mapper);
    }

    /* Add Dto */
    [HttpPost("ResourceEmployee")]
    [SwaggerOperation(
        SwaggerDescriptions.v1.SwaggerDescriptionsV1.ResourceController.ControllerDescription,
        SwaggerDescriptions.v1.SwaggerDescriptionsV1.ResourceController.PostResourceEmployee)]
    [SwaggerResponse(StatusCodes.Status200OK)]
    [SwaggerResponse(StatusCodes.Status400BadRequest)]
    [SwaggerResponse(StatusCodes.Status500InternalServerError)]
    public async Task<IResult> PostResourceEmployee([FromBody] PostResourceEmployeeRequest request)
    {
        var result = await _sender.Send(request);
        return HandleControllerResult.HandleResult(result);
    }
}
