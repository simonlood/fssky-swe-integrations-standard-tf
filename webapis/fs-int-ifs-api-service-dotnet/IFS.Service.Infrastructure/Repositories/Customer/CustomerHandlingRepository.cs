using IFS.Service.Application.Common.Interfaces.Repositories;
using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Identifiers;
using IFS.Service.Domain.Models.IFSModels.CustomerHandling;
using IFS.Service.Domain.Models.IFSModels.CustomerInfo;
using IFS.Service.Infrastructure.Extension;
using Microsoft.Azure.Amqp.Framing;

namespace IFS.Service.Infrastructure.Repositories.Customer;

public class CustomerHandlingRepository(IHttpClientFactory factory) : ICustomerHandlingRepository
{
    private readonly HttpClient _client = factory.CreateClient("IFSClient");
    private const string ServiceUri = "CustomerHandling.svc";

    public async Task<Result<CustOrdCustomerModel>> GetCustOrdByCustomerId(CustomerId customerId, string filter)
    {
        string requestUri = $"{ServiceUri}/CustOrdCustomerSet(CustomerId='{customerId.Value}'){filter}";
        var response = await _client.GetAsync(requestUri);
        return await response.HandleResponseDefaultOrFailure<CustOrdCustomerModel>("GetCustOrdByCustomerId");
    }

    public async Task<Result<List<IdentityPayInfoModel>>> GetIdentityPayInfo(string filter)
    {
        string requestUri = $"{ServiceUri}/Reference_IdentityPayInfo{filter}";
        var response = await _client.GetAsync(requestUri);
        return await response.HandleResponseDefaultOrFailure<List<IdentityPayInfoModel>>("GetIdentityPayInfo");
    }
    public async Task<Result<CustomerInfoModel>> GetCustomerInfoByCustomerId(CustomerId customerId, string filter)
    {
        string requestUri = $"{ServiceUri}/CustomerInfoSet(CustomerId='{customerId.Value}'){filter}";
        var response = await _client.GetAsync(requestUri);
        return await response.HandleResponseDefaultOrFailure<CustomerInfoModel>("GetCustomerInfoByCustomerId");
    }

    public async Task<Result<CustomerInfoAddressPublicModel>> GetCustomerInfoAddressPublicByKey(CustomerId customerId, string addressId, string filter)
    {
        string requestUri = $"{ServiceUri}/Reference_CustomerInfoAddressPublic(CustomerId='{customerId.Value}',AddressId='{addressId}'){filter}";
        var response = await _client.GetAsync(requestUri);
        return await response.HandleResponseDefaultOrFailure<CustomerInfoAddressPublicModel>("GetCustomerInfoAddressPublicByKey");
    }
}