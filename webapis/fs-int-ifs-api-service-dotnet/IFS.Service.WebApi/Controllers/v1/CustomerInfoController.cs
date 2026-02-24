using IFS.Service.Application.CustomerInfo.GetCustomerInfo;
using IFS.Service.Application.CustomerInfo.GetCustOrdCustomer;
using IFS.Service.Domain.Models.IFSModels.CustomerInfo;
using IFS.Service.WebApi.Controllers.v1.Common;
using IFS.Service.WebApi.DataTransferObjects.Out;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace IFS.Service.WebApi.Controllers.v1;

public class CustomerInfoController(ISender sender, IMapper mapper) : BaseController
{
    private readonly IMapper _mapper = mapper;
    private readonly ISender _sender = sender;

    [HttpGet("{customerInfoType}/{mchCode}/{contract}/{customerNo}")]
    [SwaggerOperation(
        SwaggerDescriptions.v1.SwaggerDescriptionsV1.CustomerInfoController.ControllerDescription,
        SwaggerDescriptions.v1.SwaggerDescriptionsV1.CustomerInfoController.GetCustomerInfo)]
    [SwaggerResponse(StatusCodes.Status200OK)]
    [SwaggerResponse(StatusCodes.Status400BadRequest)]
    [SwaggerResponse(StatusCodes.Status500InternalServerError)]
    public async Task<IResult> GetCustomerInfo(
        [FromRoute] int customerInfoType,
        [FromRoute] string? mchCode,
        [FromRoute] string? contract,
        [FromRoute] string? customerNo)
    {
        var result = await _sender.Send(new GetCustomerInfoRequest(customerInfoType, mchCode, contract, customerNo));
        return HandleControllerResult.HandleResult<List<CustomerInfoModel>, CustomerInfoDto>(result, _mapper);
    }

    [HttpGet("CustOrdCustomer/{customerId}")]
    [SwaggerOperation(
        SwaggerDescriptions.v1.SwaggerDescriptionsV1.CustomerInfoController.ControllerDescription,
        SwaggerDescriptions.v1.SwaggerDescriptionsV1.CustomerInfoController.GetCustOrdCustomer)]
    [SwaggerResponse(StatusCodes.Status200OK)]
    [SwaggerResponse(StatusCodes.Status400BadRequest)]
    [SwaggerResponse(StatusCodes.Status500InternalServerError)]
    public async Task<IResult> GetCustOrdCustomer(
        [FromRoute] string customerId,
        [FromQuery(Name = "$select")] string? select)
    {
        var result = await _sender.Send(new GetCustOrdCustomerRequest(customerId, select));
        return HandleControllerResult.HandleResult(result);
    }
}
