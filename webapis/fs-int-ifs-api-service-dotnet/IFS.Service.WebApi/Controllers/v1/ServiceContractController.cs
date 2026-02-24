using IFS.Service.Application.ServiceContract.GetCustomerOnServiceContract;
using IFS.Service.Application.ServiceContract.GetCustomerOnServiceContractHead;
using IFS.Service.Application.ServiceContract.GetServiceContract;
using IFS.Service.Domain.Models.IFSModels.ServiceContract;
using IFS.Service.WebApi.Controllers.v1.Common;
using IFS.Service.WebApi.DataTransferObjects.Out.Resource;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace IFS.Service.WebApi.Controllers.v1;

public class ServiceContractController(ISender sender, IMapper mapper) : BaseController
{
    private readonly IMapper _mapper = mapper;
    private readonly ISender _sender = sender;

    [HttpGet("{objMchCode}/{objContract}/{workTypeId}")]
    [SwaggerOperation(
        SwaggerDescriptions.v1.SwaggerDescriptionsV1.ServiceContractController.ControllerDescription,
        SwaggerDescriptions.v1.SwaggerDescriptionsV1.ServiceContractController.GetServiceContract)]
    [SwaggerResponse(StatusCodes.Status200OK)]
    [SwaggerResponse(StatusCodes.Status400BadRequest)]
    [SwaggerResponse(StatusCodes.Status500InternalServerError)]
    public async Task<IResult> GetServiceContract(
        [FromRoute] string objMchCode,
        [FromRoute] string objContract,
        [FromRoute] string workTypeId)
    {
        var result = await _sender.Send(new GetServiceContractRequest(objMchCode, objContract, workTypeId));
        return HandleControllerResult.HandleResult<List<ServiceContractModel>, ServiceContractDto>(result, _mapper);
    }

    [HttpGet("{contractId}/{customerId}")]
    [SwaggerOperation(
        SwaggerDescriptions.v1.SwaggerDescriptionsV1.ServiceContractController.ControllerDescription,
        SwaggerDescriptions.v1.SwaggerDescriptionsV1.ServiceContractController.GetCustomerOnServiceContract)]
    [SwaggerResponse(StatusCodes.Status200OK)]
    [SwaggerResponse(StatusCodes.Status400BadRequest)]
    [SwaggerResponse(StatusCodes.Status500InternalServerError)]
    public async Task<IResult> GetCustomerOnServiceContract(
       [FromRoute] string contractId,
       [FromRoute] string customerId)
    {
        var result = await _sender.Send(new GetCustomerOnSCRequest(contractId, customerId));
        return HandleControllerResult.HandleResult(result);
    }

    [HttpGet("Head/{contractId}/{customerId}")]
    [SwaggerOperation(
        SwaggerDescriptions.v1.SwaggerDescriptionsV1.ServiceContractController.ControllerDescription,
        SwaggerDescriptions.v1.SwaggerDescriptionsV1.ServiceContractController.GetCustomerOnServiceContractHead)]
    [SwaggerResponse(StatusCodes.Status200OK)]
    [SwaggerResponse(StatusCodes.Status400BadRequest)]
    [SwaggerResponse(StatusCodes.Status500InternalServerError)]
    public async Task<IResult> GetCustomerOnServiceContractHead(
        [FromRoute] string contractId,
        [FromRoute] string customerId)
    {
        var result = await _sender.Send(new GetCustomerOnSCHeadRequest(contractId, customerId));
        return HandleControllerResult.HandleResult(result);
    }
}
