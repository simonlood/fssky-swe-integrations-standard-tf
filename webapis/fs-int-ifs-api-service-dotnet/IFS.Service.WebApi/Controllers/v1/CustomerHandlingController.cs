using IFS.Service.Application.CustomerHandling.GetCustomerInfo;
using IFS.Service.Application.CustomerHandling.GetCustomerInfoAddressPublic;
using IFS.Service.Application.CustomerHandling.GetPayInfo;
using IFS.Service.Domain.Models.IFSModels.CustomerHandling;
using IFS.Service.Domain.Models.IFSModels.CustomerInfo;
using IFS.Service.WebApi.Controllers.v1.Common;
using IFS.Service.WebApi.DataTransferObjects.Out;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace IFS.Service.WebApi.Controllers.v1;

public class CustomerHandlingController(ISender sender, IMapper mapper) : BaseController
{
    private readonly IMapper _mapper = mapper;
    private readonly ISender _sender = sender;

    [HttpGet("IdentityPayInfo")]
    [SwaggerOperation(
        SwaggerDescriptions.v1.SwaggerDescriptionsV1.CustomerHandlingController.ControllerDescription,
        SwaggerDescriptions.v1.SwaggerDescriptionsV1.CustomerHandlingController.GetIdentityPayInfo)]
    public async Task<IResult> GetIdentityPayInfo(
        [FromQuery(Name = "$filter")] string? filter,
        [FromQuery(Name = "$select")] string? select)
    {
        var result = await _sender.Send(new GetPayInfoRequest(filter, select));
        return HandleControllerResult.HandleResult<List<IdentityPayInfoModel>, IdentityPayInfoDto>(result, _mapper, true);
    }

    [HttpGet("CustomerInfo/{customerId}")]
    [SwaggerOperation(
        SwaggerDescriptions.v1.SwaggerDescriptionsV1.CustomerHandlingController.ControllerDescription,
        SwaggerDescriptions.v1.SwaggerDescriptionsV1.CustomerHandlingController.GetCustomerInfoByCustomerId)]
    public async Task<IResult> GetCustomerInfoByCustomerId(
        [FromRoute] string customerId,
        [FromQuery(Name = "&filter")] string? filter
        )
    {
        var result = await _sender.Send(new GetCustomerInfoRequest(customerId, filter));
        return HandleControllerResult.HandleResult<CustomerInfoModel, CustomerInfoDto>(result, _mapper, true);
    }

    [HttpGet("CustomerInfoAddressPublic/{customerId}/{addressId}")]
    [SwaggerOperation(
        SwaggerDescriptions.v1.SwaggerDescriptionsV1.CustomerHandlingController.ControllerDescription,
        SwaggerDescriptions.v1.SwaggerDescriptionsV1.CustomerHandlingController.GetCustomerInfoPublicAddressByKey)]
    public async Task<IResult> GetCustomerInfoAddressPublicByKey(
        [FromRoute] string customerId,
        [FromRoute] string addressId,
        [FromQuery(Name = "&filter")] string? filter
        )
    {
        var result = await _sender.Send(new GetCustomerInfoAddressPublicRequest(customerId, addressId, filter));
        return HandleControllerResult.HandleResult<CustomerInfoAddressPublicModel, CustomerInfoAddressPublicDto>(result, _mapper, true);
    }
}