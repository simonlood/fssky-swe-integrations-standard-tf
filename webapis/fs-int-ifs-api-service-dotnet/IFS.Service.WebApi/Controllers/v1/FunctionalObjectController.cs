using IFS.Service.Application.FunctionalObject.GetEquipmentObject;
using IFS.Service.Application.FunctionalObject.GetFunctionalObject;
using IFS.Service.Domain.Models.IFSModels.EquipmentObjectPartyModel;
using IFS.Service.Domain.Models.IFSModels.FunctionalObject;
using IFS.Service.WebApi.Controllers.v1.Common;
using IFS.Service.WebApi.DataTransferObjects.Out;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace IFS.Service.WebApi.Controllers.v1;

public class FunctionalObjectController(ISender sender, IMapper mapper) : BaseController
{
    private readonly ISender _sender = sender;
    private readonly IMapper _mapper = mapper;

    [HttpGet()]
    [SwaggerOperation(
        SwaggerDescriptions.v1.SwaggerDescriptionsV1.FunctionObjectController.ControllerDescription,
        SwaggerDescriptions.v1.SwaggerDescriptionsV1.FunctionObjectController.GetFunctionalObject)]
    [SwaggerResponse(StatusCodes.Status200OK)]
    [SwaggerResponse(StatusCodes.Status400BadRequest)]
    [SwaggerResponse(StatusCodes.Status500InternalServerError)]
    public async Task<IResult> GetFunctionalObject(
        [FromQuery(Name = "$filter")] string? filter,
        [FromQuery(Name = "$top")] string? top)
    {
        var result = await _sender.Send(new GetFunctionalObjectRequest(filter, top));
        return HandleControllerResult.HandleResult<List<FunctionObjectModel>, FunctionalObjectDto>(result, _mapper);
    }

    [HttpGet("/EquipmentObjectPartySet")]
    [SwaggerOperation(
        SwaggerDescriptions.v1.SwaggerDescriptionsV1.FunctionObjectController.ControllerDescription,
        SwaggerDescriptions.v1.SwaggerDescriptionsV1.FunctionObjectController.GetEquipmentObject)]
    [SwaggerResponse(StatusCodes.Status200OK)]
    [SwaggerResponse(StatusCodes.Status400BadRequest)]
    [SwaggerResponse(StatusCodes.Status500InternalServerError)]
    public async Task<IResult> GetEquipmentObject(
        [FromQuery(Name = "$filter")] string? filter,
        [FromQuery(Name = "$top")] string? top)
    {
        var result = await _sender.Send(new GetEquipmentObjectRequest(filter, top));
        return HandleControllerResult.HandleResult(result);
    }
}
