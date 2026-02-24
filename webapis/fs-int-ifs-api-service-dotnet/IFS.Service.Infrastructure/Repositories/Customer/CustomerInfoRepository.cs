using IFS.Service.Application.Common.Interfaces.Repositories;
using IFS.Service.Domain.Abstractions;
using IFS.Service.Domain.Models.IFSModels.CustomerInfo;
using IFS.Service.Infrastructure.Extension;

namespace IFS.Service.Infrastructure.Repositories.Customer;

public class CustomerInfoRepository(IHttpClientFactory factory) : ICustomerInfoRepository
{
    private readonly HttpClient _client = factory.CreateClient("IFSClient");

    public async Task<Result<List<CustomerInfoModel>>> GetCustomerInfo(
        int type,
        string mchCode,
        string contract,
        string customerNo)
    {
        string requestUri = GetCustomerUri(type)
            .Replace("{MchCode}", mchCode)
            .Replace("{Contract}", contract)
            .Replace("{CustomerId}", customerNo);

        var response = await _client.GetAsync(new Uri(requestUri, UriKind.Relative));
        return await response.HandleResponseDefaultOrFailure<List<CustomerInfoModel>>("GetCustomerInfo");
    }

    private string GetCustomerUri(int type)
    {
        return type switch
        {
            0 => "FunctionalObjectHandling.svc/EquipmentFunctionalSet(MchCode='{MchCode}',Contract='{Contract}')" +
                "/EquipmentObjectPartyArray?$select=Identity,Cf_Sort_Order&$orderby=Cf_Sort_Order",
            1 => "CustomersHandling.svc/CustomerInfoSet?$filter=IdentifierReference eq '{CustomerId}'",
            2 => "CustomersHandling.svc/CustomerInfoSet?$top=1&$filter=CustomerId eq '{CustomerId}'",
            _ => "",
        };
    }

}
